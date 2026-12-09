// FORK: writes research/RAIDWIDES-<EXPANSION>.md from research/audit/raidwides-by-id.tsv (made by gen-raidwide-profiles.js):
// every dungeon and trial of one expansion, every raidwide, what kind it is and which White Mage skill the suggestion picks at the expansion's level cap.
// usage: node tools/report-raidwides.js Dawntrail research/audit/raidwides-by-id.tsv research/RAIDWIDES-DAWNTRAIL.md
const fs = require('fs'), path = require('path');
const [exp, inFile, outFile] = process.argv.slice(2);
const EXP = {
  Dawntrail: { abbr: 'DT', cb: '07-dt', level: 100 },
  Endwalker: { abbr: 'EW', cb: '06-ew', level: 90 },
  Shadowbringers: { abbr: 'ShB', cb: '05-shb', level: 80 },
  Stormblood: { abbr: 'SB', cb: '04-sb', level: 70 },
  Heavensward: { abbr: 'HW', cb: '03-hw', level: 60 },
  RealmReborn: { abbr: 'ARR', cb: '02-arr', level: 50 },
}[exp];
if (!EXP) throw new Error('unknown expansion ' + exp);

// duty names as the wiki writes them; anything missing falls back to the module folder name
const TITLES = {
  D07TenderValley: 'Tender Valley', D08StrayboroughDeadwalk: 'The Strayborough Deadwalk', D09YuweyawataFieldStation: 'Yuweyawata Field Station',
  D10Underkeep: 'The Underkeep', D11MesoTerminal: 'The Meso Terminal', D12Mistwake: 'Mistwake', D13TheClyteum: 'The Clyteum',
  D03SkydeepCenote: 'The Skydeep Cenote', D02WorqorZormor: 'Worqor Zormor',
  T01Valigarmanda: 'Worqor Lar Dor (Valigarmanda)', T02ZoraalJa: 'Everkeep (Zoraal Ja)', T03QueenEternal: 'The Interphos (Queen Eternal)',
  T04Zelenia: 'Recollection (Zelenia)', T05Necron: 'The Ageless Necropolis (Necron)', T06Arkveld: 'The Windward Wilds (Guardian Arkveld)',
  T07Doomtrain: 'Hell on Rails (Doomtrain)', T08Enuo: 'The Unmaking (Enuo)',
  Ex1Valigarmanda: 'Worqor Lar Dor (Extreme)', Ex2ZoraalJa: 'Everkeep (Extreme)', Ex3QueenEternal: "The Minstrel's Ballad: Sphene's Burden",
  Ex4Zelenia: 'Recollection (Extreme)', Ex5Necron: "The Minstrel's Ballad: Necron's Embrace", Ex6GuardianArkveld: 'The Windward Wilds (Extreme)',
  Ex7Doomtrain: 'Hell on Rails (Extreme)', Ex8Enuo: 'The Unmaking (Extreme)',
  // Endwalker
  D01TowerOfZot: 'The Tower of Zot', D02TowerOfBabil: 'The Tower of Babil', D04KtisisHyperboreia: 'Ktisis Hyperboreia', D05Aitiascope: 'The Aitiascope',
  D06DeadEnds: 'The Dead Ends', D08Stigma: 'The Stigma Dreamscape', D09AlzadaalsLegacy: "Alzadaal's Legacy", D10FellCourtOfTroia: 'The Fell Court of Troia',
  D12Aetherfont: 'The Aetherfont', D13LunarSubterrane: 'The Lunar Subterrane',
  T01Zodiark: 'The Dark Inside (Zodiark)', T02Hydaelyn: 'The Mothercrystal (Hydaelyn)', T03Endsinger: 'The Final Day (Endsinger)',
  T04Barbariccia: "Storm's Crown (Barbariccia)", T05Rubicante: 'Mount Ordeals (Rubicante)', T06Golbez: 'The Voidcast Dais (Golbez)',
  T07Zeromus: 'The Abyssal Fracture (Zeromus)', T08Asura: 'The Gilded Araya (Asura)',
  Ex1Zodiark: "The Minstrel's Ballad: Zodiark's Fall", Ex2Hydaelyn: "The Minstrel's Ballad: Hydaelyn's Call", Ex3Endsinger: "The Minstrel's Ballad: Endsinger's Aria",
  Ex4Barbariccia: "Storm's Crown (Extreme)", Ex5Rubicante: 'Mount Ordeals (Extreme)', Ex6Golbez: 'The Voidcast Dais (Extreme)', Ex7Zeromus: 'The Abyssal Fracture (Extreme)',
};

const bmRoot = path.join(__dirname, '../BossMod/Modules', exp);
const fights = [];
for (const kind of ['Dungeon', 'Trial', 'Extreme']) {
  const dir = path.join(bmRoot, kind);
  if (!fs.existsSync(dir)) continue;
  for (const d of fs.readdirSync(dir, { withFileTypes: true }).filter(e => e.isDirectory()).map(e => e.name).sort((a, b) => a.localeCompare(b, undefined, { numeric: true })))
    fights.push({ kind, folder: d, code: d.match(/^[A-Z][a-z]?[0-9]+/)?.[0] ?? d, title: TITLES[d] ?? d.replace(/^[A-Z][a-z]?[0-9]+/, '').replace(/([a-z])([A-Z])/g, '$1 $2') });
}

const rows = fs.readFileSync(inFile, 'utf8').trim().split('\n').slice(1).map(l => {
  const [fight, id, name, bigCol, bleed, hits, next, source, checked, cactbot] = l.split('\t');
  return { fight, id, name, big: bigCol === 'big', hp1: bigCol === 'hp1', bleed: !!bleed, hits: +hits, next: next ? +next : 0, source, checked, cactbot: cactbot || (/^0[0-9]-/.test(fight) ? fight : '') };
});

// Cactbot file -> module folder: learned from IDs both know, else by name
const norm = x => x.toLowerCase().replace(/[^a-z]/g, '').replace(/^the/, '');
const cbToFight = new Map();
for (const r of rows) {
  const f = fights.find(f => r.fight.includes(`${exp}/${f.kind}/${f.folder}/`));
  if (f && r.cactbot && !cbToFight.has(r.cactbot)) cbToFight.set(r.cactbot, f);
}
const byName = cb => {
  const m = cb.match(/^0[0-9]-\w+\/(dungeon|trial)\/(.+)$/);
  if (!m) return null;
  const ex = /-ex$/.test(m[2]), base = norm(m[2].replace(/-ex$/, ''));
  const kinds = m[1] === 'dungeon' ? ['Dungeon'] : ex ? ['Extreme'] : ['Trial'];
  return fights.find(f => kinds.includes(f.kind) && (() => { const n = norm(f.folder.replace(/^[A-Z][a-z]?[0-9]+/, '')); return n.length > 3 && (base.includes(n) || n.includes(base)); })()) ?? null;
};
const fightOf = r => {
  const direct = fights.find(f => r.fight.includes(`${exp}/${f.kind}/${f.folder}/`));
  if (direct) return direct;
  if (r.cactbot && r.cactbot.startsWith(EXP.cb + '/')) return cbToFight.get(r.cactbot) ?? byName(r.cactbot);
  if (r.fight.startsWith(EXP.abbr + ' ')) return fights.find(f => r.fight.startsWith(`${EXP.abbr} ${f.code} `)) ?? null;
  return null;
};

// one line per attack: IDs that are casts and hits of the same attack share a cleaned-up name
const clean = (n, f) => {
  let x = n.replace(/AoE/g, ' ').replace(/[0-9]+/g, ' ').replace(/\(.*?\)/g, ' ').replace(/([a-z])([A-Z])/g, '$1 $2');
  // boss and duty name prefixes Cactbot puts on trigger names ("Valigarmanda Ex Disaster Zone", "Alexandria Amalgam Electrowave")
  const boss = f.folder.replace(/^[A-Z][a-z]?[0-9]+/, '').replace(/([a-z])([A-Z])/g, '$1 $2');
  const words = [boss + ' Ex', boss, 'Ex', 'Un', 'Alexandria', 'Amalgam', 'Eliminator', 'Antivirus', 'Skydeep Cenote', 'Maulskull', 'Lapis Manalis', 'Albus Griffin', 'Hydaelyn Ex', 'Enuo Ex', 'Doomtrain'];
  for (let k = 0; k < 2; ++k) for (const w of words) if (w.length > 1) x = x.replace(new RegExp(`^\\s*${w}\\b`, 'i'), '');
  // BossMod's suffixes for the parts of one attack (never the first word: Big Bang stays Big Bang)
  x = x.replace(/(\S)\s+(visual|aoe|raidwide|castbar|cast|hit|first|repeat|kb|proximity|damage|last|small|big|lethal|normal)\b/gi, '$1 ').replace(/(\S)\s+(visual|aoe|raidwide|castbar|cast|hit|first|repeat|kb|proximity|damage|last|small|big|lethal|normal)\b/gi, '$1 ').replace(/\s+/g, ' ').trim();
  return x.replace(/(^|\s)\w/g, c => c.toUpperCase()).replace(/\b(Of|On|An|The)\b/g, w => w.toLowerCase()).replace(/^\w/, c => c.toUpperCase());
};

// the White Mage pick with everything ready, as SkillAdvice.Whm.Advise does it: the first skill of the
// matching list the level allows (Asylum 52, Plenary Indulgence 70, Temperance 80, Liturgy 90)
const LV = { 'Asylum': 52, 'Plenary Indulgence': 70, 'Temperance': 80, 'Liturgy of the Bell': 90 };
const STRONG = { 'Temperance': 120, 'Liturgy of the Bell': 180 };
const pick = a => {
  const order = a.hp1 ? ['Plenary Indulgence', 'Temperance', 'Asylum']
    : a.hits > 1 ? ['Liturgy of the Bell', 'Temperance', 'Asylum', 'Plenary Indulgence']
    : a.bleed ? (a.big ? ['Temperance', 'Asylum', 'Plenary Indulgence'] : ['Asylum', 'Temperance', 'Plenary Indulgence'])
    : ['Temperance', 'Plenary Indulgence', 'Liturgy of the Bell'];
  const heavy = a.big || a.hits > 1;
  const saved = [];
  for (const s of order) {
    if (EXP.level < LV[s]) continue;
    if (STRONG[s] && !heavy && !a.hp1 && a.next > 0 && a.next < STRONG[s]) { saved.push(s); continue; }
    let why = '';
    if (a.hp1 && s === 'Plenary Indulgence') why = ' (everyone drops to 1 HP: heal after)';
    else if (saved.length) why = ` (big raidwide ${a.next.toFixed(0)} s later: ${saved.join(', ')} saved)`;
    else if (a.big && a.bleed && s === 'Temperance' && EXP.level >= LV['Asylum']) why = ' (then Asylum for the DoT)';
    return s + why;
  }
  return `none (no raid cooldown at level ${EXP.level})`;
};

let md = `# ${exp} raidwides and White Mage cooldowns

Made by \`tools/report-raidwides.js ${exp}\` from the fight data the plugin uses (\`BossMod/Fork/Logic/RaidwideProfileTable.g.cs\`).
Sources: Cactbot timelines and triggers, BossMod's own raidwide components, and hand checks against the Console Games Wiki
(\`tools/raidwide-overrides.json\`, built by \`tools/make-raidwide-overrides.js\`).

"Skill" is what the suggestion line shows at level ${EXP.level} with every cooldown ready. When the first choice is on cooldown it falls back:
multi-hit Liturgy, Temperance, Asylum, Plenary; bleed Asylum, Temperance, Plenary (big with a bleed: Temperance, Asylum, Plenary);
single hit Temperance, Plenary, Liturgy; everyone to 1 HP: Plenary, Temperance, Asylum.
"Next big" is the seconds until the next big or multi-hit raidwide in that fight, when a timeline gives it (shortest seen).

`;
const totals = { fights: 0, attacks: 0, checked: 0, big: 0, multi: 0, bleed: 0, hp1: 0 };
const unplaced = new Set();
for (const r of rows) if ((r.cactbot.startsWith(EXP.cb + '/') && /\/(dungeon|trial)\//.test(r.cactbot) && !/-un$|another_|aloalo|rokkon|sildihn/.test(r.cactbot) || r.fight.startsWith(`${exp}/`) && /\/(Dungeon|Trial|Extreme)\//.test(r.fight)) && !fightOf(r)) unplaced.add(r.cactbot || r.fight);
for (const f of fights) {
  const mine = rows.filter(r => fightOf(r) === f);
  const attacks = new Map();
  for (const r of mine) {
    const key = clean(r.name, f) || r.name;
    const a = attacks.get(key) ?? { name: key, ids: [], big: false, bleed: false, hp1: false, hits: 1, next: 0, checked: '', sources: new Set() };
    a.ids.push(r.id); a.big ||= r.big; a.bleed ||= r.bleed; a.hp1 ||= r.hp1;
    a.hits = Math.max(a.hits, r.hits); // a multi-hit cast ID wins over its single hit IDs
    if (r.next > 0 && (a.next === 0 || r.next < a.next)) a.next = r.next;
    if (r.checked) a.checked = r.checked;
    a.sources.add(r.source);
    attacks.set(key, a);
  }
  totals.fights++;
  md += `## ${f.title}\n\n`;
  if (!attacks.size) { md += 'No raidwides known.\n\n'; continue; }
  md += '| Attack | Kind | Next big | Skill | Source | IDs |\n|---|---|---|---|---|---|\n';
  for (const a of attacks.values()) {
    const kind = [a.hp1 ? 'HP to 1' : '', a.big ? 'big' : '', a.hits > 1 ? `${a.hits} hits` : '', a.bleed ? 'bleed/DoT' : ''].filter(Boolean).join(', ') || 'plain';
    const src = [...a.sources].join('+') + (a.checked ? '; checked: ' + a.checked.replace(/\|/g, '/') : '');
    md += `| ${a.name} | ${kind} | ${a.next ? a.next.toFixed(0) + ' s' : ''} | ${pick(a)} | ${src} | ${a.ids.map(x => '0x' + x).join(' ')} |\n`;
    totals.attacks++; if (a.checked) totals.checked++; if (a.big) totals.big++; if (a.hits > 1) totals.multi++; if (a.bleed) totals.bleed++; if (a.hp1) totals.hp1++;
  }
  md += '\n';
}
md = md.replace('\n\n## ', `\nTotals: ${totals.fights} fights, ${totals.attacks} raidwide attacks (${totals.big} big, ${totals.multi} multi-hit, ${totals.bleed} with a bleed or DoT, ${totals.hp1} that drop everyone to 1 HP), ${totals.checked} checked by hand.\n\n## `);
fs.writeFileSync(outFile, md);
console.log(exp, totals, unplaced.size ? 'NOT PLACED: ' + [...unplaced].join(', ') : '');
