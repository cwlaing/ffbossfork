# BossMod Calls

A personal fork of [BossMod Reborn](https://github.com/FFXIV-CombatReborn/BossmodReborn) (itself based on [BossMod by awgil](https://github.com/awgil/ffxiv_bossmod)) for reading fights at a glance. **Not affiliated with or supported by the BossMod Reborn team**; please don't send them reports about this fork.

All automation is removed: no AI movement, no rotations, no auto-actions, no auto-targeting. It only watches the fight and shows you things.

## What it adds

- **AoEs coloured by time left:** faint grey outline when far off, then yellow, orange and red (with an optional flash) as they're about to go off.
- **Where to go:** green ground that's safe from the next wave, brighter green that stays safe for the next few waves, and an arrow to the nearest bright spot. Can be drawn on the floor.
- **Big callouts** in the middle of the screen, Cactbot style: GET OUT, GO BEHIND, GO TO SIDES, GET IN, STACK, SPREAD, AWAY FROM PARTY, LOOK AWAY, KNOCKBACK, TAKE TOWER, TANKBUSTER, RAIDWIDE, STOP EVERYTHING / DON'T MOVE / MOVE (with a countdown), GRAB / STRETCH / PASS / BREAK TETHER, HIDE, KITE, PROVOKE, PASS AGGRO, INTERRUPT, HEAL TO FULL, CLEANSE YOURSELF, ESUNA: NAME, KILL: NAME for adds that wipe the party, and KILL: ADD (off by default). RAIDWIDE is for healers and tanks by default.
- **Cooldown suggestions (White Mage):** a second line under the callout, with the skill icon: LITURGY OF THE BELL before multi-hit raidwides, TEMPERANCE / PLENARY INDULGENCE before big ones, AQUAVEIL ON NAME before a tankbuster, BENEDICTION when someone is about to die. Only skills that are ready. It knows which raidwides in dungeons and trials are big, multi-hit or leave a bleed (735+ action IDs from Cactbot timelines and BossMod modules), and saves Temperance and Liturgy when a bigger raidwide comes before they would be back. Every Dawntrail dungeon and trial (normal and Extreme) is checked by hand against the wiki: every other expansion back to A Realm Reborn too. See [research/RAIDWIDES-DAWNTRAIL.md](research/RAIDWIDES-DAWNTRAIL.md), [research/RAIDWIDES-ENDWALKER.md](research/RAIDWIDES-ENDWALKER.md), [research/RAIDWIDES-SHADOWBRINGERS.md](research/RAIDWIDES-SHADOWBRINGERS.md), [research/RAIDWIDES-STORMBLOOD.md](research/RAIDWIDES-STORMBLOOD.md), [research/RAIDWIDES-HEAVENSWARD.md](research/RAIDWIDES-HEAVENSWARD.md) and [research/RAIDWIDES-REALMREBORN.md](research/RAIDWIDES-REALMREBORN.md) for each attack and the skill it gets. Only skills your level has are suggested: below 52 (no Asylum yet) raidwides get no cooldown suggestion. Attacks that drop everyone to 1 HP (Kokytos, Abyssal Nox, Terror Unleashed, Zanma Zanmai) suggest PLENARY INDULGENCE for the heals after. Preview: `/bmc skill test`.
- **Callout list** (`/bmc calls`): every callout grouped like BossMod's config, with a tick box to turn it on or off, what it means and what to do, and its own colour, size, sound and volume.
- **Sounds:** a different alert sound per callout group, or spoken words. Works under Wine/Proton without a speech engine.
- **Next up:** an optional small line with the next mechanics from the fight timeline ("Raidwide 8s · Stack 14s").
- **Fights BossMod doesn't cover, and the calls it misses:** basic callouts from a built-in list of boss abilities, taken from Cactbot's trigger IDs. A per-fight audit (`research/AUDIT.md`) marks the mechanics BossMod's own modules don't call, and those rows also run on top of the module.
- **Practice drills:** `/bmc practice 1`–`6` spawns fake AoEs around you; drill 5 runs through every callout type while you stand still, with a label saying what's being tested.
- **Presets:** save your settings under a name and copy them to another machine.

Commands: `/bmc` (settings), `/bmc calls` (callout list), `/bmc help`.

## Install

In game, open `/xlsettings` → **Experimental** → **Custom Plugin Repositories**, add

```
https://raw.githubusercontent.com/cwlaing/ffbossfork/main/repo.json
```

tick it, save, then install **BossMod Calls** from `/xlplugins`. Disable BossMod Reborn while using it, or both will draw.

## Licences

BSD 3-Clause (see `LICENSE`, same as BossMod Reborn). Third-party notices, including Cactbot (Apache-2.0), are in `THIRD_PARTY_NOTICES.md`. Fork changes are listed in `FORK.md`.
