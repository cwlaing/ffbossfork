// FORK: builds BossMod/Fork/Callouts/FallbackCalloutTable.g.cs from a Cactbot checkout.
// Only IDs, zones and our own callout categories are taken; no Cactbot wording ends up in the plugin.
// Cactbot is Apache-2.0 (https://github.com/OverlayPlugin/cactbot); see FORK.md.
//
// usage: node tools/gen-fallback-callouts.js research/cactbot BossMod/Fork/Callouts/FallbackCalloutTable.g.cs [research/audit/audit.json]
// With the audit file (from tools/audit-callouts.js), entries for triggers that BossMod's fight module misses or calls
// differently are marked FillsGap, so they also run while that module is active.
const fs = require('fs'), path = require('path');
const [cbRoot, outFile, auditFile] = process.argv.slice(2);
const GAP_STATUS = new Set(['UNHANDLED', 'NO-MATCH', 'DIFFERENT']);
const GAP_NEED = new Set(['RW', 'TB', 'STACK', 'SPREAD', 'KB', 'GAZE', 'TOWER']);
const gaps = new Set(auditFile ? JSON.parse(fs.readFileSync(auditFile, 'utf8')).filter(r => GAP_STATUS.has(r.status) && GAP_NEED.has(r.need)).map(r => r.fight + '|' + r.trigger) : []);
// Checked by hand against the BossMod module: real misses whose Cactbot trigger is too conditional to take automatically.
const MANUAL = [
  // P5S: BossMod only counts the second buster (ToxicCrunchAOE, no cast); Cactbot hides it from the off-tank only
  { fight: '06-ew/raid/p5s', trigger: 'Cast', id: '784A', callout: 'Tankbuster' },
  // Interphos: Royal Banishment hits everyone 5 times; BossMod's RoyalBanishmentRaidwide is written but never switched on
  { fight: '07-dt/trial/queen-eternal', trigger: 'Cast', id: '8F24', callout: 'Raidwide' },
  // Alexandria, Eliminator: Elimination is a raidwide (no-cast hit) before the lasers; nothing calls it
  { fight: '07-dt/dungeon/alexandria', trigger: 'Cast', id: '8FBB', callout: 'Raidwide' },
];
// a trigger with its own condition (other than "is it on me") depends on fight state we don't track
// (a bare "return;" in its output means it sometimes says nothing, which is the same thing)
const plainCondition = body => !/\breturn;|return undefined/.test(body)
  && (!/\bcondition:/.test(body) || /condition: Conditions\.targetIsYou\(\),/.test(body) && (body.match(/\bcondition:/g) || []).length === 1);

const zoneSrc = fs.readFileSync(path.join(cbRoot, 'resources/zone_id.ts'), 'utf8');
const zones = Object.fromEntries([...zoneSrc.matchAll(/'(\w+)': (\d+),/g)].map(m => [m[1], +m[2]]));

function walk(d) { return fs.readdirSync(d, { withFileTypes: true }).flatMap(e => e.isDirectory() ? walk(path.join(d, e.name)) : e.name.endsWith('.ts') ? [path.join(d, e.name)] : []); }

// Cactbot response helper -> our callout id
const responses = {
  aoe: 'Raidwide', bigAoe: 'Raidwide', bleedAoe: 'Raidwide',
  tankBuster: 'Tankbuster', tankBusterSwap: 'Tankbuster', sharedTankBuster: 'Tankbuster', tankCleave: 'Tankbuster',
  tankBusterOnYou: 'Tankbuster', tankCleaveOnYou: 'Tankbuster', miniBuster: 'Tankbuster',
  spread: 'Spread', spreadThenStack: 'Spread', hpTo1Aoe: 'Raidwide',
  stackMarker: 'Stack', stackMarkerOn: 'Stack', stackOnPlayer: 'Stack', stackPartner: 'Stack', stacks: 'Stack', doritoStack: 'Stack', stackThenSpread: 'Stack',
  stackMiddle: 'Stack', stackInTower: 'Stack',
  knockback: 'Knockback', knockbackOn: 'Knockback', getUnder: 'GetIn',
  lookAway: 'LookAway', lookAwayFromSource: 'LookAway', lookAwayFromTarget: 'LookAway', lookTowards: 'LookAt',
  getOut: 'GetOut', getIn: 'GetIn', getOutThenIn: 'GetOut', getInThenOut: 'GetIn', outOfMelee: 'GetOut', goIntoMiddle: 'GetIn', goMiddle: 'GetIn',
  getBehind: 'Behind', goFront: 'Front', goFrontOrSides: 'Front', goSides: 'Sides', awayFromFront: 'Behind',
  getTowers: 'Tower', getTogether: 'Stack',
  // Cactbot says "Move!" for these (dodge puddles, don't freeze), and "Stop moving!"/"Stop everything!" for pyretic-style debuffs
  moveAway: 'Move', moveAround: 'Move', stopMoving: 'StopEverything', stopEverything: 'StopEverything',
  breakChains: 'BreakTether', killAdds: 'KillAdds', killExtraAdd: 'KillAdds',
  interrupt: 'Interrupt', interruptIfPossible: 'Interrupt', stunOrInterruptIfPossible: 'Interrupt',
};
// plain-English output -> our callout id: first step only ("Out => In" -> GetOut)
const words = [
  [/look away|face away|turn away/, 'LookAway'], [/knockback/, 'Knockback'], [/tower/, 'Tower'],
  [/spread/, 'Spread'], [/stack/, 'Stack'], [/behind/, 'Behind'], [/\bsides?\b/, 'Sides'], [/\bfront\b/, 'Front'],
  [/^(get |go )?in\b|get under|go under/, 'GetIn'], [/^(get |go )?out\b|away from/, 'GetOut'],
  [/tank ?buster/, 'Tankbuster'], [/^(big )?aoe$/, 'Raidwide'],
  [/^stop (moving|everything)/, 'StopEverything'], [/^move!?$/, 'Move'],
];
function classifyText(text) {
  const first = text.toLowerCase().split('=>')[0].trim();
  if (first.includes('${')) return null;
  for (const [re, id] of words) if (re.test(first)) return id;
  return null;
}
// A trigger may pick between several outputs depending on the fight's state, which we don't track.
// Only use it when every output it can say starts with the same kind of call.
function classify(body) {
  const rs = [...body.matchAll(/Responses\.(\w+)\(/g)].map(m => responses[m[1]] || null);
  if (rs.length) return rs.every(id => id === rs[0]) ? rs[0] : null;
  // own wording, or Cactbot's shared outputs by name (Outputs.stackOnPlayer -> "stack on player")
  const texts = [...body.matchAll(/en: '([^']*)'|Outputs\.(\w+)/g)].map(m => m[1] ?? m[2].replace(/([A-Z])/g, ' $1').toLowerCase());
  if (!texts.length) return null;
  const ids = texts.map(classifyText);
  return ids.every(id => id === ids[0]) ? ids[0] : null;
}

const entries = new Map();
let files = 0;
for (const f of walk(path.join(cbRoot, 'ui/raidboss/data'))) {
  const rel = path.relative(path.join(cbRoot, 'ui/raidboss/data'), f).split(path.sep).join('/');
  if (/^(00-misc|99-custom)\//.test(rel)) continue;
  const src = fs.readFileSync(f, 'utf8');
  if (/getHeadmarkerId|headmarkerOffset|decOffset/.test(src)) { /* headmarker ids are relative in these files; casts still fine */ }
  const zm = src.match(/zoneId: (ZoneId\.\w+|\[[^\]]*\])/);
  if (!zm) continue;
  const zids = [...zm[1].matchAll(/ZoneId\.(\w+)/g)].map(m => zones[m[1]]).filter(x => x);
  if (!zids.length) continue;
  files++;
  for (const m of MANUAL.filter(m => rel === m.fight + '.ts')) for (const z of zids) {
    const kind = { Cast: 0, HeadMarker: 1, Ability: 2 }[m.trigger];
    entries.set(`${z}:${kind}:${m.id}`, { z, kind, id: parseInt(m.id, 16), callout: m.callout, onlyMe: false, src: rel, gap: true, delay: 0 });
  }
  const consts = {}; // const headMarkerData = { 'name': '0158', ... }
  for (const m of src.matchAll(/const (\w+) = \{([\s\S]*?)\n\}/g)) for (const kv of m[2].matchAll(/'?(\w+)'?: '([0-9A-Fa-f]{4})'/g)) consts[m[1] + '.' + kv[1]] = kv[2];
  const relative = /getHeadmarkerId|headmarkerOffset|decOffset/.test(src);

  // timeline triggers fire on an ability *name* in the fight's timeline file; resolve names to ability ids through it
  const tlm = src.match(/timelineFile: '([^']+)'/);
  const tlPath = tlm && path.join(path.dirname(f), tlm[1]);
  if (tlPath && fs.existsSync(tlPath)) {
    const byName = [];
    for (const m of fs.readFileSync(tlPath, 'utf8').matchAll(/^\s*[\d.]+ "([^"]+)"[^\n]*?Ability \{ id: (\[[^\]]*\]|"[0-9A-Fa-f]+")/gm))
      byName.push([m[1], [...m[2].matchAll(/"([0-9A-Fa-f]+)"/g)].map(x => x[1])]);
    for (const t of src.matchAll(/\{\r?\n( *)  id: '((?:[^'\\]|\\.)+)',\r?\n\1  regex: \/((?:[^/\\\n]|\\.)+)\/,([\s\S]*?)\r?\n\1\},/g)) {
      const callout = classify(t[4]);
      if (!callout) continue;
      let re;
      try { re = new RegExp(t[3]); } catch { continue; }
      const onlyMe = /OnYou\(/.test(t[4]) && callout !== 'Tankbuster';
      for (const [name, ids] of byName) {
        if (!re.test(name)) continue;
        for (const z of zids) for (const id of ids) {
          const key = `${z}:0:${id.toUpperCase().padStart(4, '0')}`;
          const gap = gaps.has(rel.replace(/\.ts$/, '') + '|' + t[2].replace(/\\'/g, "'")) && plainCondition(t[4]);
          if (!entries.has(key)) entries.set(key, { z, kind: 0, id: parseInt(id, 16), callout, onlyMe, src: rel, gap });
          else if (gap) entries.get(key).gap = true;
        }
      }
    }
  }
  for (const t of src.matchAll(/\{\r?\n( *)  id: '((?:[^'\\]|\\.)+)',\r?\n\1  type: '(\w+)',([\s\S]*?)\r?\n\1\},/g)) {
    const type = t[3], body = t[4];
    if (type !== 'StartsUsing' && type !== 'HeadMarker' && type !== 'Ability') continue;
    // ability triggers often call the next step of a fight; only take ones that don't depend on fight state
    if (type === 'Ability' && !plainCondition(body)) continue;
    if (type === 'HeadMarker' && relative) continue;
    const nr = body.match(/netRegex: \{([^}]*)\}/);
    if (!nr) continue;
    let ids = [];
    const lit = nr[1].match(/\bid: (\[[^\]]*\]|'[^']*')/);
    if (lit) ids = [...lit[1].matchAll(/'([0-9A-Fa-f]{2,5})'/g)].map(x => x[1]); // old ARR fights use 3-digit ids
    else {
      const ref = nr[1].match(/\bid: (\w+)\[?'?\.?(\w+)'?\]?/);
      if (ref && consts[ref[1] + '.' + ref[2]]) ids = [consts[ref[1] + '.' + ref[2]]];
    }
    if (!ids.length) continue;
    const callout = classify(body);
    if (!callout) continue;
    const onlyMe = /Conditions\.targetIsYou\(\)/.test(body) || /OnYou\(/.test(body) && callout !== 'Tankbuster';
    const gap = gaps.has(rel.replace(/\.ts$/, '') + '|' + t[2].replace(/\\'/g, "'")) && plainCondition(body);
    const dm = body.match(/delaySeconds: ([\d.]+),/);
    const delay = type === 'Ability' && dm ? +dm[1] : 0;
    for (const z of zids) for (const id of ids) {
      const kind = type === 'HeadMarker' ? 1 : type === 'Ability' ? 2 : 0;
      const key = `${z}:${kind}:${id.toUpperCase()}`;
      if (!entries.has(key)) entries.set(key, { z, kind, id: parseInt(id, 16), callout, onlyMe, src: rel, gap, delay });
      else if (gap) entries.get(key).gap = true;
    }
  }
}

const lines = [...entries.values()].sort((a, b) => a.z - b.z || a.kind - b.kind || a.id - b.id)
  .map(e => `        new(${e.z}, 0x${e.id.toString(16).toUpperCase()}, FallbackTrigger.${['Cast', 'HeadMarker', 'Ability'][e.kind]}, CalloutId.${e.callout}, ${e.onlyMe ? 'true' : 'false'}${e.gap || e.delay ? `, ${e.gap ? 'true' : 'false'}` : ''}${e.delay ? `, ${e.delay}f` : ''}), // ${e.src.replace(/\.ts$/, '')}`);
const out = `// <auto-generated/> FORK: made by tools/gen-fallback-callouts.js from Cactbot's trigger IDs (Apache-2.0). Do not edit by hand.
namespace BossMod.Fork;

internal static class FallbackCalloutTable
{
    // territory, action or head-marker id, what fires it, callout, only when it targets me, fills a gap in BossMod's module, delay after an ability
    public static readonly FallbackCalloutEntry[] Entries =
    [
${lines.join('\n')}
    ];
}
`;
fs.writeFileSync(outFile, out);
console.log(`${files} fight files, ${entries.size} entries, ${[...entries.values()].filter(e => e.gap).length} fill module gaps, ${[...entries.values()].filter(e => e.kind === 2).length} on abilities`);
