// FORK: audit. For every Cactbot trigger in every fight: which BossMod ability/icon/status/tether it matches, which
// component (or timeline state) handles it, and whether BossMod Calls' overlay turns that into a callout of the same kind.
//
// usage: node tools/audit-callouts.js research/cactbot BossMod research/audit
// writes research/audit/audit.json (every trigger) and research/audit/gaps.tsv (everything not covered)
const fs = require('fs'), path = require('path');
const [cbRoot, bmRoot, outDir] = process.argv.slice(2);
fs.mkdirSync(outDir, { recursive: true });
const walk = (d, ext) => fs.readdirSync(d, { withFileTypes: true }).flatMap(e => e.isDirectory() ? walk(path.join(d, e.name), ext) : e.name.endsWith(ext) ? [path.join(d, e.name)] : []);
const rel = (root, f) => path.relative(root, f).split(path.sep).join('/');

// ---------------------------------------------------------------- our callout categories
// What a Cactbot trigger asks the player to do, and what our overlay can call, in the same vocabulary.
const CAT_ORDER = ['STOP', 'GAZE', 'KB', 'TOWER', 'STACK', 'SPREAD', 'BAIT', 'TB', 'RW', 'TETHER', 'SWAP', 'INTERRUPT', 'ADDS', 'CLEANSE', 'HIDE', 'DODGE', 'INFO'];
const RESP = {
  tankBuster: 'TB', tankBusterSwap: 'TB', tankCleave: 'TB', sharedTankBuster: 'TB', miniBuster: 'TB',
  aoe: 'RW', bigAoe: 'RW', bleedAoe: 'RW',
  spread: 'SPREAD', protean: 'SPREAD', spreadThenStack: 'SPREAD', moveAway: 'SPREAD',
  stackMarker: 'STACK', getTogether: 'STACK', stackMarkerOn: 'STACK', stackMiddle: 'STACK', doritoStack: 'STACK', stackPartner: 'STACK', healerGroups: 'STACK', stackThenSpread: 'STACK',
  stackInTower: 'TOWER', getTowers: 'TOWER',
  knockback: 'KB', knockbackOn: 'KB', drawIn: 'KB',
  lookTowards: 'GAZE', lookAway: 'GAZE', lookAwayFromTarget: 'GAZE', lookAwayFromSource: 'GAZE',
  killAdds: 'ADDS', killExtraAdd: 'ADDS',
  stunOrInterruptIfPossible: 'INTERRUPT', interrupt: 'INTERRUPT', interruptIfPossible: 'INTERRUPT',
  preyOn: 'BAIT', awayFrom: 'BAIT', meteorOnYou: 'BAIT', earthshaker: 'BAIT',
  stopMoving: 'STOP', stopEverything: 'STOP', moveAround: 'STOP',
  breakChains: 'TETHER', moveChainsTogether: 'TETHER',
  sleep: 'INFO', stun: 'INFO', stunIfPossible: 'INFO', wakeUp: 'INFO', rolePositions: 'INFO',
};
const OUT = {
  aoe: 'RW', bigAoe: 'RW', bleedAoe: 'RW',
  tankBuster: 'TB', miniBuster: 'TB', tankBusterOnPlayer: 'TB', tankBusterOnYou: 'TB', tankBusters: 'TB', tetherBusters: 'TB', avoidTetherBusters: 'TB',
  tankCleave: 'TB', tankBusterCleaves: 'TB', tankBusterCleavesOnYou: 'TB', avoidTankCleave: 'TB', avoidTankCleaves: 'TB', tankCleaveOnYou: 'TB',
  sharedTankbuster: 'TB', sharedTankbusterOnYou: 'TB', sharedTankbusterOnPlayer: 'TB', tankSwap: 'SWAP',
  spread: 'SPREAD', defamationOnYou: 'BAIT', protean: 'SPREAD', stackMarker: 'STACK', getTogether: 'STACK', healerGroups: 'STACK',
  stackOnYou: 'STACK', stackOnPlayer: 'STACK', stackPartner: 'STACK', stackMiddle: 'STACK', stackInTower: 'TOWER', baitPuddles: 'BAIT',
  stacks: 'STACK', doritoStack: 'STACK', spreadThenStack: 'SPREAD', stackThenSpread: 'STACK',
  drawIn: 'KB', knockback: 'KB', knockbackOnYou: 'KB', knockbackOnPlayer: 'KB',
  lookTowardsBoss: 'GAZE', lookAway: 'GAZE', lookAwayFromPlayer: 'GAZE', lookAwayFromTarget: 'GAZE',
  killAdds: 'ADDS', killExtraAdd: 'ADDS', interruptTarget: 'INTERRUPT', preyOnYou: 'BAIT', preyOnPlayer: 'BAIT',
  awayFromGroup: 'BAIT', awayFromPlayer: 'BAIT', meteorOnYou: 'BAIT', stopMoving: 'STOP', stopEverything: 'STOP', moveAway: 'SPREAD', moveAround: 'STOP',
  breakChains: 'TETHER', moveChainsTogether: 'TETHER', earthshakerOnYou: 'BAIT', closeTethersWithPlayer: 'TETHER', farTethersWithPlayer: 'TETHER',
  getTowers: 'TOWER', sleepTarget: 'INFO', stunTarget: 'INFO', wakeUp: 'INFO', rolePositions: 'INFO', unknown: 'INFO',
  tank: 'INFO', healer: 'INFO', dps: 'INFO', next: 'INFO', and: 'INFO', or: 'INFO',
};
const DODGE_OUT = /^(getBehind|goFrontOrSides|goFront|getUnder|in|out|outOfMelee|outOfHitbox|inThenOut|outThenIn|backThenFront|frontThenBack|sidesThenFrontBack|frontBackThenSides|goIntoMiddle|front|back|right|rightEast|left|leftWest|getLeftAndWest|getRightAndEast|leftThenRight|rightThenLeft|goFrontBack|sides|middle|clockwise|counterclockwise|awayFromFront|cardinals|intercards|north|south|east|west|northwest|northeast|southwest|southeast|dir\w+)$/;
const DODGE_RESP = /^(getBehind|goFrontOrSides|getUnder|getIn|getOut|outOfMelee|getInThenOut|getIntercards|getOutThenIn|getBackThenFront|getFrontThenBack|getSidesThenFrontBack|getFrontBackThenSides|goFront|goMiddle|goRight|goLeft|goWest|goEast|goLeftThenRight|goRightThenLeft|goFrontBack|goSides|awayFromFront)$/;
// free text (Cactbot "en:" strings and BossMod hint text) -> category; first match wins
const TEXT = [
  [/stop everything|stop moving|pyretic|don'?t move|keep moving|move around|freez/, 'STOP'],
  [/look away|face away|turn away|look at|look towards|gaze|eye/, 'GAZE'],
  [/knockback|knock back|knocked|draw in|pull in/, 'KB'],
  [/tower|soak/, 'TOWER'],
  [/gtfo/, 'DODGE'],
  [/stack|share|together|partner|healer group|line up/, 'STACK'],
  [/spread|defamation|away from (party|raid|group|others)|bait away|protean/, 'SPREAD'],
  [/bait|prey|puddle|meteor|marker on you|on you/, 'BAIT'],
  [/tank ?buster|buster|cleave on|tank cleave/, 'TB'],
  [/raidwide|^(big )?aoe$|\baoe\b.*(party|raid)|party (damage|aoe)/, 'RW'],
  [/tether|chain/, 'TETHER'],
  [/provoke|taunt|tank swap|swap tank|pass aggro|shirk/, 'SWAP'],
  [/interrupt/, 'INTERRUPT'],
  [/kill|target|focus|add\b|adds\b/, 'ADDS'],
  [/cleanse|esuna|doom|heal to full/, 'CLEANSE'],
  [/hide|line of sight|behind (the )?(pillar|crystal|rock|boulder|wall)/, 'HIDE'],
  [/out\b|in\b|under|behind|front|sides?\b|north|south|east|west|left|right|middle|center|centre|corner|edge|safe|avoid|dodge|away|cardinal|intercard|clockwise|close|far|platform|go to/, 'DODGE'],
];
const textCat = t => { const l = t.toLowerCase(); for (const [re, c] of TEXT) if (re.test(l)) return c; return null; };
const primary = cats => CAT_ORDER.find(c => cats.has(c)) || 'INFO';

// ---------------------------------------------------------------- BossMod: enums, classes, usages
const enumsByValue = { AID: new Map(), IconID: new Map(), SID: new Map(), TetherID: new Map() }; // value -> [{ns, name}]
const classes = new Map(); // key ns|Name -> {ns, name, base, body, file}
const compClasses = new Map(); // Components.Name -> {name, base, body}
const filesByNs = new Map();
const membersByNs = new Map(); // ns -> [{enumName, name}]
// Cactbot often keys on the boss's wind-up cast ("FooVisual"), BossMod on the hit that follows ("FooAOE"): same stem
const SUFFIX = /(Visual|Vis|Cast|Telegraph|Tell|Boss|Helper|Actual|Real|AOEs?|Aoe|AoE|Instant|First|Second|Third|Fourth|Rest|Repeat|Hits?|Damage|Initial|Start|End|Fake|Dummy|Marker|Icon|Left|Right|L|R|N|S|E|W|Cone|Circle|Rect|Line|Donut|Enrage|Single|Multi|Final|Last|Next|Prep|Mark)?\d*$/;
function stemOf(n) {
  let s = n;
  for (let i = 0; i < 3; ++i) { const t = s.replace(SUFFIX, ''); if (t === s || t.length < 5) break; s = t; }
  return s;
}
function relatedMembers(ns, name) {
  const stem = stemOf(name);
  if (stem.length < 5) return [];
  return (membersByNs.get(ns) || []).filter(m => m.name !== name && m.name.startsWith(stem));
}
const nsOf = src => (src.replace(/^﻿/, '').match(/^namespace ([\w.]+)/m) || [])[1]; // most module files start with a BOM
const CLASS_RE = /(?:^|\n)[ \t]*(?:public |internal |private )?(?:sealed |abstract |static |partial )*class (\w+)(?:<[^>{(]*>)?(\((?:[^()]|\((?:[^()]|\([^()]*\))*\))*\))?\s*(?::\s*([\w.]+)(?:<[^>{(]*>)?(\((?:[^()]|\((?:[^()]|\([^()]*\))*\))*\))?)?/g;
function parseClasses(src) {
  const out = [];
  for (const m of src.matchAll(CLASS_RE)) out.push({ name: m[1], base: m[3] || null, ctor: m[2] || '', baseArgs: m[4] || '', start: m.index + m[0].length - m[0].trimStart().length });
  // body = text up to the next top-level class
  for (let i = 0; i < out.length; ++i) out[i].body = src.slice(out[i].start, i + 1 < out.length ? out[i + 1].start : src.length);
  return out;
}
for (const f of walk(path.join(bmRoot, 'Components'), '.cs')) {
  const src = fs.readFileSync(f, 'utf8');
  for (const c of parseClasses(src)) compClasses.set(c.name, { ...c, file: rel(bmRoot, f) });
}
for (const f of walk(path.join(bmRoot, 'Modules'), '.cs')) {
  const src = fs.readFileSync(f, 'utf8');
  const ns = nsOf(src);
  if (!ns) continue;
  (filesByNs.get(ns) || filesByNs.set(ns, []).get(ns)).push({ f: rel(bmRoot, f), src });
  for (const m of src.matchAll(/enum (AID|IconID|SID|TetherID)\s*:\s*\w+\s*\{([\s\S]*?)\n\}/g)) {
    for (const kv of m[2].matchAll(/^\s*(\w+)\s*=\s*(0x[0-9A-Fa-f]+|\d+)/gm)) {
      const v = Number(kv[2]);
      const list = enumsByValue[m[1]].get(v) || enumsByValue[m[1]].set(v, []).get(v);
      list.push({ ns, enumName: m[1], name: kv[1] });
      (membersByNs.get(ns) || membersByNs.set(ns, []).get(ns)).push({ enumName: m[1], name: kv[1] });
    }
  }
  for (const c of parseClasses(src)) classes.set(ns + '|' + c.name, { ...c, ns, file: rel(bmRoot, f) });
}

// what the overlay can call for a class: typed handling of a component family, AI hints it adds, and its hint text
const TYPED = { // overlay reads these as typed data (CalloutOverlay.Gather); text hints of these are skipped
  GenericStackSpread: ['STACK', 'SPREAD'], GenericGaze: ['GAZE'], GenericKnockback: ['KB'], GenericTowers: ['TOWER'],
  GenericBaitStack: ['STACK'], GenericBaitAway: ['BAIT', 'SPREAD', 'TB'], StayMove: ['STOP'],
};
const TEXT_SKIPPED = new Set(['GenericStackSpread', 'GenericGaze', 'GenericKnockback', 'GenericTowers', 'StayMove']);
function bodyCaps(body, caps, readText) {
  if (/AddForbiddenZone|ForbiddenZones\.Add|AddForbiddenZones|GoalZones\.Add/.test(body)) caps.add('DODGE');
  for (const m of body.matchAll(/AddPredictedDamage\(([^;]*)\);/g)) caps.add(/Tankbuster|damageType|DamageType/.test(m[1]) && !/Raidwide/.test(m[1]) ? 'TB' : 'RW');
  if (/ShouldBeInterrupted\s*=\s*true|CanBeInterrupted/.test(body)) caps.add('INTERRUPT');
  if (/PrioritizeTargetsByOID|SetPriority|\.Priority\s*=\s*[1-9]|PrioritizeAll/.test(body)) caps.add('ADDS');
  if (readText) for (const m of body.matchAll(/hints\.Add\(\s*\$?"((?:[^"\\]|\\.)*)"\s*(,\s*([^)]*))?\)/g)) {
    if (m[3] && m[3].trim() === 'false') continue;
    const c = textCat(m[1]); if (c) caps.add(c);
  }
}
const capsCache = new Map();
function compCaps(name, seen = new Set()) {
  if (capsCache.has('C|' + name)) return capsCache.get('C|' + name);
  const caps = new Set(), roots = new Set();
  const c = compClasses.get(name);
  if (TYPED[name]) TYPED[name].forEach(x => caps.add(x));
  if (c) roots.add(name);
  if (c && !seen.has(name)) {
    seen.add(name);
    let readText = true;
    if (c.base) {
      const b = c.base.replace(/^Components\./, '');
      const bc = compCaps(b, seen);
      bc.caps.forEach(x => caps.add(x)); bc.roots.forEach(x => roots.add(x));
      if ([...bc.roots].some(r => TEXT_SKIPPED.has(r))) readText = false;
    }
    if (TEXT_SKIPPED.has(name)) readText = false;
    bodyCaps(c.body + c.ctor, caps, readText);
    // CastHint-derived text goes to global hints (top of the window), which the overlay doesn't read
    // CastHint text (shown while the cast runs) is read by the overlay through the same word rules
    if (name === 'CastHint') { const t = c.ctor.match(/"([^"]*)"/); if (t && textCat(t[1])) caps.add(textCat(t[1])); }
  }
  const r = { caps, roots };
  capsCache.set('C|' + name, r);
  return r;
}
function classCaps(ns, name, seen = new Set()) {
  const key = ns + '|' + name;
  if (capsCache.has(key)) return capsCache.get(key);
  const c = classes.get(key);
  const caps = new Set(), roots = new Set();
  if (!c || seen.has(key)) { const r = compCaps(name); return r; }
  seen.add(key);
  let readText = true;
  if (c.base) {
    let bc;
    if (/^Components\./.test(c.base)) bc = compCaps(c.base.slice(11));
    else if (classes.has(ns + '|' + c.base)) bc = classCaps(ns, c.base, seen);
    else if (compClasses.has(c.base)) bc = compCaps(c.base);
    else bc = { caps: new Set(), roots: new Set(c.base === 'BossComponent' ? [] : [c.base]) };
    bc.caps.forEach(x => caps.add(x)); bc.roots.forEach(x => roots.add(x));
    if ([...bc.roots].some(r => TEXT_SKIPPED.has(r))) readText = false;
  }
  bodyCaps(c.body, caps, readText);
  if (roots.has('CastHint')) for (const t of c.baseArgs.matchAll(/"((?:[^"\\]|\\.)*)"/g)) { const k = textCat(t[1]); if (k) caps.add(k); }
  // a CastHint subclass whose text is passed to the base constructor: the text only shows in global hints
  const r = { caps, roots, base: c.base };
  capsCache.set(key, r);
  return r;
}
// which class (or states builder) contains a usage of Enum.Member in this namespace; returns handlers
function handlersFor(ns, enumName, member) {
  const out = [];
  const re = new RegExp('\\b' + enumName + '\\.' + member + '\\b', 'g');
  for (const { f, src } of filesByNs.get(ns) || []) {
    const cls = parseClasses(src);
    for (const m of src.matchAll(re)) {
      const c = [...cls].reverse().find(k => k.start <= m.index);
      if (!c) continue;
      const stmtStart = src.lastIndexOf(';', m.index) + 1, stmtEnd = src.indexOf(';', m.index);
      const stmt = src.slice(stmtStart, stmtEnd < 0 ? undefined : stmtEnd);
      if (/StateMachineBuilder/.test(c.base || '') || /States$/.test(c.name)) {
        const caps = new Set();
        if (/StateHint\.Raidwide/.test(stmt)) caps.add('RW');
        if (/StateHint\.Tankbuster/.test(stmt)) caps.add('TB');
        out.push({ cls: c.name + ' (timeline)', caps, roots: new Set(['States']) });
      } else if (/: BossModule\b/.test(src.slice(c.start - 400, c.start + 400)) && c.base === 'BossModule') {
        out.push({ cls: c.name + ' (module)', caps: new Set(), roots: new Set(['Module']) });
      } else {
        const cc = classCaps(ns, c.name);
        const caps = new Set([...cc.caps, ...(stateCaps(ns).get(c.name) || [])]);
        out.push({ cls: c.name, caps, roots: cc.roots, base: c.base });
      }
    }
  }
  return out;
}

// timeline steps that wait on a component and carry a raidwide/tankbuster flag:
// ComponentCondition<Soulshock>(id, 5, comp => comp.NumCasts > 0, "Raidwide").SetHint(StateMachine.StateHint.Raidwide)
const stateCapsCache = new Map();
function stateCaps(ns) {
  if (stateCapsCache.has(ns)) return stateCapsCache.get(ns);
  const map = new Map();
  for (const { src } of filesByNs.get(ns) || []) {
    for (const stmt of src.split(';')) {
      if (!/StateHint\.(Raidwide|Tankbuster)/.test(stmt)) continue;
      for (const m of stmt.matchAll(/<(\w+)>/g)) {
        const set = map.get(m[1]) || map.set(m[1], new Set()).get(m[1]);
        if (/StateHint\.Raidwide/.test(stmt)) set.add('RW');
        if (/StateHint\.Tankbuster/.test(stmt)) set.add('TB');
      }
    }
  }
  stateCapsCache.set(ns, map);
  return map;
}

// ---------------------------------------------------------------- Cactbot triggers
const zoneSrc = fs.readFileSync(path.join(cbRoot, 'resources/zone_id.ts'), 'utf8');
const zones = Object.fromEntries([...zoneSrc.matchAll(/'(\w+)': (\d+),/g)].map(m => [m[1], +m[2]]));
function cactbotCats(body) {
  const cats = new Set();
  for (const m of body.matchAll(/Responses\.(\w+)\(/g)) {
    if (RESP[m[1]]) cats.add(RESP[m[1]]); else if (DODGE_RESP.test(m[1])) cats.add('DODGE'); else cats.add('INFO');
  }
  for (const m of body.matchAll(/Outputs\.(\w+)/g)) {
    if (OUT[m[1]]) cats.add(OUT[m[1]]); else if (DODGE_OUT.test(m[1])) cats.add('DODGE'); else cats.add('INFO');
  }
  for (const m of body.matchAll(/en: ['`]([^'`]*)['`]/g)) { const c = textCat(m[1].replace(/\$\{[^}]*\}/g, '')); cats.add(c || 'INFO'); }
  if (/Conditions\.targetIsYou\(\)/.test(body) && cats.size === 0) cats.add('INFO');
  return cats;
}
const fallbackSrc = fs.readFileSync(path.join(bmRoot, 'Fork/Callouts/FallbackCalloutTable.g.cs'), 'utf8');
// entry: new(zone, 0xID, FallbackTrigger.Kind, CalloutId.X, onlyMe[, fillsGap[, delay]])
const KIND = { Cast: 0, HeadMarker: 1, Ability: 2 };
const fallbackEntries = [...fallbackSrc.matchAll(/new\((\d+), 0x([0-9A-F]+), FallbackTrigger\.(\w+), CalloutId\.(\w+), (?:true|false)(, true)?/g)]
  .map(m => ({ key: `${m[1]}:${KIND[m[3]]}:${parseInt(m[2], 16)}`, callout: m[4], gap: !!m[5] }));
const fallback = new Set(fallbackEntries.map(e => e.key));
const gapFill = new Map(fallbackEntries.filter(e => e.gap).map(e => [e.key, e.callout]));
const kindOf = type => type === 'HeadMarker' ? 1 : type === 'Ability' ? 2 : 0;

const results = [];
for (const f of walk(path.join(cbRoot, 'ui/raidboss/data'), '.ts')) {
  const fight = rel(path.join(cbRoot, 'ui/raidboss/data'), f).replace(/\.ts$/, '');
  if (/^(00-misc|99-custom)\//.test(fight)) continue;
  const src = fs.readFileSync(f, 'utf8');
  const zm = src.match(/zoneId: (ZoneId\.\w+|\[[^\]]*\])/);
  const zids = zm ? [...zm[1].matchAll(/ZoneId\.(\w+)/g)].map(m => zones[m[1]]).filter(x => x) : [];
  const relativeHM = /getHeadmarkerId|headmarkerOffset|decOffset/.test(src);
  const consts = {};
  for (const m of src.matchAll(/const (\w+) = \{([\s\S]*?)\n\}/g)) for (const kv of m[2].matchAll(/'?(\w+)'?: '([0-9A-Fa-f]{2,5})'/g)) consts[m[1] + '.' + kv[1]] = kv[2];

  const trigs = [];
  // timeline name -> ids
  const tlm = src.match(/timelineFile: '([^']+)'/);
  const tlPath = tlm && path.join(path.dirname(f), tlm[1]);
  const byName = [];
  if (tlPath && fs.existsSync(tlPath)) for (const m of fs.readFileSync(tlPath, 'utf8').matchAll(/^\s*[\d.]+ "([^"]+)"[^\n]*?Ability \{ id: (\[[^\]]*\]|"[0-9A-Fa-f]+")/gm))
    byName.push([m[1], [...m[2].matchAll(/"([0-9A-Fa-f]+)"/g)].map(x => x[1])]);
  for (const t of src.matchAll(/\{\r?\n( *)  id: '((?:[^'\\]|\\.)+)',\r?\n\1  regex: \/((?:[^/\\\n]|\\.)+)\/,([\s\S]*?)\r?\n\1\},/g)) {
    let re; try { re = new RegExp(t[3]); } catch { continue; }
    const ids = [...new Set(byName.filter(([n]) => re.test(n)).flatMap(([, ids]) => ids))];
    trigs.push({ name: t[2].replace(/\\'/g, "'"), type: 'Timeline', ids, body: t[4] });
  }
  for (const t of src.matchAll(/\{\r?\n( *)  id: '((?:[^'\\]|\\.)+)',\r?\n\1  type: '(\w+)',([\s\S]*?)\r?\n\1\},/g)) {
    const type = t[3], body = t[4];
    const nr = body.match(/netRegex: \{([^}]*)\}/);
    let ids = [];
    if (nr) {
      const key = type === 'GainsEffect' || type === 'LosesEffect' ? 'effectId' : 'id';
      const lit = nr[1].match(new RegExp('\\b' + key + ': (\\[[^\\]]*\\]|\'[^\']*\')'));
      if (lit) ids = [...lit[1].matchAll(/'([0-9A-Fa-f]{2,5})'/g)].map(x => x[1]);
      else {
        const ref = nr[1].match(new RegExp('\\b' + key + ': (\\w+)\\[?\'?\\.?(\\w+)\'?\\]?'));
        if (ref && consts[ref[1] + '.' + ref[2]]) ids = [consts[ref[1] + '.' + ref[2]]];
      }
    }
    trigs.push({ name: t[2].replace(/\\'/g, "'"), type, ids, body });
  }
  if (!trigs.length) continue;

  // which BossMod namespaces are this fight: count ability-id hits
  const nsHits = new Map();
  for (const t of trigs) if (t.type === 'StartsUsing' || t.type === 'Ability' || t.type === 'Timeline')
    for (const id of t.ids) for (const e of enumsByValue.AID.get(parseInt(id, 16)) || []) nsHits.set(e.ns, (nsHits.get(e.ns) || 0) + 1);
  const best = Math.max(0, ...nsHits.values());
  const fightNs = new Set([...nsHits].filter(([, n]) => n >= 2 || n === best && n > 0).map(([ns]) => ns));
  const hasModule = fightNs.size > 0;

  for (const t of trigs) {
    const cats = cactbotCats(t.body);
    const need = primary(cats);
    const enumName = { StartsUsing: 'AID', Ability: 'AID', Timeline: 'AID', StartsUsingExtra: 'AID', HeadMarker: 'IconID', GainsEffect: 'SID', LosesEffect: 'SID', Tether: 'TetherID' }[t.type];
    const r = { fight, zones: zids, trigger: t.name, type: t.type, ids: t.ids, cats: [...cats], need, matches: [], caps: [], handlers: [], related: [], byName: [], status: '' };
    const ok = {
      DODGE: ['DODGE', 'KB', 'GAZE', 'TOWER', 'STACK', 'SPREAD', 'BAIT'], SPREAD: ['SPREAD', 'BAIT'], BAIT: ['BAIT', 'SPREAD', 'TB', 'DODGE'],
      STACK: ['STACK', 'TOWER'], TB: ['TB', 'BAIT'], RW: ['RW'], TOWER: ['TOWER'], GAZE: ['GAZE'], KB: ['KB'], STOP: ['STOP'],
      TETHER: ['TETHER', 'BAIT'], SWAP: ['SWAP', 'TB'], INTERRUPT: ['INTERRUPT'], ADDS: ['ADDS'], CLEANSE: ['CLEANSE'], HIDE: ['HIDE', 'DODGE'], INFO: [],
    }[need];

    // same mechanic keyed on something else (Cactbot: head marker; BossMod: the cast): match by the ability name in the trigger name
    const nameCaps = new Set();
    const GENERIC = /^(spread|stack|stacks|buster|tankbuster|aoe|aoes|move|initial|call|collect|collector|cast|safe|east|west|north|south|left|right|early|followup|tether|tethers|marker|headmarker|you|not|me|others|on|in|out|first|second|third|later|cleanup|warning|reminder|bait|baits|knockback|tower|towers|target|targets|hit|hits|damage|start|end|tracker|store|resolve|gain|lose|effect|debuff|player|players|mechanic|sequence)$/i;
    const words = t.name.replace(/[^A-Za-z0-9' ]/g, ' ').split(/\s+/).filter(w => w && !/^\d+$/.test(w)).map(w => w.replace(/'/g, ''));
    for (const ns of fightNs) for (let len = 3; len >= 1; --len) for (let i = 0; i + len <= words.length; ++i) {
      const part = words.slice(i, i + len);
      if (GENERIC.test(part[0]) || part.every(w => GENERIC.test(w))) continue;
      const pascal = part.map(w => w[0].toUpperCase() + w.slice(1).toLowerCase()).join('');
      if (pascal.length < 6) continue;
      for (const m of (membersByNs.get(ns) || []).filter(m => m.name.toLowerCase().startsWith(pascal.toLowerCase())))
        for (const h of handlersFor(ns, m.enumName, m.name)) { r.byName.push(m.name + '>' + h.cls + ':' + [...h.caps].join('+')); h.caps.forEach(x => nameCaps.add(x)); }
    }
    r.nameCaps = [...nameCaps];

    const caps = new Set(), relCaps = new Set();
    let early = null;
    if (!enumName) early = 'OTHER-TYPE';
    else if (t.type === 'HeadMarker' && relativeHM && !t.ids.length) early = 'RELATIVE-HEADMARKER';
    else if (!t.ids.length) early = 'NO-ID';
    else for (const id of t.ids) {
      const v = parseInt(id, 16);
      let es = (enumsByValue[enumName].get(v) || []).filter(e => fightNs.has(e.ns));
      if (!es.length && enumName === 'AID') es = (enumsByValue.AID.get(v) || []).filter(e => [...fightNs].some(ns => ns.split('.').slice(0, -1).join('.') === e.ns.split('.').slice(0, -1).join('.')));
      for (const e of es) {
        r.matches.push(e.ns.split('.').slice(-1)[0] + '.' + e.enumName + '.' + e.name);
        for (const h of handlersFor(e.ns, e.enumName, e.name)) { r.handlers.push(h.cls + ':' + [...h.caps].join('+')); h.caps.forEach(x => caps.add(x)); }
        for (const m of relatedMembers(e.ns, e.name))
          for (const h of handlersFor(e.ns, m.enumName, m.name)) { r.related.push(m.name + '>' + h.cls + ':' + [...h.caps].join('+')); h.caps.forEach(x => relCaps.add(x)); }
      }
    }
    r.caps = [...caps];
    r.relCaps = [...relCaps];
    r.fallback = zids.some(z => t.ids.some(id => fallback.has(z + ':' + kindOf(t.type) + ':' + parseInt(id, 16))));
    // status stays BossMod's own verdict (gen-fallback-callouts.js reads it); filled = our gap-fill table covers it
    r.filled = zids.flatMap(z => t.ids.map(id => gapFill.get(z + ':' + kindOf(t.type) + ':' + parseInt(id, 16)))).find(x => x) || null;
    if (need === 'INFO') r.status = 'INFO';
    else if (!hasModule) r.status = r.fallback ? 'FALLBACK' : 'NO-MODULE';
    else if (ok.some(c => caps.has(c))) r.status = 'OK';
    else if (ok.some(c => relCaps.has(c))) r.status = 'OK-RELATED';
    else if (ok.some(c => nameCaps.has(c))) r.status = 'OK-BYNAME';
    else if (early) r.status = early;
    else if (!r.matches.length) r.status = 'NO-MATCH';
    else if (need === 'CLEANSE') r.status = 'ESUNA-GENERIC';
    else r.status = caps.size || relCaps.size || nameCaps.size ? 'DIFFERENT' : 'UNHANDLED';
    results.push(r);
  }
}
fs.writeFileSync(path.join(outDir, 'audit.json'), JSON.stringify(results, null, 1));
const bad = results.filter(r => !['OK', 'OK-RELATED', 'OK-BYNAME', 'INFO', 'FALLBACK'].includes(r.status));
fs.writeFileSync(path.join(outDir, 'gaps.tsv'), ['fight\ttrigger\ttype\tids\tneed\tstatus\tfilled by\tbossmod\thandlers\trelated\tbyname', ...bad.map(r => [r.fight, r.trigger, r.type, r.ids.join('/'), r.need, r.status, r.filled || '', r.matches.join('; '), r.handlers.join('; '), (r.related || []).join('; '), (r.byName || []).join('; ')].join('\t'))].join('\n'));
const by = {}; for (const r of results) by[r.status] = (by[r.status] || 0) + 1;
console.log('triggers', results.length, JSON.stringify(by));
const MAJOR = new Set(['RW', 'TB', 'STACK', 'SPREAD', 'KB', 'GAZE', 'TOWER']);
const majorGaps = bad.filter(r => MAJOR.has(r.need) && ['UNHANDLED', 'NO-MATCH', 'DIFFERENT'].includes(r.status));
console.log(`major gaps in fights with a module: ${majorGaps.length}, filled by gap-fill table: ${majorGaps.filter(r => r.filled).length}`);
const needBy = {}; for (const r of bad) needBy[r.status + ' ' + r.need] = (needBy[r.status + ' ' + r.need] || 0) + 1;
console.log(Object.entries(needBy).sort((a, b) => b[1] - a[1]).map(([k, v]) => `${v}\t${k}`).join('\n'));
