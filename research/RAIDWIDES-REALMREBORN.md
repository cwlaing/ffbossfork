# RealmReborn raidwides and White Mage cooldowns

Made by `tools/report-raidwides.js RealmReborn` from the fight data the plugin uses (`BossMod/Fork/Logic/RaidwideProfileTable.g.cs`).
Sources: Cactbot timelines and triggers, BossMod's own raidwide components, and hand checks against the Console Games Wiki
(`tools/raidwide-overrides.json`, built by `tools/make-raidwide-overrides.js`).

"Skill" is what the suggestion line shows at level 50 with every cooldown ready. When the first choice is on cooldown it falls back:
multi-hit Liturgy, Temperance, Asylum, Plenary; bleed Asylum, Temperance, Plenary (big with a bleed: Temperance, Asylum, Plenary);
single hit Temperance, Plenary, Liturgy; everyone to 1 HP: Plenary, Temperance, Asylum.
"Next big" is the seconds until the next big or multi-hit raidwide in that fight, when a timeline gives it (shortest seen).
Totals: 33 fights, 39 raidwide attacks (7 big, 4 multi-hit, 1 with a bleed or DoT, 0 that drop everyone to 1 HP), 9 checked by hand.

## Sastasha

No raidwides known.

## Tam Tara Deepcroft

No raidwides known.

## Copperbell

No raidwides known.

## Halatali

No raidwides known.

## Totorak

No raidwides known.

## Haukke

No raidwides known.

## Brayflox

No raidwides known.

## Qarn

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Obliterate | plain |  | none (no raid cooldown at level 50) | bossmod | 0xA4FE |
| Self Destruct | plain |  | none (no raid cooldown at level 50) | bossmod | 0xA502 |
| Creeping Darkness | plain |  | none (no raid cooldown at level 50) | bossmod | 0xA507 |

## Cutters Cry

No raidwides known.

## Stone Vigil

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Rime Wreath | plain |  | none (no raid cooldown at level 50) | bossmod | 0x401 |

## Dzemael Darkhold

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Eyes on Me | plain |  | none (no raid cooldown at level 50) | bossmod | 0xB201 |

## Aurum Vale

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Gold Rush | bleed/DoT |  | none (no raid cooldown at level 50) | manual; checked: Console Games Wiki: "places a damage over time debuff named Gold Lung on all players", stacking | 0xB09E |
| Gold Dust | plain |  | none (no raid cooldown at level 50) | bossmod | 0xB2AD |
| Burr Burrow | plain |  | none (no raid cooldown at level 50) | bossmod | 0xB3AE |

## Castrum Meridianum

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Artificial Plasma | 4 hits |  | none (no raid cooldown at level 50) | manual+bossmod; checked: Console Games Wiki: below 18%, "four instances of unavoidable raidwide damage" | 0x72A8 0x72A9 0x6D81 |
| Incendiary Support | 3 hits |  | none (no raid cooldown at level 50) | bossmod; checked: Console Games Wiki: "3 hits of moderate raidwide damage" | 0x7254 0x7255 |

## Praetorium

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Ceruleum Vent | plain |  | none (no raid cooldown at level 50) | bossmod | 0x6F3A |
| Horrida Bella | plain |  | none (no raid cooldown at level 50) | bossmod | 0x6F4F |

## Wanderers Palace

No raidwides known.

## Amdapor

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Mind Melt | plain |  | none (no raid cooldown at level 50) | bossmod | 0x436 |
| Obliterate | plain |  | none (no raid cooldown at level 50) | bossmod | 0x440 |

## Pharos Sirius

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Breath Wing | plain |  | none (no raid cooldown at level 50) | bossmod | 0x5D3 0x607 |
| Aero Blast | plain |  | none (no raid cooldown at level 50) | bossmod | 0x688 |
| Lunatic Voice | plain |  | none (no raid cooldown at level 50) | bossmod | 0x5CD |

## Snowcloak

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Snow Drift | plain |  | none (no raid cooldown at level 50) | bossmod | 0xC07 0xC08 |
| Northerlies | plain |  | none (no raid cooldown at level 50) | bossmod | 0x738E |
| Thousand Year Storm | plain |  | none (no raid cooldown at level 50) | bossmod | 0x739B |

## Sastasha Hard

No raidwides known.

## Keeper Of The Lake

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Aero Blast | plain |  | none (no raid cooldown at level 50) | bossmod | 0x7259 |
| Animadversion | plain |  | none (no raid cooldown at level 50) | bossmod | 0x7261 |
| Disgust | plain |  | none (no raid cooldown at level 50) | bossmod | 0x74C3 0x74C4 |

## Ifrit N

No raidwides known.

## Titan N

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Tumult | plain | 30 s | none (no raid cooldown at level 50) | cactbot | 0x282 |

## Garuda N

No raidwides known.

## Porta Decumana

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Aerial Blast | big |  | none (no raid cooldown at level 50) | manual+bossmod; checked: Console Games Wiki: "heavy-damage ultimate attack" | 0x7130 0x7144 |
| Earthen Fury | big |  | none (no raid cooldown at level 50) | manual+bossmod; checked: Console Games Wiki: "heavy-damage ultimate attack" | 0x7131 0x7146 |
| Hellfire | plain |  | none (no raid cooldown at level 50) | bossmod | 0x714A |
| Tank Purge | big |  | none (no raid cooldown at level 50) | bossmod; checked: Console Games Wiki: "unavoidable heavy damage-attack" | 0x715E |

## Ifrit H

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Hellfire | big |  | none (no raid cooldown at level 50) | manual; checked: Console Games Wiki: "heavy damage to all players" once the nails are down | 0x54D |

## Garuda H

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Aerial Blast | big |  | none (no raid cooldown at level 50) | bossmod; checked: Console Games Wiki: "massive amount of damage to your entire party" | 0x569 |

## Titan H

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Tumult | 2 hits | 19 s | none (no raid cooldown at level 50) | cactbot | 0x551 |

## Thornmarch H

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Pom Holy Boss | plain |  | none (no raid cooldown at level 50) | bossmod | 0x721A |
| Pom Holy | plain |  | none (no raid cooldown at level 50) | bossmod | 0x721B |
| Memento Moogle | big |  | none (no raid cooldown at level 50) | bossmod; checked: Console Games Wiki: "hard unavoidable damage" | 0x7221 |

## Whorleater H

No raidwides known.

## Ultima

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Tank Purge | big | 48 s | none (no raid cooldown at level 50) | both | 0x5EA |

## Garuda

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Mistral Shriek | plain |  | none (no raid cooldown at level 50) | bossmod | 0x568 |
| Aerial Blast | plain |  | none (no raid cooldown at level 50) | bossmod | 0x612 |

## Titan

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Tumult | 4 hits | 31 s | none (no raid cooldown at level 50) | cactbot | 0x5B9 |
| Gaoler Tumult | plain | 67 s | none (no raid cooldown at level 50) | cactbot | 0x5C4 |

## Ifrit

No raidwides known.

