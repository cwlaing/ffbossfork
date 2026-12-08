// FORK: builds BossMod/Fork/Callouts/FallbackCalloutTable.g.cs from a Cactbot checkout.
// Only IDs, zones and our own callout categories are taken; no Cactbot wording ends up in the plugin.
// Cactbot is Apache-2.0 (https://github.com/OverlayPlugin/cactbot); see FORK.md.
//
// usage: node tools/gen-fallback-callouts.js research/cactbot BossMod/Fork/Callouts/FallbackCalloutTable.g.cs
const fs = require('fs'), path = require('path');
const [cbRoot, outFile] = process.argv.slice(2);

const zoneSrc = fs.readFileSync(path.join(cbRoot, 'resources/zone_id.ts'), 'utf8');
const zones = Object.fromEntries([...zoneSrc.matchAll(/'(\w+)': (\d+),/g)].map(m => [m[1], +m[2]]));

function walk(d) { return fs.readdirSync(d, { withFileTypes: true }).flatMap(e => e.isDirectory() ? walk(path.join(d, e.name)) : e.name.endsWith('.ts') ? [path.join(d, e.name)] : []); }

// Cactbot response helper -> our callout id
const responses = {
  aoe: 'Raidwide', bigAoe: 'Raidwide', bleedAoe: 'Raidwide',
  tankBuster: 'Tankbuster', tankBusterSwap: 'Tankbuster', sharedTankBuster: 'Tankbuster', tankCleave: 'Tankbuster',
  tankBusterOnYou: 'Tankbuster', tankCleaveOnYou: 'Tankbuster', miniBuster: 'Tankbuster',
  spread: 'Spread', moveAway: 'Spread', spreadThenStack: 'Spread',
  stackMarker: 'Stack', stackMarkerOn: 'Stack', stackOnPlayer: 'Stack', stackPartner: 'Stack', stacks: 'Stack', doritoStack: 'Stack', stackThenSpread: 'Stack',
  knockback: 'Knockback', knockbackOn: 'Knockback', getUnder: 'GetIn',
  lookAway: 'LookAway', lookAwayFromSource: 'LookAway', lookAwayFromTarget: 'LookAway', lookTowards: 'LookAt',
  getOut: 'GetOut', getIn: 'GetIn', getOutThenIn: 'GetOut', getInThenOut: 'GetIn', outOfMelee: 'GetOut', goIntoMiddle: 'GetIn', goMiddle: 'GetIn',
  getBehind: 'Behind', goFront: 'Front', goFrontOrSides: 'Front', goSides: 'Sides', awayFromFront: 'Behind',
  getTowers: 'Tower', getTogether: 'Stack',
};
// plain-English output -> our callout id: first step only ("Out => In" -> GetOut)
const words = [
  [/look away|face away|turn away/, 'LookAway'], [/knockback/, 'Knockback'], [/tower/, 'Tower'],
  [/spread/, 'Spread'], [/stack/, 'Stack'], [/behind/, 'Behind'], [/\bsides?\b/, 'Sides'], [/\bfront\b/, 'Front'],
  [/^(get |go )?in\b|get under|go under/, 'GetIn'], [/^(get |go )?out\b|away from/, 'GetOut'],
  [/tank ?buster/, 'Tankbuster'], [/^(big )?aoe$/, 'Raidwide'],
];
function classify(body) {
  const r = body.match(/Responses\.(\w+)\(/);
  if (r) return responses[r[1]] || null;
  const en = body.match(/en: '([^']*)'/);
  if (!en) return null;
  const first = en[1].toLowerCase().split('=>')[0].trim();
  if (first.includes('${')) return null;
  for (const [re, id] of words) if (re.test(first)) return id;
  return null;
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
          if (!entries.has(key)) entries.set(key, { z, kind: 0, id: parseInt(id, 16), callout, onlyMe, src: rel });
        }
      }
    }
  }
  for (const t of src.matchAll(/\{\r?\n( *)  id: '((?:[^'\\]|\\.)+)',\r?\n\1  type: '(\w+)',([\s\S]*?)\r?\n\1\},/g)) {
    const type = t[3], body = t[4];
    if (type !== 'StartsUsing' && type !== 'HeadMarker') continue;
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
    for (const z of zids) for (const id of ids) {
      const kind = type === 'HeadMarker' ? 1 : 0;
      const key = `${z}:${kind}:${id.toUpperCase()}`;
      if (!entries.has(key)) entries.set(key, { z, kind, id: parseInt(id, 16), callout, onlyMe, src: rel });
    }
  }
}

const lines = [...entries.values()].sort((a, b) => a.z - b.z || a.kind - b.kind || a.id - b.id)
  .map(e => `        new(${e.z}, 0x${e.id.toString(16).toUpperCase()}, ${e.kind ? 'true' : 'false'}, CalloutId.${e.callout}, ${e.onlyMe ? 'true' : 'false'}), // ${e.src.replace(/\.ts$/, '')}`);
const out = `// <auto-generated/> FORK: made by tools/gen-fallback-callouts.js from Cactbot's trigger IDs (Apache-2.0). Do not edit by hand.
namespace BossMod.Fork;

internal static class FallbackCalloutTable
{
    // territory, action or head-marker id, is head marker, callout, only when it targets me
    public static readonly FallbackCalloutEntry[] Entries =
    [
${lines.join('\n')}
    ];
}
`;
fs.writeFileSync(outFile, out);
console.log(`${files} fight files, ${entries.size} entries`);
