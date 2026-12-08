// FORK: builds BossMod/Fork/Logic/RaidwideProfileTable.g.cs from a Cactbot checkout.
// For every raidwide Cactbot warns about in dungeons and trials, it records what kind it is, so the job cooldown suggestions can
// pick the right skill: big or not, bleed or not, how many hits in a row, and how soon the next big or multi-hit raidwide comes
// (so a strong cooldown isn't spent on a small one just before it).
// Only IDs and our own classification are taken; no Cactbot wording ends up in the plugin. Cactbot is Apache-2.0.
//
// usage: node tools/gen-raidwide-profiles.js research/cactbot BossMod/Fork/Logic/RaidwideProfileTable.g.cs [report.tsv]
const fs = require('fs'), path = require('path');
const [cbRoot, outFile, reportFile] = process.argv.slice(2);
const dataRoot = path.join(cbRoot, 'ui/raidboss/data');

const MULTI_GAP = 3.5; // hits this close together, with the same name, count as one multi-hit raidwide
const LOOKAHEAD = 150; // how far ahead to look for the next big raidwide
const FIND_HIT = 10; // the damage line follows its cast line within this many seconds

function walk(d) { return fs.readdirSync(d, { withFileTypes: true }).flatMap(e => e.isDirectory() ? walk(path.join(d, e.name)) : e.name.endsWith('.ts') ? [path.join(d, e.name)] : []); }

// raidwide kind from a trigger body; null = not a raidwide
function raidwideKind(body) {
  const rs = [...body.matchAll(/Responses\.(\w+)\(/g)].map(m => m[1]);
  if (rs.length) {
    if (rs.every(r => r === 'bigAoe')) return 'big';
    if (rs.every(r => r === 'bleedAoe')) return 'bleed';
    if (rs.every(r => r === 'aoe' || r === 'hpTo1Aoe')) return r0(rs);
    return null;
  }
  const texts = [...body.matchAll(/en: '([^']*)'/g)].map(m => m[1].toLowerCase().split('=>')[0].trim());
  if (!texts.length) return null;
  if (texts.every(t => /^(big |huge )(aoe|raidwide)/.test(t))) return 'big';
  if (texts.every(t => /^(aoe|raidwide)( \+ bleed| \(bleed\))/.test(t))) return 'bleed';
  if (texts.every(t => /^(aoe|raidwide)$/.test(t))) return 'normal';
  const n = texts.map(t => t.match(/^(\d+)x (aoe|raidwide)s?$/)).filter(Boolean);
  if (n.length === texts.length) return 'multi' + Math.max(...n.map(m => +m[1]));
  if (texts.every(t => /^(continuous|repeated) .*\b(aoe|raidwide)s?$/.test(t))) return 'multi3';
  return null;
}
function r0(rs) { return rs.includes('hpTo1Aoe') ? 'big' : 'normal'; }

const baseName = n => n.replace(/\s*\(.*?\)\s*$/, '').replace(/\s+(\d+|x\d+)$/i, '').trim();

const profiles = new Map(); // id -> profile
const extra = [];
const report = [];
let fights = 0;
for (const f of walk(dataRoot)) {
  const rel = path.relative(dataRoot, f).split(path.sep).join('/').replace(/\.ts$/, '');
  if (!/\/(dungeon|trial)\//.test(rel)) continue;
  const src = fs.readFileSync(f, 'utf8');
  const tlm = src.match(/timelineFile: '([^']+)'/);
  const tlPath = tlm && path.join(path.dirname(f), tlm[1]);
  const hasTl = tlPath && fs.existsSync(tlPath);
  if (hasTl) fights++;

  // timeline lines: time, name, ids
  const lines = [];
  for (const m of (hasTl ? fs.readFileSync(tlPath, 'utf8') : '').matchAll(/^\s*([\d.]+) "([^"]+)"([^\n]*)$/gm)) {
    const idm = m[3].match(/Ability \{ id: (\[[^\]]*\]|"[0-9A-Fa-f]+")/);
    const dm = m[3].match(/\bduration ([\d.]+)/);
    lines.push({ t: +m[1], name: m[2], dur: dm ? +dm[1] : 0, ids: idm ? [...idm[1].matchAll(/"([0-9A-Fa-f]+)"/g)].map(x => x[1].toUpperCase()) : [] });
  }

  // raidwide triggers: cast/ability ids or timeline name regexes, with their kind
  const rw = []; // {ids:Set, re:RegExp|null, kind}
  for (const t of src.matchAll(/\{\r?\n( *)  id: '((?:[^'\\]|\\.)+)',\r?\n\1  type: '(\w+)',([\s\S]*?)\r?\n\1\},/g)) {
    if (!['StartsUsing', 'Ability'].includes(t[3])) continue;
    if (/\bcondition:/.test(t[4])) continue; // only unconditional calls
    const kind = raidwideKind(t[4]);
    if (!kind) continue;
    const lit = (t[4].match(/netRegex: \{([^}]*)\}/) || [])[1]?.match(/\bid: (\[[^\]]*\]|'[^']*')/);
    if (!lit) continue;
    const mh = kind.startsWith('multi') ? +kind.slice(5) : 1;
    rw.push({ hits: mh, ids: new Set([...lit[1].matchAll(/'([0-9A-Fa-f]{2,5})'/g)].map(x => x[1].toUpperCase())), re: null, kind: mh > 1 ? 'normal' : kind, trigger: t[2] });
  }
  for (const t of src.matchAll(/\{\r?\n( *)  id: '((?:[^'\\]|\\.)+)',\r?\n\1  regex: \/((?:[^/\\\n]|\\.)+)\/,([\s\S]*?)\r?\n\1\},/g)) {
    if (/\bcondition:/.test(t[4])) continue;
    const kind = raidwideKind(t[4]);
    if (!kind) continue;
    let re; try { re = new RegExp(t[3]); } catch { continue; }
    const mh = kind.startsWith('multi') ? +kind.slice(5) : 1;
    rw.push({ hits: mh, ids: new Set(), re, kind: mh > 1 ? 'normal' : kind, trigger: t[2] });
  }
  if (!rw.length) continue;
  for (const r of rw) for (const id of r.ids) extra.push({ id, kind: r.kind, hits: r.hits, fight: rel, trigger: r.trigger.replace(/\\'/g, "'") });

  // every raidwide occurrence on the timeline: where its damage line is, its kind and hit count
  const occ = [];
  for (let i = 0; i < lines.length; ++i) {
    const L = lines[i];
    const r = rw.find(r => L.ids.some(id => r.ids.has(id)) || r.re && r.re.test(L.name));
    if (!r) continue;
    // the damage line: this one if it's named; a "--sync--" hit belongs to the named line just before it (same attack, logged
    // twice), never to whatever comes next, which is usually a different attack
    let j = i;
    if (L.name.startsWith('--')) {
      let b = i - 1;
      while (b >= 0 && lines[b].name.startsWith('--') && L.t - lines[b].t <= 2) --b;
      j = b >= 0 && !lines[b].name.startsWith('--') && L.t - lines[b].t <= 2 ? b : -1;
    }
    const D = j >= 0 ? lines[j] : { t: L.t, name: '(' + r.trigger.replace(/\\'/g, "'") + ')', ids: [] };
    const base = baseName(D.name);
    // hits: "x5" counts 5; a "(cast)" line is no hit itself; "(puddles)" and other side effects aren't hits on the party
    const castOnly = n => /\((cast|castbar|pre-cast|telegraph|rotate)\)/i.test(n);
    const isHit = n => !/\(/.test(n) || /\((big|damage|hit|final|enrage)\)/i.test(n);
    const count = n => { const x = n.match(/\bx(\d+)\b/i); return x ? +x[1] : 1; };
    let hits = castOnly(D.name) ? 0 : count(D.name), last = D.t + (D.dur || 0), k = (j >= 0 ? j : i) + 1;
    for (; k < lines.length; ++k) {
      if (lines[k].name.startsWith('--')) continue;
      if (lines[k].t - last > MULTI_GAP) break;
      if (baseName(lines[k].name) === base && isHit(lines[k].name)) { hits += count(lines[k].name); last = lines[k].t + (lines[k].dur || 0); }
    }
    hits = Math.max(hits, 1, r.hits);
    if (occ.length && Math.abs(occ[occ.length - 1].t - D.t) <= 2) continue; // same hit found through its other line
    occ.push({ t: D.t, kind: r.kind, hits, ids: new Set([...L.ids, ...D.ids, ...r.ids]), name: base, trigger: r.trigger });
    i = Math.max(i, k - 1); // skip the hits we just counted
  }

  // next big or multi-hit raidwide after each one (timelines are in time order; sections per boss are far apart)
  for (let a = 0; a < occ.length; ++a) {
    const o = occ[a];
    let nextBig = 0;
    for (let b = a + 1; b < occ.length && occ[b].t - o.t <= LOOKAHEAD; ++b) {
      if (occ[b].kind === 'big' || occ[b].hits > 1) { nextBig = occ[b].t - o.t; break; }
    }
    for (const id of o.ids) {
      const prev = profiles.get(id);
      const p = prev ?? { id, kinds: new Set(), hits: o.hits, nextBig: [], fight: rel, name: o.name };
      p.kinds.add(o.kind);
      p.hits = Math.min(p.hits, o.hits); // varies through the fight: the safe (smaller) count
      p.nextBig.push(nextBig);
      profiles.set(id, p);
    }
    report.push([rel, o.t.toFixed(1), o.name, o.kind, o.hits, nextBig ? nextBig.toFixed(0) : '', [...o.ids].join('/')].join('\t'));
  }
}

// trigger IDs the timeline never showed (no timeline, or cast-only IDs): kind and hits, no look-ahead
for (const x of extra) if (!profiles.has(x.id)) profiles.set(x.id, { id: x.id, kinds: new Set([x.kind]), hits: x.hits, nextBig: [0], fight: x.fight, name: x.trigger });
// one profile per id: the strongest kind seen; "next big" = the shortest gap seen (0 = none), so we save when in doubt
const rows = [...profiles.values()].sort((a, b) => parseInt(a.id, 16) - parseInt(b.id, 16)).map(p => {
  const big = p.kinds.has('big'), bleed = p.kinds.has('bleed');
  const gaps = p.nextBig.filter(x => x > 0);
  const next = gaps.length ? Math.min(...gaps) : 0;
  return `        new(0x${p.id}, ${big ? 'true' : 'false'}, ${bleed ? 'true' : 'false'}, ${p.hits}, ${next.toFixed(0)}f), // ${p.fight}: ${p.name.replace(/[^\x20-\x7E]/g, '')}`;
});
fs.writeFileSync(outFile, `// <auto-generated/> FORK: made by tools/gen-raidwide-profiles.js from Cactbot's timelines and trigger IDs (Apache-2.0). Do not edit by hand.
namespace BossMod.Fork;

internal static class RaidwideProfileTable
{
    // action id (cast or hit), big, bleed, hits in a row, seconds until the next big or multi-hit raidwide (0 = none soon)
    public static readonly RaidwideProfile[] Entries =
    [
${rows.join('\n')}
    ];
}
`);
if (reportFile) fs.writeFileSync(reportFile, ['fight\ttime\tname\tkind\thits\tnext big in\tids', ...report].join('\n'));
console.log(`${fights} dungeon/trial timelines, ${report.length} raidwides on them, ${rows.length} ids; big ${[...profiles.values()].filter(p => p.kinds.has('big')).length}, multi-hit ${[...profiles.values()].filter(p => p.hits > 1).length}`);
