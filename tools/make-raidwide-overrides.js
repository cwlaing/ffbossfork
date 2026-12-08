// builds tools/raidwide-overrides.json from decimal action IDs (as BossMod's enums list them)
const fs = require('fs');
const W = 'Console Games Wiki';
const rows = [
  // fight, name, ids (decimal), props, source note
  ['D06 Alexandria, Eliminator', 'Holo Ark', [36789, 36790], { big: true }, `${W}: "high party-wide magical damage"`],
  ['D06 Alexandria, Eliminator', 'Elimination', [36795, 36796], {}, `${W}: party-wide magical damage`],
  ['D09 Yuweyawata, Lindblum Zaghnal', 'Sparking Fissure', [40632, 41258], { big: true }, `${W}: long cast, several hits of party-wide damage; Cactbot: big`],
  ['D11 Meso Terminal, Chirurgeon General', 'Sensory Deprivation', [43797], {}, `${W}: party-wide magical damage`],
  ['T01 Valigarmanda', 'Skyruin', [36161, 38338, 36162, 36163], { bleed: true }, `${W}: party-wide damage plus a 12 s element DoT`],
  ['T01 Valigarmanda', 'Hail of Feathers', [36170, 36361], { hits: 4 }, `${W}: 4 hits (4 feathers)`],
  ['T01 Valigarmanda', 'Tulidisaster', [36197, 36199, 36200, 36198], { big: true, bleed: true, hits: 3 }, `${W}: 3 hits, leaves a DoT; BossMod: 3x raidwide`],
  ['T03 Queen Eternal', 'Aethertithe', [36604, 36605], { hits: 3 }, `${W}: continuous damage; BossMod: many repeated raidwides`],
  ['T03 Queen Eternal', 'Absolute Authority', [39531], { hits: 5 }, `${W}: boss continually pulses damage; BossMod: 5 raidwide IDs`],
  ['T04 Zelenia', 'Valorous Ascension', [43070, 43071], { hits: 3 }, `${W}: raid-wide, 3 hits`],
  ['T04 Zelenia', 'Perfumed Quietus', [43094, 43095], { big: true }, `BossMod: phase transition raidwide (25 s cast); Extreme version is big in Cactbot`],
  ['T06 Guardian Arkveld', 'Forged Fury', [43869, 43870], { hits: 3, bleed: true }, `${W}: raid-wide, 3 hits, Guardian Will damage over time`],
  ['T07 Doomtrain', 'Lightning Express', [45618], {}, `${W}: party-wide physical damage with knockback`],
  ['T07 Doomtrain', 'Runaway Train', [45638, 45645], { big: true }, `${W}: "High party-wide physical damage" at the end of the phase`],
  ['T08 Enuo', 'Lightless World', [49959, 49960, 49961], { big: true, hits: 6 }, `${W}: "six-hit raid-wide AoE dealing massive damage"`],
  ['Ex1 Valigarmanda', 'Skyruin', [38340, 36817, 38339, 36820, 36818, 36819], { big: true, bleed: true }, `${W}: "heavy-hitting raidwide" plus a 15 s DoT`],
  ['Ex1 Valigarmanda', 'Tulidisaster', [36872, 36874, 36875, 36873, 37452], { big: true, bleed: true, hits: 3 }, `${W}: "3-hit heavy raidwide", persistent DoT`],
  ['Ex1 Valigarmanda', 'Wrath Unfurled', [36871, 39237], {}, `${W}: moderate raidwide`],
  ['Ex3 Queen Eternal', 'Aethertithe', [40972, 40973], { hits: 3 }, `${W}: "Constant raidwide damage"`],
  ['Ex3 Queen Eternal', 'Absolute Authority', [41025], { hits: 3 }, `${W}: periodic raid damage`],
  ['Ex3 Queen Eternal', 'Authority Eternal', [41034, 41035], { big: true }, `${W}: "High raidwide damage"`],
  ['Ex4 Zelenia', 'Valorous Ascension', [43206, 43207], { hits: 3 }, `${W}: raid-wide hits; Cactbot timeline: x3`],
  ['Ex6 Guardian Arkveld', 'Forged Fury', [43934, 43935], { hits: 3, bleed: true }, `BossMod: raidwide x3; DoT as in normal mode (Extreme wiki page empty)`],
  ['Ex8 Enuo', 'Lightless World', [50029, 50030, 50031], { big: true, hits: 6 }, `Cactbot timeline: x5 + big hit (Extreme wiki page empty; normal: six massive hits)`],
];
const out = { _about: 'Hand-checked raidwide corrections, keyed by hex action ID. Read by tools/gen-raidwide-profiles.js. Fields: big, bleed, hits, nextBigIn, exclude, name, fight, note.' };
for (const [fight, name, ids, props, note] of rows)
  for (const id of ids) out[id.toString(16).toUpperCase()] = { fight, name, ...props, note };
fs.writeFileSync(process.argv[2], JSON.stringify(out, null, 2) + '\n');
console.log(Object.keys(out).length - 1, 'ids');
