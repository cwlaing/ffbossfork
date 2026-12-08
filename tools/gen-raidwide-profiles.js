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
function r0(rs) { return rs.includes('hpTo1Aoe') ? 'hp1' : 'normal'; } // HP to 1: mitigation is pointless, heal after

const baseName = n => n.replace(/\s*\(.*?\)\s*$/, '').replace(/\s+(\d+|x\d+)$/i, '').trim();

const ovFile = path.join(__dirname, 'raidwide-overrides.json');
const overrides = fs.existsSync(ovFile) ? JSON.parse(fs.readFileSync(ovFile, 'utf8')) : {};
// BossMod's own raidwide components in dungeon, trial and extreme modules: IDs Cactbot doesn't call get a plain profile
// (BossMod already warns about them; this lets the suggestion pick a skill and lets the overrides below mark them)
const bmRoot = path.join(__dirname, '../BossMod/Modules');
const csWalk = d => fs.readdirSync(d, { withFileTypes: true }).flatMap(e => e.isDirectory() ? csWalk(path.join(d, e.name)) : e.name.endsWith('.cs') ? [path.join(d, e.name)] : []);
const bmList = [];
const singleTarget = new Set(); // IDs BossMod lists as single-target (visual casts)
const aidName = new Map(); // every BossMod action name, for IDs Cactbot gives no name
for (const exp of fs.readdirSync(bmRoot, { withFileTypes: true }).filter(e => e.isDirectory())) {
  for (const kindDir of ['Dungeon', 'Trial', 'Extreme']) {
    const root = path.join(bmRoot, exp.name, kindDir);
    if (!fs.existsSync(root)) continue;
    for (const fightDir of fs.readdirSync(root, { withFileTypes: true }).filter(e => e.isDirectory())) {
      const files = csWalk(path.join(root, fightDir.name)).map(f => ({ f, s: fs.readFileSync(f, 'utf8') }));
      // AID names per file, falling back to the folder (some fights keep their enums in a shared file)
      const folderAid = new Map();
      const fileAid = new Map();
      for (const { f, s } of files) {
        const m = new Map();
        const en = s.match(/enum AID\s*:?\s*\w*\s*\{([\s\S]*?)\n\}/);
        if (en) for (const x of en[1].matchAll(/^\s*(\w+)\s*=\s*(0x[0-9A-Fa-f]+|\d+)[^\n]*/gm)) { const v = Number(x[2]).toString(16).toUpperCase(); m.set(x[1], v); if (/single-target/.test(x[0])) singleTarget.add(v); if (!aidName.has(v)) aidName.set(v, x[1]); if (!folderAid.has(x[1])) folderAid.set(x[1], v); }
        fileAid.set(f, m);
      }
      for (const { f, s } of files) {
        const rel = path.relative(bmRoot, f).split(path.sep).join('/');
        for (const c of s.matchAll(/Components\.Raidwide(Cast|Casts|CastDelay|Instant)\(module,\s*([^;]*?)\)\s*[;{]/g)) {
          // RaidwideCastDelay(visual, aoe, ...) - both IDs; the others list every ID they react to
          for (const n of c[2].matchAll(/\(uint\)AID\.(\w+)/g)) {
            const id = fileAid.get(f).get(n[1]) ?? folderAid.get(n[1]);
            if (!id) continue;
            bmList.push({ id, rel, name: n[1].replace(/([a-z])([A-Z])/g, '$1 $2') });
          }
        }
      }
    }
  }
}

const bmIds = new Set(bmList.map(x => x.id));
const heavyId = id => overrides[id] && (overrides[id].big || overrides[id].hits > 1);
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
  if (!rw.length && !hasTl) continue;
  for (const r of rw) for (const id of r.ids) extra.push({ id, kind: r.kind, hits: r.hits, fight: rel, trigger: r.trigger.replace(/\\'/g, "'") });

  // every raidwide occurrence on the timeline: where its damage line is, its kind and hit count
  const occ = [];
  for (let i = 0; i < lines.length; ++i) {
    const L = lines[i];
    let r = rw.find(r => L.ids.some(id => r.ids.has(id)) || r.re && r.re.test(L.name));
    if (!r) {
      const known = L.ids.find(id => bmIds.has(id) || overrides[id] && !overrides[id].exclude);
      if (!known) continue;
      const ov = overrides[known] ?? {};
      r = { ids: new Set(), kind: ov.big ? 'big' : 'normal', hits: ov.hits ?? 1, trigger: L.name };
    }
    // the damage line: this one if it's named. A "--sync--" line belongs to a nearby named line only if that line is itself a
    // known raidwide (the same attack logged twice: just before it, or its hit up to FIND_HIT s later). Otherwise it stands
    // alone: the neighbours are usually different attacks (Yuweyawata's Soulweave, Barbariccia's Upbraid).
    let j = i;
    if (L.name.startsWith('--')) {
      const knownRw = n => n.ids.some(id => r.ids.has(id) || bmIds.has(id) || overrides[id] && !overrides[id].exclude) || r.re && r.re.test(n.name);
      j = -1;
      for (let b = i - 1; b >= 0 && L.t - lines[b].t <= 2; --b)
        if (!lines[b].name.startsWith('--')) { if (knownRw(lines[b])) j = b; break; }
      if (j < 0)
        for (let a = i + 1; a < lines.length && lines[a].t - L.t <= FIND_HIT; ++a)
          if (!lines[a].name.startsWith('--') && knownRw(lines[a])) { j = a; break; }
    }
    const D = j >= 0 ? lines[j] : { t: L.t, name: '(' + r.trigger.replace(/\\'/g, "'") + ')', ids: [] };
    const base = baseName(D.name);
    // hits: "x5" counts 5; a "(cast)" line is no hit itself; "(puddles)" and other side effects aren't hits on the party
    // a line whose IDs BossMod lists as single-target is the boss's visual cast, not a hit on the party
    const visualOnly = ln => ln.ids.length > 0 && ln.ids.every(id => singleTarget.has(id));
    const castOnly = ln => /\((cast|castbar|pre-cast|telegraph|rotate)\)/i.test(ln.name) || visualOnly(ln);
    const isHit = ln => (!/\(/.test(ln.name) || /\((big|damage|hit|final)\)/i.test(ln.name)) && !visualOnly(ln);
    const count = n => { const x = n.match(/\bx(\d+)\b/i); return x ? +x[1] : 1; };
    let hits = castOnly(D) ? 0 : count(D.name), last = D.t + (D.dur || 0), k = (j >= 0 ? j : i) + 1;
    for (; k < lines.length; ++k) {
      if (lines[k].name.startsWith('--')) continue;
      if (lines[k].t - last > MULTI_GAP) break;
      if (baseName(lines[k].name) === base && isHit(lines[k])) { hits += count(lines[k].name); last = lines[k].t + (lines[k].dur || 0); }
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
      if (occ[b].kind === 'big' || occ[b].hits > 1 || [...occ[b].ids].some(heavyId)) { nextBig = occ[b].t - o.t; break; }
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
for (const p of profiles.values()) p.src = 'cactbot';
let bmAdded = 0;
for (const { id, rel, name } of bmList) {
  const p = profiles.get(id);
  if (p) { if (p.src === 'cactbot') p.src = 'both'; p.bm = rel; continue; }
  profiles.set(id, { id, kinds: new Set(['normal']), hits: 1, nextBig: [0], fight: rel.replace(/[/][^/]*$/, ''), name, src: 'bossmod', bm: rel });
  ++bmAdded;
}

// hand-checked corrections (wiki and fight notes): tools/raidwide-overrides.json, keyed by hex action ID
let ovUsed = 0;
for (const [hex, o] of Object.entries(overrides)) {
  if (hex.startsWith('_')) continue;
  const id = hex.toUpperCase();
  const p = profiles.get(id) ?? { id, kinds: new Set(['normal']), hits: 1, nextBig: [0], fight: o.fight ?? '?', name: o.name ?? '?', src: 'manual' };
  if (o.exclude) { profiles.delete(id); ++ovUsed; continue; }
  if (o.big !== undefined) { p.kinds.delete('big'); p.kinds.delete('normal'); if (o.big) p.kinds.add('big'); else if (!p.kinds.size) p.kinds.add('normal'); }
  if (o.hpTo1 !== undefined) { if (o.hpTo1) { p.kinds.add('hp1'); p.kinds.delete('big'); } else p.kinds.delete('hp1'); }
  if (o.bleed !== undefined) { if (o.bleed) p.kinds.add('bleed'); else p.kinds.delete('bleed'); }
  if (o.hits !== undefined) p.hits = o.hits;
  if (o.nextBigIn !== undefined) p.nextBig = [o.nextBigIn];
  if (o.name) p.name = o.name;
  p.checked = o.note ?? 'checked';
  profiles.set(id, p);
  ++ovUsed;
}
for (const p of profiles.values()) if (!p.name || p.name === '?') p.name = (aidName.get(p.id) ?? '').replace(/([a-z])([A-Z])/g, '$1 $2');
// one profile per id: the strongest kind seen; "next big" = the shortest gap seen (0 = none), so we save when in doubt
const rows = [...profiles.values()].sort((a, b) => parseInt(a.id, 16) - parseInt(b.id, 16)).map(p => {
  const big = p.kinds.has('big'), bleed = p.kinds.has('bleed');
  const gaps = p.nextBig.filter(x => x > 0);
  const next = gaps.length ? Math.min(...gaps) : 0;
  return `        new(0x${p.id}, ${big ? 'true' : 'false'}, ${bleed ? 'true' : 'false'}, ${p.hits}, ${next.toFixed(0)}f${p.kinds.has('hp1') ? ', HpTo1: true' : ''}), // ${p.fight}: ${p.name.replace(/[^\x20-\x7E]/g, '')}`;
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
if (reportFile) {
  fs.writeFileSync(reportFile, ['fight\ttime\tname\tkind\thits\tnext big in\tids', ...report].join('\n'));
  // one line per ID, for checking fight by fight
  const byId = [...profiles.values()].sort((a, b) => (a.bm ?? a.fight).localeCompare(b.bm ?? b.fight) || parseInt(a.id, 16) - parseInt(b.id, 16)).map(p => {
    const gaps = p.nextBig.filter(x => x > 0);
    return [p.bm ?? p.fight, p.id, p.name, p.kinds.has('big') ? 'big' : p.kinds.has('hp1') ? 'hp1' : '', p.kinds.has('bleed') ? 'bleed' : '', p.hits, gaps.length ? Math.min(...gaps).toFixed(0) : '', p.src, p.checked ?? '', /^0[0-9]-/.test(p.fight) ? p.fight : ''].join('\t');
  });
  fs.writeFileSync(reportFile.replace(/\.tsv$/, '-by-id.tsv'), ['fight\tid\tname\tbig\tbleed\thits\tnext big in\tsource\tchecked\tcactbot', ...byId].join('\n'));
}
console.log(`BossMod modules added ${bmAdded} raidwide IDs; ${ovUsed} hand-checked overrides`);
console.log(`${fights} dungeon/trial timelines, ${report.length} raidwides on them, ${rows.length} ids; big ${[...profiles.values()].filter(p => p.kinds.has('big')).length}, multi-hit ${[...profiles.values()].filter(p => p.hits > 1).length}`);
