# Stormblood raidwides and White Mage cooldowns

Made by `tools/report-raidwides.js Stormblood` from the fight data the plugin uses (`BossMod/Fork/Logic/RaidwideProfileTable.g.cs`).
Sources: Cactbot timelines and triggers, BossMod's own raidwide components, and hand checks against the Console Games Wiki
(`tools/raidwide-overrides.json`, built by `tools/make-raidwide-overrides.js`).

"Skill" is what the suggestion line shows at level 70 with every cooldown ready. When the first choice is on cooldown it falls back:
multi-hit Liturgy, Temperance, Asylum, Plenary; bleed Asylum, Temperance, Plenary (big with a bleed: Temperance, Asylum, Plenary);
single hit Temperance, Plenary, Liturgy; everyone to 1 HP: Plenary, Temperance, Asylum.
"Next big" is the seconds until the next big or multi-hit raidwide in that fight, when a timeline gives it (shortest seen).
Totals: 32 fights, 98 raidwide attacks (22 big, 1 multi-hit, 2 with a bleed or DoT, 1 that drop everyone to 1 HP), 22 checked by hand.

## Sirensong Sea

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Bloodburst | plain |  | Plenary Indulgence | cactbot | 0x1F5C |
| Sea Swallows All | plain |  | Plenary Indulgence | both | 0x1F58 |
| Overtow | plain |  | Plenary Indulgence | both | 0x1F59 |
| Somber Melody | plain |  | Plenary Indulgence | both | 0x1F67 |

## Shisui Of The Violet Tides

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Thick Fog | plain |  | Plenary Indulgence | both | 0x1F80 |

## Bardams Mettle

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Wind Unbound | plain |  | Plenary Indulgence | both | 0x1F0A |

## Doma Castle

No raidwides known.

## Castrum Abania

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Magitek Fire III | plain |  | Plenary Indulgence | both | 0x1F16 |
| Elemental Overload | plain |  | Plenary Indulgence | bossmod+both | 0x82A8 0x82A9 0x82AA 0x82AB 0x82AC 0x82AD |

## Ala Mhigo

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Electromagnetic Field | plain |  | Plenary Indulgence | both | 0x204D |
| Mana Burst | plain |  | Plenary Indulgence | both | 0x204F |
| Concentrativity | big | 10 s | Plenary Indulgence | both; checked: Console Games Wiki: "Area-wide AoE, high damage" | 0x206D |
| Storm, Swell, Sword | plain | 13 s | Plenary Indulgence | both | 0x2070 |

## Kugane Castle

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Kenki Release | plain |  | Plenary Indulgence | both | 0x1E93 |
| Harakiri? | plain |  | Plenary Indulgence | both | 0x1E9F |
| Metta-Giri | plain |  | Plenary Indulgence | both | 0x1EA3 |
| Zanmato | plain |  | Plenary Indulgence | bossmod | 0x1EA4 |

## Temple Of The Fist

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Cardinal Shift | plain |  | Plenary Indulgence | cactbot | 0x1FDA |
| Electric Burst | plain |  | Plenary Indulgence | both | 0x1FD6 |
| Spirit Wave | plain |  | Plenary Indulgence | both | 0x1FE7 |
| Furious Fists | plain |  | Plenary Indulgence | both | 0x1FEF |
| Rhalgrs Fist | plain |  | Plenary Indulgence | bossmod | 0x1FF0 |

## Drowned City Of Skalla

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Rising Seas | plain |  | Plenary Indulgence | both | 0x2650 |
| Shifting Light | plain |  | Plenary Indulgence | both | 0x265A |
| Order To Detonate? | plain |  | Plenary Indulgence | both | 0x265B |

## Hells Lid

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Reaper's Gale | plain |  | Plenary Indulgence | both | 0x27CB |
| Hell of Waves | plain |  | Plenary Indulgence | both+bossmod | 0x27D3 0x2A7E |

## Fractal Continuum Hard

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Ceruleum Vent | plain |  | Plenary Indulgence | both | 0x2794 |
| Demi Ultima | big |  | Plenary Indulgence | both; checked: Console Games Wiki: "High raidwide damage" | 0x27B2 |

## Swallows Compass

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Mythmaker | plain |  | Plenary Indulgence | cactbot+both | 0x2BA3 0x2BA4 |
| Clout of the Tengu | plain |  | Plenary Indulgence | both | 0x2B95 |
| Mount Huaguo | plain |  | Plenary Indulgence | both | 0x2BAA 0x2D08 |
| Second Heaven | plain |  | Plenary Indulgence | both | 0x2BB1 |

## Burn

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Dissonance | big | 64 s | Plenary Indulgence | cactbot; checked: Console Games Wiki: arena-wide, "high damage" | 0x3192 |
| Aetherochemical Flame | big | 68 s | Plenary Indulgence | both; checked: Console Games Wiki: "High party-wide damage" | 0x2D73 |
| Rime Wreath | big | 9 s | Plenary Indulgence | both; checked: Console Games Wiki: "High party-wide damage" | 0x314B |

## Saint Mociannes Arboretum Hard

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Tectonics | plain |  | Plenary Indulgence | both | 0x312C |
| Corrupture | plain |  | Plenary Indulgence | bossmod | 0x338D 0x33A0 |

## Ghimlyt Dark

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Ceruleum Vent | plain |  | Plenary Indulgence | both | 0x3773 |
| Nitrospin | plain |  | Plenary Indulgence | both | 0x3455 |
| Artificial Plasma | plain |  | Plenary Indulgence | both | 0x3727 0x3728 |

## Susano

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Sheer Force | plain |  | Plenary Indulgence | bossmod | 0x2021 |
| Ame-No-Murakumo | plain |  | Plenary Indulgence | both | 0x2022 |
| Ukehi | plain |  | Plenary Indulgence | both | 0x2026 |

## Lakshmi

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Jagadishwari | plain |  | Plenary Indulgence | both | 0x2342 |
| Stotram | plain |  | Plenary Indulgence | both | 0x2483 0x249E |

## Shinryu

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Hellfire | plain |  | Plenary Indulgence | bossmod | 0x1F8C |
| Judgment Bolt | plain |  | Plenary Indulgence | bossmod | 0x1F8D |
| Diamond Dust | plain |  | Plenary Indulgence | bossmod | 0x1F8E |
| Earthen Fury | plain |  | Plenary Indulgence | bossmod | 0x1F8F |
| Protostar | plain |  | Plenary Indulgence | both | 0x1F95 |
| Meteor Impact | plain |  | Plenary Indulgence | both | 0x1F96 |
| Dark Matter | plain |  | Plenary Indulgence | both | 0x1F98 |
| Ice Storm | plain |  | Plenary Indulgence | both | 0x1FA2 |

## Tsukuyomi

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Dance of the Dead | big |  | Plenary Indulgence | cactbot+manual+both; checked: Console Games Wiki: "heavy raid-wide damage" | 0x2BFD 0x2D1F 0x2E79 |
| Reprimand | plain |  | Plenary Indulgence | both | 0x2BE2 |
| To Ashes | plain |  | Plenary Indulgence | bossmod | 0x2BEB |
| Nightbloom | plain |  | Plenary Indulgence | both | 0x2BEE 0x2CB0 |
| Antitwilight | plain | 118 s | Plenary Indulgence | both | 0x2BF8 |

## Yojimbo

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Metta-giri | plain |  | Plenary Indulgence | both | 0x3828 |
| Ame-no-Murakumo | plain |  | Plenary Indulgence | both | 0x383D |
| Zanma Zanmai | HP to 1 |  | Plenary Indulgence (everyone drops to 1 HP: heal after) | both; checked: Console Games Wiki: "Drops all players to 1 HP" | 0x3844 |

## Rathalos

No raidwides known.

## Byakko

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Fell Swoop | big | 136 s | Plenary Indulgence | cactbot; checked: Console Games Wiki: a "big raidwide" after the free-fall landing | 0x2A4D |
| Storm Pulse | plain | 18 s | Plenary Indulgence | both | 0x2A2F |
| The Roar of Thunder | big | 101 s | Plenary Indulgence | both; checked: Console Games Wiki: "tremendous damage", less the lower Hakutei's HP | 0x2A4B |

## Suzaku

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Ashes To Ashes? | plain |  | Plenary Indulgence | both | 0x321F |
| Screams of the Damned | plain |  | Plenary Indulgence | both | 0x3221 |
| Scarlet Fever | plain |  | Plenary Indulgence | both | 0x322C |
| Southron Star | plain |  | Plenary Indulgence | both | 0x3234 |

## Seiryu

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Fifth Element | plain |  | Plenary Indulgence | both | 0x37FE |
| Dragon's Wake | plain |  | Plenary Indulgence | both | 0x3800 |

## Susano

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Ame-no-Murakumo | big | 59 s | Plenary Indulgence | cactbot+manual; checked: Console Games Wiki: "extreme unavoidable damage to the party" | 0x2032 0x21C7 |
| Ukehi | 2 hits | 62 s | Plenary Indulgence | both | 0x2036 |

## Lakshmi

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Stotram | big, bleed/DoT | 46 s | Plenary Indulgence (then Asylum for the DoT) | cactbot; checked: Console Games Wiki: "High unavoidable party-wide damage", stronger version "inflicts Bleeding" | 0x2147 |
| Divine Denial | plain | 69 s | Plenary Indulgence | both | 0x2149 |

## Shinryu

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Tidal Wave | big | 79 s | Plenary Indulgence | cactbot+manual+both; checked: Console Games Wiki: "high damage and major directional knockback ... to all players" | 0x25F9 0x25DA 0x264E |
| Hellfire | big, bleed/DoT | 85 s | Plenary Indulgence (then Asylum for the DoT) | cactbot+bossmod; checked: Console Games Wiki: "extreme Fire Damage to all players", Burns for 20 s | 0x25FA 0x25DB |
| Diamond Dust | big |  | Plenary Indulgence | cactbot+bossmod; checked: Console Games Wiki: "high damage to all players" | 0x25FC 0x25DD |
| Judgment Bolt | big | 85 s | Plenary Indulgence | manual+both; checked: Console Games Wiki: "high Lightning Damage to all players" | 0x25FB 0x25DC |
| Earthen Fury | big | 23 s | Plenary Indulgence | manual+both; checked: Console Games Wiki: "high unavoidable party-wide damage" | 0x25FD 0x25DE |
| Protostar | big |  | Plenary Indulgence | manual+both; checked: Console Games Wiki: "dealing high damage to all players" | 0x25FF 0x25E4 |
| Dark Matter | plain |  | Plenary Indulgence | both | 0x25E7 |
| Ice Storm | plain | 14 s | Plenary Indulgence | both | 0x25F1 0x2722 |
| Tail Spit | plain |  | Plenary Indulgence | bossmod | 0x2616 |
| Judgment Bolt Enrage | plain |  | Plenary Indulgence | bossmod | 0x2718 |
| Hellfire Enrage | plain |  | Plenary Indulgence | bossmod | 0x2719 |

## Tsukuyomi

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Dispersivity | big | 6 s | Plenary Indulgence | cactbot; checked: Console Games Wiki: every 6 s, "repeatedly cast ... dealing high damage to the entire party" | 0x2BCC |
| Antitwilight/Perilune | plain | 16 s | Plenary Indulgence | cactbot+both | 0x2BD7 0x2BD8 |
| Reprimand | plain | 14 s | Plenary Indulgence | both | 0x2BBA |
| Nightbloom | big |  | Plenary Indulgence | both; checked: Console Games Wiki: "dealing high damage to all players" | 0x2BC7 0x2CAF |
| Dance of the Dead | big |  | Plenary Indulgence | both; checked: Console Games Wiki: "heavy unavoidable party-wide damage" | 0x2CD0 |

## Rathalos

No raidwides known.

## Byakko

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Storm Pulse | plain | 38 s | Plenary Indulgence | cactbot | 0x27DC |
| Fell Swoop | big | 76 s | Plenary Indulgence | cactbot | 0x27FB |
| Vacuum Blade | big |  | Plenary Indulgence | manual; checked: Console Games Wiki: "high unavoidable party-wide damage" | 0x27EA |

## Suzaku

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Screams of the Damned | plain |  | Plenary Indulgence | cactbot | 0x32D2 |
| Southron Star | plain |  | Plenary Indulgence | cactbot | 0x32DF |

## Seiryu

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Karmic Curse | plain |  | Plenary Indulgence | bossmod | 0x37D3 |
| Fifth Element | plain |  | Plenary Indulgence | both | 0x37C3 |
| Strength of Spirit | big |  | Plenary Indulgence | both; checked: Console Games Wiki: "Knockback + heavy damage and stun" | 0x37C9 |

