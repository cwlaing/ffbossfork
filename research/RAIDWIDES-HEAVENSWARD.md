# Heavensward raidwides and White Mage cooldowns

Made by `tools/report-raidwides.js Heavensward` from the fight data the plugin uses (`BossMod/Fork/Logic/RaidwideProfileTable.g.cs`).
Sources: Cactbot timelines and triggers, BossMod's own raidwide components, and hand checks against the Console Games Wiki
(`tools/raidwide-overrides.json`, built by `tools/make-raidwide-overrides.js`).

"Skill" is what the suggestion line shows at level 60 with every cooldown ready. When the first choice is on cooldown it falls back:
multi-hit Liturgy, Temperance, Asylum, Plenary; bleed Asylum, Temperance, Plenary (big with a bleed: Temperance, Asylum, Plenary);
single hit Temperance, Plenary, Liturgy; everyone to 1 HP: Plenary, Temperance, Asylum.
"Next big" is the seconds until the next big or multi-hit raidwide in that fight, when a timeline gives it (shortest seen).
Totals: 32 fights, 64 raidwide attacks (10 big, 1 multi-hit, 1 with a bleed or DoT, 0 that drop everyone to 1 HP), 11 checked by hand.

## Dusk Vigil

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Prehistoric Trumpet | plain |  | none (no raid cooldown at level 60) | bossmod | 0xE5C |
| Brain Drain | plain |  | none (no raid cooldown at level 60) | bossmod | 0xE6B |

## Sohm Al

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Leafstorm | plain |  | none (no raid cooldown at level 60) | both | 0xED6 |
| Primordial Roar | plain |  | none (no raid cooldown at level 60) | both | 0xEE2 |
| The Song | plain |  | none (no raid cooldown at level 60) | bossmod | 0x1383 |
| Dark Star | plain |  | none (no raid cooldown at level 60) | both | 0xEE4 |

## Aery

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Deafening Bellow | plain |  | none (no raid cooldown at level 60) | bossmod | 0x7A01 0x75FE |
| Touchdown | plain |  | none (no raid cooldown at level 60) | bossmod | 0x75F7 |
| Massacre | plain |  | none (no raid cooldown at level 60) | bossmod | 0x75FF |

## The Vault

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Holiest of Holy | plain |  | none (no raid cooldown at level 60) | both | 0x101E |
| Altar Pyre | plain |  | none (no raid cooldown at level 60) | both | 0x1035 |

## Great Gubal Library

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Words of Winter | plain |  | none (no raid cooldown at level 60) | bossmod | 0xF79 |

## Aetherochemical Research Facility

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Shadow Flare | plain |  | none (no raid cooldown at level 60) | cactbot+bossmod | 0x1109 0x7C8D 0x7CA6 0x7CB5 |
| Annihilation | big |  | none (no raid cooldown at level 60) | cactbot+bossmod+manual; checked: Console Games Wiki: "Heavy raid-wide damage" | 0x110A 0x8100 0x7CB7 |
| Self-detonate? | plain |  | none (no raid cooldown at level 60) | both | 0x10E3 |
| Universal Manipulation | bleed/DoT |  | Asylum | bossmod; checked: Console Games Wiki: room-wide damage plus Bleeding and four other debuffs | 0x7C9C |

## Neverreap

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Turbine | plain |  | none (no raid cooldown at level 60) | bossmod | 0x1014 |

## Fractal Continuum

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Atmospheric Displacement | plain |  | none (no raid cooldown at level 60) | cactbot | 0xF7E |
| Unholy | plain |  | none (no raid cooldown at level 60) | cactbot | 0xF8A |

## Saint Mociannes Arboretum

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Soul Vacuum | plain |  | none (no raid cooldown at level 60) | bossmod | 0x1465 |

## Pharos Sirius Hard

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Corrupture | plain |  | none (no raid cooldown at level 60) | bossmod | 0x14C6 |
| Big Burst Grey | plain |  | none (no raid cooldown at level 60) | bossmod | 0x14CE |
| Blue Flame | plain |  | none (no raid cooldown at level 60) | bossmod | 0x14D1 |
| Big Burst | plain |  | none (no raid cooldown at level 60) | bossmod | 0x14D3 |

## Antitower

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Gyrating Glare | plain |  | none (no raid cooldown at level 60) | bossmod | 0x7C5B |

## Lost City Of Amdapor Hard

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Cure IV | plain |  | none (no raid cooldown at level 60) | cactbot | 0x15E0 |
| Neuro Squama | plain |  | none (no raid cooldown at level 60) | both | 0x15C5 |
| Ancient Libra | plain |  | none (no raid cooldown at level 60) | bossmod+both | 0x15D6 0x167D |

## Sohr Khai

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Breath Wing | plain |  | none (no raid cooldown at level 60) | bossmod | 0x17DB |
| Pom Holy | plain |  | none (no raid cooldown at level 60) | bossmod | 0x1784 |
| Holy Storm | plain |  | none (no raid cooldown at level 60) | bossmod | 0x7D7F |
| Diamond Storm | plain |  | none (no raid cooldown at level 60) | bossmod | 0x7D80 |

## Hullbreaker Isle Hard

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Flash Freeze | plain |  | none (no raid cooldown at level 60) | bossmod | 0x17E7 |
| Blanket Thunder | plain |  | none (no raid cooldown at level 60) | bossmod | 0x17EC |
| Bullet Hell | big |  | none (no raid cooldown at level 60) | bossmod; checked: Console Games Wiki: "high-damaging room-wide AoE" | 0x17F9 |

## Xelphatol

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Long Burst | plain |  | none (no raid cooldown at level 60) | cactbot | 0x19C8 |
| Ixali Aero III | plain |  | none (no raid cooldown at level 60) | bossmod+both | 0x19E5 0x19D5 |
| Aerial Blast | plain |  | none (no raid cooldown at level 60) | both | 0x19DE |

## Great Gubal Library Hard

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Bibliocide | plain |  | none (no raid cooldown at level 60) | both | 0x1945 |
| Properties of Darkness II | plain |  | none (no raid cooldown at level 60) | both | 0x1955 |

## Baelsars Wall

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Launcher | plain |  | none (no raid cooldown at level 60) | both | 0x1CBC |
| Beak of the Griffin | plain |  | none (no raid cooldown at level 60) | both | 0x1CC3 |
| Lionshead | plain |  | none (no raid cooldown at level 60) | both | 0x1CCA |

## Sohm Al Hard

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Inflammable Fumes | plain |  | none (no raid cooldown at level 60) | both | 0x1C30 0x1C31 |

## Ravana

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Bloody Fuller | plain |  | none (no raid cooldown at level 60) | bossmod | 0xE93 |
| Pillars of Heaven | plain |  | none (no raid cooldown at level 60) | bossmod | 0xE9A |

## Bismarck

No raidwides known.

## Thordan

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Ancient Quaga | plain |  | none (no raid cooldown at level 60) | bossmod | 0x1066 |
| Sacred Cross | plain |  | none (no raid cooldown at level 60) | bossmod | 0x106D |

## Sephirot

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Tiferet | plain |  | none (no raid cooldown at level 60) | cactbot | 0x1568 |
| Ein Sof Ohr | big |  | none (no raid cooldown at level 60) | cactbot; checked: Console Games Wiki: "dealing massive unavoidable damage to the entire party" | 0x1571 |
| Chesed Gevurah | plain |  | none (no raid cooldown at level 60) | cactbot+both | 0x1578 0x1579 |

## Nidhogg

No raidwides known.

## Sophia

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Cloudy Heavens | plain |  | none (no raid cooldown at level 60) | bossmod | 0x1980 |

## Zurvan

No raidwides known.

## Bismarck

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Cetacean Rage | plain |  | none (no raid cooldown at level 60) | bossmod | 0xFAA 0x1336 |

## Ravana

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Chandrahas | big |  | none (no raid cooldown at level 60) | cactbot; checked: Console Games Wiki: phase 3, "dealing high damage to the party" | 0xEB5 |
| Bloody Fuller | big |  | none (no raid cooldown at level 60) | bossmod; checked: Console Games Wiki: phase 3, "dealing high damage to the party" | 0xEB3 |

## Thordan

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Ancient Quaga | plain |  | none (no raid cooldown at level 60) | cactbot | 0x1485 |
| Ultimate End | big |  | none (no raid cooldown at level 60) | cactbot | 0x148E |
| Pure of Soul | plain |  | none (no raid cooldown at level 60) | cactbot | 0x14B1 0x14B2 |
| Holiest of Holy | plain |  | none (no raid cooldown at level 60) | both | 0x1495 |

## Sephirot

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Ein Sof Ohr | big |  | none (no raid cooldown at level 60) | manual; checked: Console Games Wiki: "dealing massive unavoidable damage to the entire party" | 0x1570 |

## Nidhogg

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Final Chorus | big |  | none (no raid cooldown at level 60) | manual; checked: Console Games Wiki: party-wide, "much higher damage" than Mortal Chorus | 0x17A9 0x17AA |

## Sophia

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| The Scales of Wisdom | big | 18 s | none (no raid cooldown at level 60) | cactbot; checked: Console Games Wiki: "high magic damage" to the party | 0x1981 0x1AE1 |
| Cintamani | 2 hits | 21 s | Asylum | cactbot; checked: Console Games Wiki: "Always cast three times in quick succession" (Cactbot's timeline has x2 early on) | 0x19C5 |

## Zurvan

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Ahura Mazda | big |  | none (no raid cooldown at level 60) | cactbot; checked: Console Games Wiki: party-wide, "high physical damage" | 0x1C60 |

