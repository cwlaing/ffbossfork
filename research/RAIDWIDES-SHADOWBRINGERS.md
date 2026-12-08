# Shadowbringers raidwides and White Mage cooldowns

Made by `tools/report-raidwides.js Shadowbringers` from the fight data the plugin uses (`BossMod/Fork/Logic/RaidwideProfileTable.g.cs`).
Sources: Cactbot timelines and triggers, BossMod's own raidwide components, and hand checks against the Console Games Wiki
(`tools/raidwide-overrides.json`, built by `tools/make-raidwide-overrides.js`).

"Skill" is what the suggestion line shows at level 80 with every cooldown ready. When the first choice is on cooldown it falls back:
multi-hit Liturgy, Temperance, Asylum, Plenary; bleed Asylum, Temperance, Plenary (big with a bleed: Temperance, Asylum, Plenary);
single hit Temperance, Plenary, Liturgy; everyone to 1 HP: Plenary, Temperance, Asylum.
"Next big" is the seconds until the next big or multi-hit raidwide in that fight, when a timeline gives it (shortest seen).
Totals: 28 fights, 97 raidwide attacks (12 big, 2 multi-hit, 4 with a bleed or DoT, 2 that drop everyone to 1 HP), 19 checked by hand.

## Holminster

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| The Path of Light | plain |  | Temperance | both | 0x3DC5 |
| Scold's Bridle | plain |  | Temperance | both | 0x3DD0 |
| Scavenger's Daughter | plain |  | Temperance | both | 0x3DD8 |

## Dohn Mheg

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Landsblood | 3 hits | 72 s | Temperance | both+manual; checked: Console Games Wiki: "Constant party-wide damage every few seconds" | 0x1E8E 0x1EDB |
| Tiiimbeeer | plain |  | Temperance | both | 0x22D3 |
| Virtuosic Capriccio | bleed/DoT |  | Asylum | both; checked: Console Games Wiki: party-wide damage and "a weak Bleeding debuff on all players" | 0x358C |

## Qitana Ravel

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Lozatl's Scorn | plain |  | Temperance | both | 0x3C8B |
| Soundwave | plain |  | Temperance | both | 0x3C92 |
| Subsonics | plain |  | Temperance | both | 0x3C93 |
| Glossolalia | plain |  | Temperance | both | 0x3C9B |

## Malikahs Well

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| High Pressure | plain |  | Temperance | both | 0x3CEC |
| Intestinal Crank | plain |  | Temperance | both | 0x3CF1 |

## Mt Gulg

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Cyclone Wing | plain |  | Temperance | cactbot+bossmod | 0x3CFC 0x3CFD |
| Sacrament of Penance | plain |  | Temperance | both+bossmod | 0x3D0B 0x3D0C |
| Orison Fortissimo | plain |  | Temperance | both+bossmod | 0x3D14 0x3D15 |

## Amaurot

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Shrill Shriek | plain |  | Temperance | both | 0x3CCF |
| Shadow Wreck | plain |  | Temperance | both | 0x3CE3 |

## Twinning

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Beastly Roar | plain |  | Temperance | both | 0x3D64 |
| High-Tension Discharger | plain |  | Temperance | both | 0x3DFC |

## Akadaemia Anyder

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Marine Mayhem | plain |  | Temperance | both | 0x3E06 |
| Arbor Storm | plain |  | Temperance | both | 0x3E17 |
| Thunderbolt | plain |  | Temperance | both | 0x3E24 |

## Grand Cosmos

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Immortal Anathema | plain |  | Temperance | both | 0x49A3 |
| Ode To Lost Love | plain |  | Temperance | both | 0x471C |
| Culling Blade | plain |  | Temperance | both | 0x4765 |

## Anamnesis Anyder

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Inscrutability | bleed/DoT |  | Asylum | both; checked: Console Games Wiki: party-wide damage plus an incurable 12 s Bleeding | 0x4B6A 0x4B73 |
| The Final Verse | plain |  | Temperance | both | 0x4B58 |
| Seabed Ceremony | plain |  | Temperance | bossmod | 0x4B7C |
| Seafoam | plain |  | Temperance | bossmod | 0x4B88 |

## Heroes Gauntlet

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Spectral Whirlwind | plain |  | Temperance | both | 0x4FCC |
| Chaos Storm | plain |  | Temperance | both | 0x4F60 |
| Wild Rage Knockback | plain |  | Temperance | bossmod | 0x5204 |
| Beastly Fury | plain |  | Temperance | both | 0x520C |

## Matoyas Relict

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Stone Age | plain |  | Temperance | cactbot+bossmod | 0x5491 0x5492 |
| Tender Loin | plain |  | Temperance | both+bossmod | 0x5913 0x5914 |

## Paglthan

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Electric Burst | plain |  | Temperance | both | 0x5C4D |
| Defensive Reaction | big |  | Temperance | both; checked: Console Games Wiki: "High party-wide damage" | 0x5C9E |
| Twisted Scream | plain | 61 s | Plenary Indulgence (big raidwide 61 s later: Temperance saved) | both | 0x5B47 |
| Gigaflare | big | 110 s | Temperance | both; checked: Console Games Wiki: "High unavoidable party-wide damage" | 0x5B57 |

## Titania

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Being Mortal | plain |  | Temperance | both | 0x3D51 |
| Puck's Caprice | plain |  | Temperance | both | 0x3D56 |
| Bright Sabbath | plain |  | Temperance | both | 0x3D5C |

## Innocence

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Realmrazer | plain |  | Temperance | both+bossmod | 0x3E9A 0x3E9B |
| Scolds Bridle | plain |  | Temperance | bossmod | 0x3E9E |

## Hades

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Black Cauldron | plain | 19 s | Plenary Indulgence (big raidwide 19 s later: Temperance saved) | both | 0x415A |
| Chorus of the Lost | plain |  | Temperance | both | 0x416C |
| Life In Captivity | plain | 57 s | Plenary Indulgence (big raidwide 57 s later: Temperance saved) | both | 0x4175 |
| The Dark Devours | big | 15 s | Temperance | both+manual; checked: Console Games Wiki: "tremendous AoE damage", cast repeatedly in the finale | 0x4177 0x4179 0x417A |
| Titanomachy | plain |  | Temperance | both | 0x4180 |
| Ancient Dark IV | plain |  | Temperance | both | 0x4597 |

## Warrior Of Light

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Terror Unleashed | HP to 1 | 130 s | Plenary Indulgence (everyone drops to 1 HP: heal after) | both; checked: Console Games Wiki: "Reduces the entire party's HP to 1" | 0x4F27 |
| Elddragon Dive | big | 94 s | Temperance | both; checked: Console Games Wiki: "High damage to the entire party" | 0x4F29 |
| Radiant Sacrament | plain |  | Temperance | bossmod | 0x4F48 |
| Ascendance | plain |  | Temperance | both | 0x5331 |
| Ultimate Crossover | plain | 74 s | Plenary Indulgence (big raidwide 74 s later: Temperance saved) | both | 0x547C |

## Ruby Weapon

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Dalamud Impact | big | 12 s | Temperance | cactbot; checked: Console Games Wiki: "the entire raid will take tremendous damage" | 0x4AAE |
| Optimized Ultima | plain |  | Temperance | both | 0x4AA8 |
| Ruby Flare | plain |  | Temperance | bossmod | 0x4AC1 |
| Outrage | plain |  | Temperance | both | 0x4AC8 |

## Emerald Weapon

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Optimized Ultima | plain |  | Temperance | cactbot+both | 0x5556 0x5555 0x5B0F |

## Diamond Weapon

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Outrage | big | 59 s | Temperance | both; checked: Console Games Wiki: "High Raid-wide damage" | 0x5FD7 |

## Titania

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Being Mortal | big | 9 s | Temperance | cactbot+both; checked: Console Games Wiki: "high party-wide damage" | 0x3D32 0x3D33 |
| Puck's Caprice | plain |  | Temperance | both | 0x3D3A |
| Spring Shower | plain |  | Temperance | bossmod | 0x3D46 |
| Bright Sabbath | plain |  | Temperance | both | 0x3D4B |
| Whispering Wind | plain |  | Temperance | both | 0x40E2 |

## Innocence

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Scold's Bridle | big | 146 s | Temperance | both; checked: Console Games Wiki: "high party-wide damage" | 0x3EC8 |
| Shadowreaver | big | 46 s | Temperance | both; checked: Console Games Wiki: "High party-wide damage" (normal; the Extreme uses the same action) | 0x3EEA |

## Hades

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Quake III | plain |  | Temperance | cactbot | 0x47B8 |
| Quadrastrike | 2 hits, bleed/DoT | 58 s | Temperance | cactbot; checked: Console Games Wiki: two party-wide hits, then "a painful 30 second incurable Bleeding" | 0x47F4 0x47F5 |
| Quadrastrike Tower | bleed/DoT | 53 s | Asylum | cactbot | 0x47F6 |
| Blizzard Sphere | plain |  | Temperance | bossmod | 0x47BD |
| Fire Sphere | plain |  | Temperance | bossmod | 0x47BE |
| Annihilation | plain |  | Temperance | both | 0x47BF |
| Universal Manipulation | big |  | Temperance | both; checked: Console Games Wiki: "extreme party-wide damage" | 0x47C8 |
| Blight | plain |  | Temperance | both; checked: Console Games Wiki: Blight increases damage taken for 30 s; not a damage-over-time (Cactbot calls it a bleed) | 0x47CC |
| Shadow Flare | plain |  | Temperance | both+bossmod | 0x47D0 0x47FC |
| Chorus of the Lost | plain |  | Temperance | bossmod | 0x47DB |
| Titanomachy Enrage | plain |  | Temperance | both | 0x47EF |
| Gigantomachy | plain | 8 s | Plenary Indulgence (big raidwide 8 s later: Temperance saved) | both | 0x47F3 |
| Life In Captivity | plain | 115 s | Plenary Indulgence (big raidwide 115 s later: Temperance saved) | both | 0x4948 |

## Ruby Weapon

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Meteor Project | big | 62 s | Temperance | cactbot; checked: Console Games Wiki: Dalamud "heavily damages the entire raid" | 0x4AAA |
| Dalamud Impact | big | 14 s | Temperance | cactbot; checked: Console Games Wiki: "extreme party-wide damage" | 0x4B0B |
| Optimized Ultima | plain |  | Temperance | both | 0x4ABE |
| Change of Heart | plain | 44 s | Plenary Indulgence (big raidwide 44 s later: Temperance saved) | both | 0x4AFC |
| Ruby Flare | plain |  | Temperance | bossmod | 0x4B01 |
| Outrage | plain |  | Temperance | both | 0x4B04 |

## Varis

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Altius | plain |  | Temperance | both | 0x4CCA |
| Self Detonate | plain |  | Temperance | bossmod | 0x4CEC |

## Warrior Of Light

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Terror Unleashed | HP to 1 |  | Plenary Indulgence (everyone drops to 1 HP: heal after) | both; checked: Console Games Wiki: "All players are set to 1 HP" | 0x4F09 |
| Elddragon Dive | plain |  | Temperance | both | 0x4F0B |
| Ultimate Crossover | plain |  | Temperance | bossmod | 0x515A |

## Emerald Weapon

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Optimized Ultima | plain |  | Temperance | cactbot+both | 0x5B10 0x55B1 0x55B2 |
| Magitek Cannon | plain |  | Temperance | both | 0x55BE |
| Disruption Field | plain |  | Temperance | both | 0x5B02 |

## Diamond Weapon

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Diamond Rain | plain | 95 s | Plenary Indulgence (big raidwide 95 s later: Temperance saved) | both | 0x5FA7 |
| Outrage | plain |  | Temperance | both | 0x5FBC |

