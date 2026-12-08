// FORK: writes research/RAIDWIDES-DAWNTRAIL.md from research/audit/raidwides-by-id.tsv (made by gen-raidwide-profiles.js):
// every Dawntrail dungeon and trial, every raidwide, what kind it is and which White Mage skill the suggestion picks at level 100.
// usage: node tools/report-raidwides-dawntrail.js research/audit/raidwides-by-id.tsv research/RAIDWIDES-DAWNTRAIL.md
const fs = require('fs');
const [inFile, outFile] = process.argv.slice(2);

const FIGHTS = [
  ['D01Ihuykatumu', 'Ihuykatumu', 'dungeon/ihuykatumu'], ['D02WorqorZormor', 'Worqor Zormor', 'dungeon/worqor-zormor'],
  ['D03SkydeepCenote', 'The Skydeep Cenote', 'dungeon/skydeep-cenote'], ['D04Vanguard', 'Vanguard', 'dungeon/vanguard'],
  ['D05Origenics', 'Origenics', 'dungeon/origenics'], ['D06Alexandria', 'Alexandria', 'dungeon/alexandria'],
  ['D07TenderValley', 'Tender Valley', null], ['D08StrayboroughDeadwalk', 'The Strayborough Deadwalk', 'dungeon/strayborough-deadwalk'],
  ['D09YuweyawataFieldStation', 'Yuweyawata Field Station', 'dungeon/yuweyawata'], ['D10Underkeep', 'The Underkeep', 'dungeon/the_underkeep'],
  ['D11MesoTerminal', 'The Meso Terminal', 'dungeon/meso-terminal'], ['D12Mistwake', 'Mistwake', 'dungeon/mistwake'],
  ['D13TheClyteum', 'The Clyteum', null],
  ['T01Valigarmanda', 'Worqor Lar Dor (Valigarmanda)', 'trial/valigarmanda'], ['T02ZoraalJa', 'Everkeep (Zoraal Ja)', 'trial/zoraal-ja'],
  ['T03QueenEternal', 'The Interphos (Queen Eternal)', 'trial/queen-eternal'], ['T04Zelenia', 'Recollection (Zelenia)', 'trial/zelenia'],
  ['T05Necron', 'The Ageless Necropolis (Necron)', null], ['T06Arkveld', 'The Windward Wilds (Guardian Arkveld)', 'trial/arkveld'],
  ['T07Doomtrain', 'Hell on Rails (Doomtrain)', 'trial/doomtrain'], ['T08Enuo', 'The Unmaking (Enuo)', 'trial/enuo'],
  ['Ex1Valigarmanda', 'Worqor Lar Dor (Extreme)', 'trial/valigarmanda-ex'], ['Ex2ZoraalJa', 'Everkeep (Extreme)', 'trial/zoraal-ja-ex'],
  ['Ex3QueenEternal', "The Minstrel's Ballad: Sphene's Burden", 'trial/queen-eternal-ex'], ['Ex4Zelenia', 'Recollection (Extreme)', 'trial/zelenia-ex'],
  ['Ex5Necron', "The Minstrel's Ballad: Necron's Embrace", 'trial/necron-ex'], ['Ex6GuardianArkveld', 'The Windward Wilds (Extreme)', 'trial/arkveld-ex'],
  ['Ex7Doomtrain', 'Hell on Rails (Extreme)', 'trial/doomtrain-ex'], ['Ex8Enuo', 'The Unmaking (Extreme)', 'trial/enuo-ex'],
];

const rows = fs.readFileSync(inFile, 'utf8').trim().split('\n').slice(1).map(l => {
  const [fight, id, name, big, bleed, hits, next, source, checked] = l.split('\t');
  return { fight, id, name, big: !!big, bleed: !!bleed, hits: +hits, next: next ? +next : 0, source, checked };
});

const fightOf = r => FIGHTS.find(([bm, , cb]) => r.fight.includes(`Dawntrail/${bm.startsWith('Ex') ? 'Extreme' : bm.startsWith('T') ? 'Trial' : 'Dungeon'}/${bm}/`) || cb && r.fight === `07-dt/${cb}` || r.fight.startsWith(bm.match(/^[A-Z][a-z]?[0-9]+/)[0] + ' '));

// one line per attack: IDs that are casts and hits of the same attack share a cleaned-up name
const clean = (n, fightName) => {
  let x = n.replace(/AoE/g, ' ').replace(/[0-9]+/g, ' ').replace(/\(.*?\)/g, ' ').replace(/([a-z])([A-Z])/g, '$1 $2');
  for (const w of ['Valigarmanda Ex', 'Enuo Ex'].concat(fightName.split(/[^A-Za-z]+/).concat(['Ex', 'Un', 'Amalgam', 'Eliminator', 'Antivirus', 'Maulskull', 'Doomtrain', 'Valigarmanda', 'Enuo', 'Enuo Ex'])))
    if (w.length > 1) for (let k = 0; k < 2; ++k) x = x.replace(new RegExp(`^\\s*${w}\\b`, 'i'), '');
  x = x.replace(/\b(visual|aoe|raidwide|castbar|cast|hit|first|repeat|kb|proximity|damage)\b/gi, ' ').replace(/\d+/g, ' ').replace(/\s+/g, ' ').trim();
  return x.replace(/(^|\s)\w/g, c => c.toUpperCase()).replace(/\bOf\b/g, 'of').replace(/\bOn\b/g, 'on').replace(/\bAn\b/g, 'an');
};

// the White Mage pick at level 100 with everything ready, as SkillAdvice.Whm.Advise does it
const pick = a => {
  if (a.hits > 1) return 'Liturgy of the Bell';
  if (a.big) return a.bleed ? 'Temperance (then Asylum for the DoT)' : 'Temperance';
  if (a.bleed) return 'Asylum';
  if (a.next > 0 && a.next < 120) return `Plenary Indulgence (big raidwide ${a.next.toFixed(0)} s later: Temperance saved)`;
  return 'Temperance';
};

let md = `# Dawntrail raidwides and White Mage cooldowns

Made by \`tools/report-raidwides-dawntrail.js\` from the fight data the plugin uses (\`BossMod/Fork/Logic/RaidwideProfileTable.g.cs\`).
Sources: Cactbot timelines and triggers, BossMod's own raidwide components, and hand checks against the Console Games Wiki
(\`tools/raidwide-overrides.json\`, built by \`tools/make-raidwide-overrides.js\`).

"Skill" is what the suggestion line shows at level 100 with every cooldown ready. When the first choice is on cooldown it falls back:
multi-hit Liturgy, Temperance, Asylum, Plenary; bleed Asylum, Temperance, Plenary (big with a bleed: Temperance, Asylum, Plenary); single hit Temperance, Plenary, Liturgy.
"Next big" is the seconds until the next big or multi-hit raidwide in that fight, when a timeline gives it (shortest seen).

`;
const totals = { fights: 0, attacks: 0, checked: 0, big: 0, multi: 0, bleed: 0 };
for (const [bm, title] of FIGHTS) {
  const mine = rows.filter(r => fightOf(r)?.[0] === bm);
  const attacks = new Map();
  for (const r of mine) {
    const key = clean(r.name, title) || r.name;
    const a = attacks.get(key) ?? { name: key, ids: [], big: false, bleed: false, hits: 1, next: 0, checked: '', sources: new Set() };
    a.ids.push(r.id); a.big ||= r.big; a.bleed ||= r.bleed;
    a.hits = Math.max(a.hits, r.hits); // a multi-hit cast ID wins over its single hit IDs
    if (r.next > 0 && (a.next === 0 || r.next < a.next)) a.next = r.next;
    if (r.checked) a.checked = r.checked;
    a.sources.add(r.source);
    attacks.set(key, a);
  }
  totals.fights++;
  md += `## ${title}\n\n`;
  if (!attacks.size) { md += 'No raidwides known.\n\n'; continue; }
  md += '| Attack | Kind | Next big | Skill | Source | IDs |\n|---|---|---|---|---|---|\n';
  for (const a of attacks.values()) {
    const kind = [a.big ? 'big' : '', a.hits > 1 ? `${a.hits} hits` : '', a.bleed ? 'bleed/DoT' : ''].filter(Boolean).join(', ') || 'plain';
    const src = [...a.sources].join('+') + (a.checked ? '; wiki: ' + a.checked.replace(/\|/g, '/') : '');
    md += `| ${a.name} | ${kind} | ${a.next ? a.next.toFixed(0) + ' s' : ''} | ${pick(a)} | ${src} | ${a.ids.map(x => '0x' + x).join(' ')} |\n`;
    totals.attacks++; if (a.checked) totals.checked++; if (a.big) totals.big++; if (a.hits > 1) totals.multi++; if (a.bleed) totals.bleed++;
  }
  md += '\n';
}
md = md.replace('\n\n## ', `\nTotals: ${totals.fights} fights, ${totals.attacks} raidwide attacks (${totals.big} big, ${totals.multi} multi-hit, ${totals.bleed} with a bleed or DoT), ${totals.checked} corrected by hand from the wiki.\n\n## `);
fs.writeFileSync(outFile, md);
console.log(totals);
