// builds tools/raidwide-overrides.json from decimal action IDs (as BossMod's enums list them)
const fs = require('fs');
const W = 'Console Games Wiki';
const rows = [
  // fight, name, ids (decimal), props, source note
  ['DT D06 Alexandria, Eliminator', 'Holo Ark', [36789, 36790], { big: true }, `${W}: "high party-wide magical damage"`],
  ['DT D06 Alexandria, Eliminator', 'Elimination', [36795, 36796], {}, `${W}: party-wide magical damage`],
  ['DT D09 Yuweyawata, Lindblum Zaghnal', 'Sparking Fissure', [40632, 41258], { big: true }, `${W}: long cast, several hits of party-wide damage; Cactbot: big`],
  ['DT D11 Meso Terminal, Chirurgeon General', 'Sensory Deprivation', [43797], {}, `${W}: party-wide magical damage`],
  ['DT T01 Valigarmanda', 'Skyruin', [36161, 38338, 36162, 36163], { bleed: true }, `${W}: party-wide damage plus a 12 s element DoT`],
  ['DT T01 Valigarmanda', 'Hail of Feathers', [36170, 36361], { hits: 4 }, `${W}: 4 hits (4 feathers)`],
  ['DT T01 Valigarmanda', 'Tulidisaster', [36197, 36199, 36200, 36198], { big: true, bleed: true, hits: 3 }, `${W}: 3 hits, leaves a DoT; BossMod: 3x raidwide`],
  ['DT T03 Queen Eternal', 'Aethertithe', [36604, 36605], { hits: 3 }, `${W}: continuous damage; BossMod: many repeated raidwides`],
  ['DT T03 Queen Eternal', 'Absolute Authority', [39531], { hits: 5 }, `${W}: boss continually pulses damage; BossMod: 5 raidwide IDs`],
  ['DT T04 Zelenia', 'Valorous Ascension', [43070, 43071], { hits: 3 }, `${W}: raid-wide, 3 hits`],
  ['DT T04 Zelenia', 'Perfumed Quietus', [43094, 43095], { big: true }, `BossMod: phase transition raidwide (25 s cast); Extreme version is big in Cactbot`],
  ['DT T06 Guardian Arkveld', 'Forged Fury', [43869, 43870], { hits: 3, bleed: true }, `${W}: raid-wide, 3 hits, Guardian Will damage over time`],
  ['DT T07 Doomtrain', 'Lightning Express', [45618], {}, `${W}: party-wide physical damage with knockback`],
  ['DT T07 Doomtrain', 'Runaway Train', [45638, 45645], { big: true }, `${W}: "High party-wide physical damage" at the end of the phase`],
  ['DT T08 Enuo', 'Lightless World', [49959, 49960, 49961], { big: true, hits: 6 }, `${W}: "six-hit raid-wide AoE dealing massive damage"`],
  ['DT Ex1 Valigarmanda', 'Skyruin', [38340, 36817, 38339, 36820, 36818, 36819], { big: true, bleed: true }, `${W}: "heavy-hitting raidwide" plus a 15 s DoT`],
  ['DT Ex1 Valigarmanda', 'Tulidisaster', [36872, 36874, 36875, 36873, 37452], { big: true, bleed: true, hits: 3 }, `${W}: "3-hit heavy raidwide", persistent DoT`],
  ['DT Ex1 Valigarmanda', 'Wrath Unfurled', [36871, 39237], {}, `${W}: moderate raidwide`],
  ['DT Ex3 Queen Eternal', 'Aethertithe', [40972, 40973], { hits: 3 }, `${W}: "Constant raidwide damage"`],
  ['DT Ex3 Queen Eternal', 'Absolute Authority', [41025], { hits: 3 }, `${W}: periodic raid damage`],
  ['DT Ex3 Queen Eternal', 'Authority Eternal', [41034, 41035], { big: true }, `${W}: "High raidwide damage"`],
  ['DT Ex4 Zelenia', 'Valorous Ascension', [43206, 43207], { hits: 3 }, `${W}: raid-wide hits; Cactbot timeline: x3`],
  ['DT Ex6 Guardian Arkveld', 'Forged Fury', [43934, 43935], { hits: 3, bleed: true }, `BossMod: raidwide x3; DoT as in normal mode (Extreme wiki page empty)`],
  ['DT Ex8 Enuo', 'Lightless World', [50029, 50030, 50031], { big: true, hits: 6 }, `Cactbot timeline: x5 + big hit (Extreme wiki page empty; normal: six massive hits)`],

  // Endwalker
  ['EW D10 Fell Court of Troia, Scarmiglione', "Corruptor's Pitch", [30245, 30247, 30248, 30249], { hits: 8 }, `${W}: "seven weak hits in a row, followed by a much stronger eighth hit"`],
  ['EW T01 Zodiark', 'Kokytos', [27687, 27743], { hpTo1: true }, `${W}: "reduces everyone's HP to 1"`],
  ['EW T02 Hydaelyn', 'Exodus', [26043, 26066], { big: true }, `${W}: "Huge raid-wide AoE"`],
  ['EW T03 Endsinger', 'Ultimate Fate', [27481], { big: true }, `${W}: "Heavy raid-wide damage based on how far the Despair gauge filled"`],
  ['EW T04 Barbariccia', 'Knuckle Drum', [30103, 30164, 30165], { big: true, hits: 10 }, `${W}: hits several times, increasingly higher damage; BossMod: 10 hits`],
  ['EW T04 Barbariccia', 'Curling Iron', [30130, 30178], { big: true }, `${W} (Extreme): "massive raidwide damage" when the boss lands`],
  ['EW T05 Rubicante', 'Ghastly Torch', [31956], { bleed: true }, `${W}: raidwide plus a stack of Burns (DoT)`],
  ['EW T05 Rubicante', 'Blazing Rapture', [31954], { big: true, bleed: true }, `${W}: unavoidable raidwide, Burns DoT on the party; Cactbot: big`],
  ['EW T07 Zeromus', 'Abyssal Nox', [35575], { hpTo1: true }, `${W}: "Reduces everyone to 1 HP" and Doom`],
  ['EW T07 Zeromus', 'Big Bang', [35587], { bleed: true }, `${W}: raidwide, Big Bounce DoT`],
  ['EW T07 Zeromus', 'Big Crunch', [35588], { bleed: true }, `${W}: raidwide, Big Bounce DoT on everyone`],
  ['EW T07 Zeromus', 'Nostalgia', [35610, 35612], { big: true, hits: 7 }, `${W}: 4 + 2 + 1 raidwide hits, the last "deals more damage"`],
  ['EW Ex1 Zodiark', 'Kokytos', [27744], { hpTo1: true }, `${W}: "all players will have their HP reduced to one"`],
  ['EW Ex1 Zodiark', 'Phobos', [26608], { big: true, bleed: true }, `${W}: "heavy raidwide damage", strong Bleed`],
  ['EW Ex1 Zodiark', 'Apomnemoneumata', [28027], { big: true }, `${W}: "heavy damage" (the version that isn't the instant kill)`],
  ['EW Ex2 Hydaelyn', 'Exodus', [26155], { big: true }, `${W}: Conviction "deals heavy raid-wide damage"`],
  ['EW Ex3 Endsinger', 'Telomania', [29379, 29380, 29381], { hits: 5, bleed: true }, `${W}: 4 back-to-back raidwide hits and a final one with a bleed`],
  ['EW Ex4 Barbariccia', 'Knuckle Drum', [30104, 30105], { big: true, hits: 10 }, `${W}: "repeated heavy raidwide damage"`],
  ['EW Ex4 Barbariccia', 'Curling Iron', [30131], { big: true }, `${W}: "massive raidwide damage"`],
  ['EW Ex5 Rubicante', 'Ghastly Torch', [32009], { bleed: true }, `${W}: raidwide with a stacking Burns DoT`],
  ['EW Ex5 Rubicante', 'Blazing Rapture', [32006, 32007], { big: true, bleed: true }, `${W}: unavoidable raidwide, party gets Burns`],
  ['EW Ex7 Zeromus', 'Abyssal Nox', [35647], { hpTo1: true }, `${W}: "Reduces everyone to 1 HP and inflicts Doom"`],
  ['EW Ex7 Zeromus', 'Big Bang', [35660], { big: true, bleed: true }, `${W}: "deals high raidwide damage", Big Bounce DoT`],
  ['EW Ex7 Zeromus', 'Big Crunch', [35661], { bleed: true }, `${W}: like Big Bang, Big Bounce DoT`],
  ['EW Ex7 Zeromus', 'Nostalgia', [35691, 35693], { big: true, hits: 7 }, `${W}: "Seven hits of raidwide damage"`],
];
const out = { _about: 'Hand-checked raidwide corrections, keyed by hex action ID. Read by tools/gen-raidwide-profiles.js. Fields: big, bleed, hits, hpTo1, nextBigIn, exclude, name, fight, note. fight starts with the expansion (DT, EW, ...).' };
for (const [fight, name, ids, props, note] of rows)
  for (const id of ids) out[id.toString(16).toUpperCase()] = { fight, name, ...props, note };
fs.writeFileSync(process.argv[2], JSON.stringify(out, null, 2) + '\n');
console.log(Object.keys(out).length - 1, 'ids');
