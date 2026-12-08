# Dawntrail raidwides and White Mage cooldowns

Made by `tools/report-raidwides.js Dawntrail` from the fight data the plugin uses (`BossMod/Fork/Logic/RaidwideProfileTable.g.cs`).
Sources: Cactbot timelines and triggers, BossMod's own raidwide components, and hand checks against the Console Games Wiki
(`tools/raidwide-overrides.json`, built by `tools/make-raidwide-overrides.js`).

"Skill" is what the suggestion line shows at level 100 with every cooldown ready. When the first choice is on cooldown it falls back:
multi-hit Liturgy, Temperance, Asylum, Plenary; bleed Asylum, Temperance, Plenary (big with a bleed: Temperance, Asylum, Plenary);
single hit Temperance, Plenary, Liturgy; everyone to 1 HP: Plenary, Temperance, Asylum.
"Next big" is the seconds until the next big or multi-hit raidwide in that fight, when a timeline gives it (shortest seen).
Totals: 29 fights, 124 raidwide attacks (20 big, 16 multi-hit, 7 with a bleed or DoT, 0 that drop everyone to 1 HP), 25 checked by hand.

## Ihuykatumu

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Punutiy Press | plain |  | Temperance | both | 0x8E8C |
| High Wind | plain |  | Temperance | both | 0x8DF5 |

## Worqor Zormor

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Heaving Haymaker | plain |  | Temperance | cactbot+bossmod | 0x8DAD 0x8E17 |
| Frosting Fracas | plain |  | Temperance | both | 0x8DB8 |
| Wind Unbound | plain |  | Temperance | both | 0x8DBA |
| Great Flood | plain |  | Temperance | both | 0x8DD3 |
| Windswrath | plain |  | Temperance | both | 0x8DD6 0x98A2 |
| Enduring Glory | big |  | Temperance | both | 0x8DE0 |

## The Skydeep Cenote

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Troublesome Tail | plain |  | Temperance | both | 0x8F77 |
| Immersion | plain |  | Temperance | both | 0x8F83 |
| Dynamic Dominance | plain |  | Temperance | both | 0x8E60 |
| Ashlayer | plain |  | Temperance | both | 0x8F67 0x8F68 |

## Vanguard

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Electrowave | plain |  | Temperance | both | 0x8EDB 0x9129 |
| Electrothermia | plain |  | Temperance | both | 0x8EF2 |
| Screech | plain |  | Temperance | both | 0x8EF4 |

## Origenics

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Strident Shriek | plain |  | Temperance | both | 0x8EA7 |
| Electrowave | plain |  | Temperance | both | 0x8E13 |
| Psychic Wave | plain |  | Temperance | both | 0x8E54 |

## Alexandria

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Electrowave | plain |  | Temperance | cactbot+both | 0x8DF1 0x8DF2 |
| Holo Ark | big |  | Temperance | cactbot; checked: Console Games Wiki: "high party-wide magical damage" | 0x8FB5 0x8FB6 |
| Elimination | plain |  | Temperance | cactbot+manual; checked: Console Games Wiki: party-wide magical damage | 0x8FBB 0x8FBC |
| Cytolysis | plain |  | Temperance | both | 0x8E23 |
| Disassembly | plain |  | Temperance | both | 0x8DE3 |
| Disruption | plain | 147 s | Temperance | both | 0x8F9D |

## Tender Valley

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Barbed Bellow | plain |  | Temperance | bossmod | 0x9210 |
| Carbonaceous Combustion | plain |  | Temperance | bossmod | 0x8ECD |
| Greatest Labyrinth | plain |  | Temperance | bossmod | 0x8F89 |
| Dubious Tulidisaster | plain |  | Temperance | bossmod | 0x8F8C |
| Greatest Flood | plain |  | Temperance | bossmod | 0x8F94 |

## The Strayborough Deadwalk

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Malicious Mist | bleed/DoT |  | Asylum | both | 0x8EB1 0x9130 |
| Sordid Steam | plain |  | Temperance | both | 0x8F75 |

## Yuweyawata Field Station

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Sparking Fissure | big | 22 s | Temperance | cactbot+both+manual; checked: Console Games Wiki: long cast, several hits of party-wide damage; Cactbot: big | 0x9EB7 0xA12A 0xA133 0x9EB8 |
| Necrohazard | big |  | Temperance | cactbot | 0x9EC6 |
| Electrical Overload | plain | 100 s | Plenary Indulgence (big raidwide 100 s later: Temperance saved) | both | 0x9EBB |
| Free Spirits | plain | 67 s | Plenary Indulgence (big raidwide 67 s later: Temperance saved) | both | 0x9EC0 |
| Bloodburst | plain |  | Temperance | both | 0x9EC7 |
| Leporine Loaf | plain |  | Temperance | both | 0x9E9B |
| Beastly Roar | plain |  | Temperance | both | 0x9EA2 |
| Sonic Howl | plain |  | Temperance | both | 0x9EAA |

## The Underkeep

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Earthsong | plain |  | Temperance | both | 0xA630 |
| Chilling Chirp | plain |  | Temperance | both | 0xA633 |
| Field of Scorn | plain |  | Temperance | both | 0xA653 |
| Entropic Sphere | plain |  | Temperance | both | 0xA61D |

## The Meso Terminal

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Sensory Deprivation | plain |  | Temperance | cactbot; checked: Console Games Wiki: party-wide magical damage | 0xAB15 |
| Sterile Sphere/Pungent Aerosol | plain |  | Temperance | cactbot | 0xAB1D 0xAB1E |
| Medicine Field | plain |  | Temperance | both | 0xAB16 |
| Pungent Aerosol | plain |  | Temperance | both | 0xAB1F |
| Head-splitting Roar | plain |  | Temperance | both | 0xAA3B |
| Impression | plain |  | Temperance | bossmod | 0xAB2B |
| Recollection | plain |  | Temperance | both | 0xAB31 |

## Mistwake

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Bio II | plain |  | Temperance | cactbot+bossmod | 0xB120 0xB121 |
| Thunder IV | plain |  | Temperance | cactbot+bossmod | 0xB126 0xB127 |
| Earthquake | plain |  | Temperance | both | 0xA93F |
| Thunderspark | plain |  | Temperance | both | 0xB0EB |

## The Clyteum

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Eyes on Me | plain |  | Temperance | bossmod | 0xBF00 |
| Ripples of Gloom | plain |  | Temperance | bossmod | 0xC4E8 |
| Rubbish Disposal | plain |  | Temperance | bossmod | 0xBF18 |

## Worqor Lar Dor (Valigarmanda)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Skyruin | bleed/DoT | 24 s | Asylum | cactbot+both; checked: Console Games Wiki: party-wide damage plus a 12 s element DoT | 0x8D41 0x95C2 0x8D42 0x8D43 |
| Disaster Zone | plain | 42 s | Plenary Indulgence (big raidwide 42 s later: Temperance saved) | cactbot+bossmod | 0x8D44 0x8D46 0x8D45 0x8D47 |
| Hail of Feathers | 4 hits |  | Liturgy of the Bell | cactbot+bossmod; checked: Console Games Wiki: 4 hits (4 feathers) | 0x8D4A 0x8E09 |
| Tulidisaster | big, 3 hits, bleed/DoT | 8 s | Liturgy of the Bell | cactbot+both; checked: Console Games Wiki: 3 hits, leaves a DoT; BossMod: 3x raidwide | 0x8D66 0x8D67 0x8D68 0x8D65 |
| Ruin Foretold | plain |  | Temperance | both | 0x9691 |

## Everkeep (Zoraal Ja)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Soul Overflow | big |  | Temperance | both | 0x934B 0x9370 |
| Calamity's Edge | plain | 125 s | Temperance | both | 0x934C |
| Dawn of an Age | plain |  | Temperance | both | 0x9354 |
| Actualize | plain |  | Temperance | both | 0x9356 |

## The Interphos (Queen Eternal)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Aethertithe | 3 hits | 110 s | Liturgy of the Bell | cactbot+manual; checked: Console Games Wiki: continuous damage; BossMod: many repeated raidwides | 0x8EFC 0x8EFD |
| Royal Banishment | 5 hits | 19 s | Liturgy of the Bell | cactbot | 0x8F24 |
| Absolute Authority | 5 hits | 63 s | Liturgy of the Bell | cactbot; checked: Console Games Wiki: boss continually pulses damage; BossMod: 5 raidwide IDs | 0x9A6B |
| Downburst | plain | 50 s | Plenary Indulgence (big raidwide 50 s later: Temperance saved) | both | 0x8F02 |
| Powerful Gust | plain | 29 s | Plenary Indulgence (big raidwide 29 s later: Temperance saved) | both | 0x8F04 |
| Royal Domain | plain | 34 s | Plenary Indulgence (big raidwide 34 s later: Temperance saved) | both | 0x8EFB |
| Virtual Shift | plain | 16 s | Plenary Indulgence (big raidwide 16 s later: Temperance saved) | both | 0x8EFE 0x8EFF 0x8F00 |

## Recollection (Zelenia)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Thorned Catharsis | plain |  | Temperance | bossmod | 0xA877 |
| Roseblood Bloom | plain |  | Temperance | bossmod | 0xA9D7 |
| Valorous Ascension | 3 hits |  | Liturgy of the Bell | bossmod+manual; checked: Console Games Wiki: raid-wide, 3 hits | 0xA83F 0xA83E |
| Perfumed Quietus | big |  | Temperance | manual; checked: BossMod: phase transition raidwide (25 s cast); Extreme version is big in Cactbot | 0xA856 0xA857 |

## The Ageless Necropolis (Necron)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Neutron Ring | plain |  | Temperance | bossmod | 0xADFA 0xADFB |
| Fear of Death | plain |  | Temperance | bossmod | 0xADE9 |
| Grand Cross | plain |  | Temperance | bossmod | 0xADF5 0xADF7 |
| Darkness of Eternity | plain |  | Temperance | bossmod | 0xADFD 0xADFE |

## The Windward Wilds (Guardian Arkveld)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Forged Fury | 3 hits, bleed/DoT |  | Liturgy of the Bell | cactbot+bossmod; checked: Console Games Wiki: raid-wide, 3 hits, Guardian Will damage over time | 0xAB5D 0xAB5E 0xAEF6 0xAEF7 |
| Roar | plain |  | Temperance | both | 0xAB6E 0xB091 |

## Hell on Rails (Doomtrain)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Lightning Express | plain | 36 s | Plenary Indulgence (big raidwide 36 s later: Temperance saved) | cactbot; checked: Console Games Wiki: party-wide physical damage with knockback | 0xB232 |
| Unlimited Express | plain | 15 s | Plenary Indulgence (big raidwide 15 s later: Temperance saved) | cactbot+both | 0xB237 0xB238 |
| Shockwave | plain |  | Temperance | cactbot+both | 0xB24E 0xB24F |
| Windpipe/Lightning Express | plain |  | Temperance | cactbot | 0xB263 |
| Runaway Train | big |  | Temperance | both; checked: Console Games Wiki: "High party-wide physical damage" at the end of the phase | 0xB246 |

## The Unmaking (Enuo)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Lightless World | big, 6 hits |  | Liturgy of the Bell | cactbot+manual; checked: Console Games Wiki: "six-hit raid-wide AoE dealing massive damage" | 0xC327 0xC328 0xC329 |
| Almagest | plain |  | Temperance | both | 0xC308 |
| Meteorain | plain |  | Temperance | both | 0xC333 |

## Worqor Lar Dor (Extreme)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Skyruin | big, bleed/DoT |  | Temperance (then Asylum for the DoT) | cactbot; checked: Console Games Wiki: "heavy-hitting raidwide" plus a 15 s DoT | 0x8FD1 0x8FD2 0x8FD3 0x8FD4 0x95C3 0x95C4 |
| Disaster Zone | big |  | Temperance | cactbot | 0x8FD5 0x8FD7 0x8FD9 |
| Triscourge | plain |  | Temperance | cactbot | 0x8FE7 |
| Wrath Unfurled | plain | 60 s | Plenary Indulgence (big raidwide 60 s later: Temperance saved) | cactbot; checked: Console Games Wiki: moderate raidwide | 0x9007 0x9945 |
| Tulidisaster | big, 3 hits, bleed/DoT | 8 s | Liturgy of the Bell | cactbot+manual; checked: Console Games Wiki: "3-hit heavy raidwide", persistent DoT | 0x9008 0x9009 0x900B 0x924C 0x900A |
| Ruin Foretold | plain |  | Temperance | cactbot | 0x9692 |

## Everkeep (Extreme)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Dawn of an Age | plain |  | Temperance | cactbot | 0x9397 |
| Actualize | plain |  | Temperance | cactbot | 0x9398 |

## The Minstrel's Ballad: Sphene's Burden

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| World Shatter | plain | 27 s | Plenary Indulgence (big raidwide 27 s later: Temperance saved) | cactbot | 0x7692 0xA01C |
| Aethertithe | 3 hits | 44 s | Liturgy of the Bell | cactbot+manual; checked: Console Games Wiki: "Constant raidwide damage" | 0xA00C 0xA00D |
| Virtual Shift | big | 99 s | Temperance | cactbot | 0xA019 0xA01A 0xA01B |
| Absolute Authority | 3 hits | 38 s | Liturgy of the Bell | cactbot; checked: Console Games Wiki: periodic raid damage | 0xA041 |
| Authority Eternal | big | 40 s | Temperance | cactbot; checked: Console Games Wiki: "High raidwide damage" | 0xA04A 0xA04B |
| Royal Domain | plain | 13 s | Plenary Indulgence (big raidwide 13 s later: Temperance saved) | cactbot | 0xA04E |
| Radical Shift | big | 19 s | Temperance | cactbot | 0xA04F |
| Dying Memory | 8 hits | 16 s | Liturgy of the Bell | cactbot | 0xA059 |
| Royal Banishment | 8 hits | 32 s | Liturgy of the Bell | cactbot | 0xA05A |

## Recollection (Extreme)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Valorous Ascension | 3 hits |  | Liturgy of the Bell | cactbot+manual; checked: Console Games Wiki: raid-wide hits; Cactbot timeline: x3 | 0xA8C6 0xA8C7 |
| Thorned Catharsis | plain | 67 s | Plenary Indulgence (big raidwide 67 s later: Temperance saved) | both | 0xA89E |
| Perfumed Quietus | big |  | Temperance | both | 0xA8CD |

## The Minstrel's Ballad: Necron's Embrace

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Fear of Death | plain | 47 s | Plenary Indulgence (big raidwide 47 s later: Temperance saved) | both | 0xAE06 |
| Grand Cross | big | 77 s | Temperance | both | 0xAE18 0xAE1A |
| Neutron Ring | plain | 67 s | Plenary Indulgence (big raidwide 67 s later: Temperance saved) | both+bossmod | 0xAE1F 0xAE20 |
| Darkness of Eternity | big |  | Temperance | both | 0xAE24 0xAE25 |

## The Windward Wilds (Extreme)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Forged Fury | 3 hits, bleed/DoT |  | Liturgy of the Bell | cactbot+both+bossmod; checked: BossMod: raidwide x3; DoT as in normal mode (Extreme wiki page empty) | 0xAB9E 0xAB9F 0xAEF8 0xAEF9 |
| Roar | plain | 15 s | Plenary Indulgence (big raidwide 15 s later: Temperance saved) | both | 0xABAE 0xABAF 0xB092 |

## Hell on Rails (Extreme)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Unlimited Express | plain | 28 s | Plenary Indulgence (big raidwide 28 s later: Temperance saved) | both | 0xB270 |
| Runaway Train | big |  | Temperance | both; checked: Console Games Wiki: "High party-wide physical damage" at the end of the phase | 0xB24D |
| Shockwave | plain |  | Temperance | both | 0xB283 |

## The Unmaking (Extreme)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Lightless World | big, 6 hits |  | Liturgy of the Bell | cactbot+both+manual; checked: Cactbot timeline: x5 + big hit (Extreme wiki page empty; normal: six massive hits) | 0xC36E 0xC36D 0xC36F |
| Self Destruct | plain |  | Temperance | bossmod | 0xC66F |
| Almagest | plain |  | Temperance | both | 0xC334 |
| Meteorain | plain |  | Temperance | both | 0xC381 |

