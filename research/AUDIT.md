# Callout audit: Cactbot vs BossMod vs BossMod Calls (December 2026)

Goal: for every fight, check each mechanic Cactbot warns about and make sure BossMod Calls calls it too.

## How it was done

1. `tools/audit-callouts.js` reads every Cactbot trigger in `research/cactbot` (7,505 triggers in 428 fight files) and sorts each into what it asks you to do: raidwide, tankbuster, stack, spread, knockback, look away, tower, plus the smaller kinds (dodge, bait, tether, interrupt, adds, cleanse, info).
2. For each trigger it finds the same ability, head marker, status or tether ID in BossMod's fight modules, then the component that handles it. It also follows the fight timeline (raidwide/tankbuster marks), related ability names (wind-up vs real hit) and the trigger's ability name.
3. If the component already gives the matching callout, it's covered. If not, it's a gap.
4. Every Dawntrail gap, and every unexplained gap in older expansions (where BossMod has no handler at all), was then checked by hand against the module code.

Output: `research/audit/audit.json` (every trigger) and `research/audit/gaps.tsv` (everything not plainly covered, with a "filled by" column).

Rerun after updating Cactbot or BossMod:

```
node tools/audit-callouts.js research/cactbot BossMod research/audit
node tools/gen-fallback-callouts.js research/cactbot BossMod/Fork/Callouts/FallbackCalloutTable.g.cs research/audit/audit.json
```

## What changed because of it

- **Gap-fill calls.** The built-in callout list used to run only in fights with no BossMod module. Now every row the audit found BossMod's module misses (or calls differently) is marked `FillsGap` and also runs on top of the module. That's 340 rows. Duplicates are harmless: the overlay shows one callout at a time.
- **Calls on no-cast-bar abilities.** The built-in list can now react to a finished ability, with Cactbot's delay. Example: Alexandria's Holo Ark (a raidwide with no cast bar).
- **Safer reading of Cactbot.**
  - A trigger whose words change with fight state is used only when every possible wording is the same kind of call.
  - Gap-fill rows skip any trigger with its own condition (other than "on you"), and any that sometimes says nothing.
- **New call types from the list:** MOVE (puddles), STOP EVERYTHING, BREAK TETHER, INTERRUPT (only for tanks and ranged physical) and KILL ADDS (off by default).
- **Hand-added misses:** `MANUAL` in `tools/gen-fallback-callouts.js`.

## Totals

Major mechanics are raidwide, tankbuster, stack, spread, knockback, look away and tower.

| Expansion | Major mechanics | BossMod calls it | Filled by our list | No module, our list calls it | No module, nothing | Still not called |
|---|---|---|---|---|---|---|
| A Realm Reborn | 49 | 9 | 9 | 22 | 6 | 3 |
| Heavensward | 203 | 99 | 70 | 16 | 3 | 15 |
| Stormblood | 375 | 259 | 52 | 24 | 12 | 28 |
| Shadowbringers | 650 | 451 | 48 | 100 | 32 | 19 |
| Endwalker | 889 | 688 | 105 | 0 | 0 | 96 |
| Dawntrail | 713 | 584 | 40 | 11 | 4 | 74 |

"Still not called" is the honest upper bound. Most of it is one of these:

- A combined direction call ("left + stack", "intercards + spread") where BossMod draws the AoE and calls the stack or spread part on its own component.
- A status, tether or map-effect trigger that the audit can't match to an ID.
- A Cactbot call that depends on fight state.

The hand check below shows which of these matter.

## Dawntrail, fight by fight

### Real misses found and now fixed

| Fight | Mechanic | Was | Now |
|---|---|---|---|
| Alexandria, Eliminator | Holo Ark | no call (no cast bar) | RAIDWIDE 5 s after the wind-up |
| Origenics, Ambrose | Psychokinetic Charge | knockback not called | KNOCKBACK |
| Mistwake, Thundergust Griffin | High Volts | spread only for the marked player | SPREAD |
| Yuweyawata, Overseer Kanilokka | Necrohazard | drawn as an AoE only | RAIDWIDE |
| Underkeep, Valia Pira | Neutralize Front Lines | drawn only | SPREAD |
| Strayborough Deadwalk | Last Drop marker | not called | TANKBUSTER |
| Skydeep Cenote, Maulskull | Skullcrush knockback | drawn as a dodge | KNOCKBACK |
| Skydeep Cenote, Feather Ray | Nuisance Wave marker | not called | LOOK AWAY |
| Jeuno: First Walk, Prishe | Holy markers | not called | SPREAD |
| Windurst: Third Walk, Shantotto | Superior Stone | drawn only | RAIDWIDE |
| R3N | Barbarous Barrage | not called | KNOCKBACK |
| R5S | Let's Pose | not called (timeline text only) | RAIDWIDE |
| R7S | Glower Power | drawn only | SPREAD |
| R9N | huge tankbuster marker | not called | TANKBUSTER |
| R9S | Undead Deathmatch | not called | TAKE TOWER |
| R10S | Alley-oop Inferno markers | not called | SPREAD |
| R11N | Crown of Arcadia, Arcadion Avalanche | drawn only | RAIDWIDE, KNOCKBACK |
| R11S | Arcadion Avalanche | drawn only | KNOCKBACK |
| R3S | Barbarous Barrage (uptime knockback) | drawn only | KNOCKBACK |
| R4S | Fulminous Field follow-up | drawn only | SPREAD |
| Valigarmanda Ex | Crackling Cataclysm | drawn only | MOVE (bait puddles) |
| Zelenia Ex | Encircling Thorns | not called | STACK |
| Doomtrain | Battering Arms | not called | TAKE TOWER |
| Doomtrain Ex | Psychokinesis; Third Rail bait | not called | SPREAD; MOVE |
| Enuo | Lightless World | drawn only | RAIDWIDE |
| Windurst: Third Walk, Promathia | Infernal Deliverance puddles | drawn only | MOVE |
| Unreal Shinryu | Diamond Dust | RAIDWIDE | STACK (stack and don't move) |

### Checked by hand and already covered (the audit flag was wrong)

The audit flagged these, but BossMod calls them through a different ability than the one Cactbot watches:

- Cloud of Darkness (Chaotic): Third Art of Darkness. The stack and spread come from its own components.
- Necron Ex: Specter of Death spreads (The End's Embrace).
- Underkeep Soldier S0: Ordered Fire. The spread is Electric Excess.
- Vanguard: Rush. The spread is Electrosurge.
- Doomtrain Ex: car 2 tankbusters (Lightning Burst).
- Unreal Shinryu: tethers (STRETCH TETHER).
- Valigarmanda Ex: partner stacks (Charring Cataclysm).
- Queen Eternal Ex: Gravitational Empire towers. The tower component starts on that cast.
- Zoraal Ja Ex: Drum of Vollok partner stacks (stack component). The extra "knockback" word isn't said.
- DMU: Flood of Naught. This is a laser colour puzzle; the module has its own component.
- FRU: Memory's End is the enrage.

### Still not called (known)

- **Direction words and orders in Savage and Ultimate.**
  - Examples: R4S Electrope Edge and Sidewise Spark, R12S Twisted Vision and Slaughtershed, FRU Hallowed Wings, Queen Eternal Ex Legitimate Force side.
  - BossMod draws these and shows safe ground and the arrow. Cactbot's extra words ("left + stack") depend on fight state, which we don't track.
- **Valigarmanda Ex: "spread on elevated or ground tile"** after feathers and spheres. Cactbot's call depends on your debuff, so it isn't taken.
- **Status, tether and map-effect triggers.**
  - Examples: R2S poison towers, R4S ion cluster, Windurst Easterly/Westerly Winds knockback, Worqor Zormor tile knockbacks.
  - BossMod draws them; they don't get the matching word.
- **Add spawns** (Cactbot "add spawned" info). KILL: NAME covers the add BossMod prioritises; it's off by default.

## Older expansions: notable hand checks

- **P5S Toxic Crunch:** BossMod only counted it. Now TANKBUSTER (hand-added).
- **Titania Ex adds stack** is not called while the module runs. Cactbot skips players holding a bomb, and a blanket STACK would send them in wrongly.
- Already covered (audit flag was wrong):
  - Zodiark Ex Styx (stack component on the marker).
  - P11N Dike (single-target tankbuster).
  - Matoya's Relict Nixie (tankbuster bait).
  - Zurvan Broken Seal towers ("Soak the tower!" hint).
  - TOP Latent Defect (tower hints).
- O7S Load, O12S, TEA and Another Mount Rokkon / Another Sildihn Subterrane calls depend on fight state, so they're not taken.

## Limits

- This is a reading of code and data. No fight was replayed. Ability IDs can change with game patches.
- An ability ID shared by more than one fight in the same zone is matched by zone only.
- Cactbot itself has no file for The Tender Valley or The Clyteum, so those were not compared.
