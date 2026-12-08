# Endwalker raidwides and White Mage cooldowns

Made by `tools/report-raidwides.js Endwalker` from the fight data the plugin uses (`BossMod/Fork/Logic/RaidwideProfileTable.g.cs`).
Sources: Cactbot timelines and triggers, BossMod's own raidwide components, and hand checks against the Console Games Wiki
(`tools/raidwide-overrides.json`, built by `tools/make-raidwide-overrides.js`).

"Skill" is what the suggestion line shows at level 90 with every cooldown ready. When the first choice is on cooldown it falls back:
multi-hit Liturgy, Temperance, Asylum, Plenary; bleed Asylum, Temperance, Plenary (big with a bleed: Temperance, Asylum, Plenary);
single hit Temperance, Plenary, Liturgy; everyone to 1 HP: Plenary, Temperance, Asylum.
"Next big" is the seconds until the next big or multi-hit raidwide in that fight, when a timeline gives it (shortest seen).
Totals: 28 fights, 98 raidwide attacks (17 big, 6 multi-hit, 15 with a bleed or DoT, 4 that drop everyone to 1 HP), 25 checked by hand.

## The Tower of Zot

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Samsara | plain |  | Temperance | both | 0x62B9 |

## The Tower of Babil

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Thermal Suppression | plain |  | Temperance | both | 0x62FA |
| Mega Graviton | plain |  | Temperance | both | 0x6300 |
| Oblivion | plain |  | Temperance | both | 0x630F |

## Vanaspati

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Note of Despair | plain |  | Temperance | both | 0x6238 |
| Aether Spray | plain |  | Temperance | both | 0x623B 0x623C |
| Meaningless Destruction | plain |  | Temperance | both | 0x6241 |
| Cosmic Kiss | plain |  | Temperance | both | 0x6251 |
| Flames of Decay | plain |  | Temperance | both | 0x6252 |

## Ktisis Hyperboreia

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Frigid Stomp | plain |  | Temperance | both | 0x625D |
| Intimidation | plain |  | Temperance | both | 0x648D |
| Trismegistos | plain |  | Temperance | both | 0x651E |

## The Aitiascope

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Frustration | plain |  | Temperance | both | 0x6448 |
| Tartarean Impact | plain |  | Temperance | both | 0x6455 |
| Entr'acte | plain |  | Temperance | both | 0x6465 |

## The Dead Ends

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Miasmata | plain |  | Temperance | both | 0x653C |
| Eclipsing Exhaust | plain |  | Temperance | both | 0x654B |
| Decimation | plain |  | Temperance | both | 0x6550 |
| Warm Glow | plain |  | Temperance | both | 0x655E |

## Smileton

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Violent Discharge | plain |  | Temperance | cactbot | 0x6752 |
| Temper's Flare | plain |  | Temperance | both | 0x6743 |
| Circular Saw | plain |  | Temperance | both | 0x6745 |

## The Stigma Dreamscape

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Atomic Flame | plain |  | Temperance | both | 0x63B4 |
| Self Destruct Omega | plain |  | Temperance | bossmod | 0x642C |
| Self Destruct Dragon | plain |  | Temperance | bossmod | 0x642F |
| Mindhack | plain |  | Temperance | both | 0x6430 |
| Atomic Ray | bleed/DoT |  | Asylum | both | 0x6436 |

## Alzadaal's Legacy

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Big Wave | bleed/DoT |  | Asylum | both | 0x6F60 |
| Diffusion Ray | plain |  | Temperance | both | 0x6F1E |
| Billowing Bolts | plain |  | Temperance | both | 0x6F70 |

## The Fell Court of Troia

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Eye of Troia | plain |  | Temperance | both | 0x747A |
| Corruptor's Pitch | 8 hits |  | Liturgy of the Bell | both+bossmod+manual; checked: Console Games Wiki: "seven weak hits in a row, followed by a much stronger eighth hit" | 0x7625 0x7629 0x7627 0x7628 |
| Cursed Echo | bleed/DoT |  | Asylum | both | 0x7631 |

## Lapis Manalis

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Tsunami | big |  | Temperance | cactbot | 0x79A1 |
| Soul Nebula | plain |  | Temperance | cactbot | 0x7A9E |
| Winds of Winter | plain |  | Temperance | both | 0x8011 |
| Voidcleaver | plain |  | Temperance | both | 0x7986 |
| Stygian Deluge | plain |  | Temperance | both | 0x79A3 |

## The Aetherfont

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Body Slam | plain |  | Temperance | both | 0x8237 |
| Upsweep | plain |  | Temperance | both | 0x823A |
| Battle Cry | plain |  | Temperance | both | 0x8254 0x872D |
| Electric Eruption | plain |  | Temperance | both | 0x834F |
| Tidal Roar | plain |  | Temperance | both | 0x824C |

## The Lunar Subterrane

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Abyssal Outburst | plain |  | Temperance | both | 0x87DE |
| Sandblast | plain |  | Temperance | both | 0x87FD |
| Arcane Edge | plain |  | Temperance | both | 0x88C2 |
| Old Magic | plain |  | Temperance | both | 0x88C3 |
| Contrapasso | plain |  | Temperance | both | 0x8C41 |

## The Dark Inside (Zodiark)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Kokytos | HP to 1 |  | Plenary Indulgence (everyone drops to 1 HP: heal after) | both; checked: Console Games Wiki: "reduces everyone's HP to 1" | 0x6C27 0x6C5F |

## The Mothercrystal (Hydaelyn)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Exodus | big |  | Temperance | both; checked: Console Games Wiki: "Huge raid-wide AoE" | 0x65D2 |
| Radiant Halo | plain |  | Temperance | both | 0x65D0 |
| Heros's Radiance | plain |  | Temperance | both | 0x65D7 |
| Magos's Radiance | plain |  | Temperance | both | 0x65D8 |

## The Final Day (Endsinger)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Elegeia | plain |  | Temperance | both | 0x662C 0x6682 |
| Katastrophe | plain | 133 s | Temperance | both | 0x665B |
| Telos | plain |  | Temperance | both | 0x665E |
| Telomania | plain |  | Temperance | both | 0x665F |
| Ultimate Fate | big |  | Temperance | both; checked: Console Games Wiki: "Heavy raid-wide damage based on how far the Despair gauge filled" | 0x6B59 |

## Storm's Crown (Barbariccia)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Void Aero IV | plain | 51 s | Plenary Indulgence (big raidwide 51 s later: Temperance saved) | both | 0x75B6 |
| Catabasis | plain |  | Temperance | bossmod | 0x75BC |
| Knuckle Drum | big, 10 hits |  | Liturgy of the Bell | manual; checked: Console Games Wiki: hits several times, increasingly higher damage; BossMod: 10 hits | 0x75D4 0x75D5 |
| Curling Iron | big |  | Temperance | manual; checked: Console Games Wiki (Extreme): "massive raidwide damage" when the boss lands | 0x75E2 |

## Mount Ordeals (Rubicante)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Blazing Rapture | big, bleed/DoT |  | Temperance (then Asylum for the DoT) | both; checked: Console Games Wiki: unavoidable raidwide, Burns DoT on the party; Cactbot: big | 0x7CD2 |
| Ghastly Torch | bleed/DoT |  | Asylum | both; checked: Console Games Wiki: raidwide plus a stack of Burns (DoT) | 0x7CD4 |
| Inferno | plain |  | Temperance | both | 0x7CEA |

## The Voidcast Dais (Golbez)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Black Fang | plain |  | Temperance | bossmod | 0x8473 |
| Binding Cold | bleed/DoT | 36 s | Asylum | both | 0x84B2 |

## The Abyssal Fracture (Zeromus)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Abyssal Nox | HP to 1 |  | Plenary Indulgence (everyone drops to 1 HP: heal after) | both; checked: Console Games Wiki: "Reduces everyone to 1 HP" and Doom | 0x8AF7 |
| Big Bang | bleed/DoT |  | Asylum | both; checked: Console Games Wiki: raidwide, Big Bounce DoT | 0x8B03 |
| Big Crunch | bleed/DoT |  | Asylum | both; checked: Console Games Wiki: raidwide, Big Bounce DoT on everyone | 0x8B04 |
| Rend the Rift | plain | 17 s | Plenary Indulgence (big raidwide 17 s later: Temperance saved) | both | 0x8B19 |
| Nostalgia | big, 7 hits | 59 s | Liturgy of the Bell | both+manual; checked: Console Games Wiki: 4 + 2 + 1 raidwide hits, the last "deals more damage" | 0x8B1A 0x8B1C |

## The Gilded Araya (Asura)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Ephemerality | plain |  | Temperance | both | 0x8C96 |
| Lower Realm | plain |  | Temperance | both | 0x8CA1 |

## The Minstrel's Ballad: Zodiark's Fall

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Phobos | big, bleed/DoT |  | Temperance (then Asylum for the DoT) | cactbot; checked: Console Games Wiki: "heavy raidwide damage", strong Bleed | 0x67F0 |
| Kokytos | HP to 1 | 95 s | Plenary Indulgence (everyone drops to 1 HP: heal after) | cactbot; checked: Console Games Wiki: "all players will have their HP reduced to one" | 0x6C60 |
| Apomnemoneumata | big |  | Temperance | cactbot; checked: Console Games Wiki: "heavy damage" (the version that isn't the instant kill) | 0x6D7B |

## The Minstrel's Ballad: Hydaelyn's Call

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Halo | plain |  | Temperance | cactbot | 0x65A5 |
| Exodus | big | 15 s | Temperance | cactbot; checked: Console Games Wiki: Conviction "deals heavy raid-wide damage" | 0x65BB 0x662B 0x6B55 |
| Magos's Radiance/Mousa's Scorn? | plain |  | Temperance | cactbot | 0x65C0 0x65C2 |
| Heros's Radiance | plain |  | Temperance | cactbot | 0x65C1 |
| Radiant Halo | plain |  | Temperance | cactbot | 0x6B54 |

## The Minstrel's Ballad: Endsinger's Aria

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Elegeia Unforgotten | plain | 45 s | Plenary Indulgence (big raidwide 45 s later: Temperance saved) | cactbot | 0x6FF6 |
| Telos | big | 47 s | Temperance | cactbot | 0x702E |
| Telomania | 5 hits, bleed/DoT | 10 s | Liturgy of the Bell | cactbot+manual; checked: Console Games Wiki: 4 back-to-back raidwide hits and a final one with a bleed | 0x72C3 0x72C5 0x72C4 |

## Storm's Crown (Extreme)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Void Aero IV | plain | 24 s | Plenary Indulgence (big raidwide 24 s later: Temperance saved) | cactbot | 0x7570 |
| Knuckle Drum | big, 10 hits | 18 s | Liturgy of the Bell | cactbot+manual; checked: Console Games Wiki: "repeated heavy raidwide damage" | 0x7597 0x7598 0x7599 |
| Curling Iron | big | 16 s | Temperance | cactbot; checked: Console Games Wiki: "massive raidwide damage" | 0x75B2 0x75B3 |

## Mount Ordeals (Extreme)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Blazing Rapture | big, bleed/DoT |  | Temperance (then Asylum for the DoT) | cactbot; checked: Console Games Wiki: unavoidable raidwide, party gets Burns | 0x7D06 0x7D07 |
| Inferno | plain |  | Temperance | cactbot | 0x7D2C |
| Ghastly Torch | bleed/DoT |  | Asylum | both; checked: Console Games Wiki: raidwide with a stacking Burns DoT | 0x7D09 |

## The Voidcast Dais (Extreme)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Black Fang | big |  | Temperance | cactbot | 0x8471 |
| Binding Cold | bleed/DoT | 37 s | Asylum | cactbot | 0x84B3 |

## The Abyssal Fracture (Extreme)

| Attack | Kind | Next big | Skill | Source | IDs |
|---|---|---|---|---|---|
| Abyssal Nox | HP to 1 | 147 s | Plenary Indulgence (everyone drops to 1 HP: heal after) | cactbot; checked: Console Games Wiki: "Reduces everyone to 1 HP and inflicts Doom" | 0x8B3F |
| Big Bang | big, bleed/DoT |  | Temperance (then Asylum for the DoT) | cactbot; checked: Console Games Wiki: "deals high raidwide damage", Big Bounce DoT | 0x8B4C |
| Big Crunch | bleed/DoT |  | Asylum | cactbot; checked: Console Games Wiki: like Big Bang, Big Bounce DoT | 0x8B4D |
| Nostalgia | big, 7 hits | 92 s | Liturgy of the Bell | cactbot+manual; checked: Console Games Wiki: "Seven hits of raidwide damage" | 0x8B6B 0x8B6D |
| Rend the Rift | plain | 17 s | Plenary Indulgence (big raidwide 17 s later: Temperance saved) | cactbot | 0x8C0D |

