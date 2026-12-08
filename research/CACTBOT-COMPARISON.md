# Cactbot vs BossMod Calls: what each one warns about

Goal: read Cactbot's warnings for every fight and add what BossMod is missing. Order: Dawntrail dungeons first, then newest content to oldest.

## How it's done

- Cactbot is sparse-cloned into `research/cactbot/` (git-ignored, so not part of our repo). Its licence is Apache-2.0. We only read it to see *which* mechanics it warns about; no Cactbot text or code is copied. Our callout wording is our own.
- A script lists every Cactbot trigger (the ability/marker ID and what it says) and looks up the same ID in our fight modules: whether we know the ability, and which BossMod part handles it (raidwide, tankbuster, spread, stack, knockback, gaze, tower, bait).
- Then I checked by hand whether each of those turns into a big callout on screen.

Raw match lists: `research/dt-dungeons-raw.txt` (one line per Cactbot trigger).

## Dawntrail dungeons (11 dungeons with Cactbot files, 32 bosses, 225 triggers)

The Tender Valley and The Clyteum have no Cactbot file, so there's nothing to compare there.

### Result

Our fight modules already handle every raidwide, tankbuster, spread, stack, knockback, gaze and tower that Cactbot warns about in these dungeons. Often they use a different ability ID than Cactbot (Cactbot watches the boss's wind-up animation; BossMod watches the real hit), which is why a plain ID match looked worse than it is.

What was missing was on **our** side: how the overlay turned those into callouts.

| Problem | Example | Fixed |
|---|---|---|
| "GTFO from stack!" (you're in a stack you must avoid) shouted **STACK**. Same for "GTFO from spreads / other stacks / forbidden stacks". | Line stacks in Vanguard, Origenics, Alexandria, Meso Terminal, Mistwake | Any hint starting with "GTFO" is now GET OUT. |
| A baited AoE on you ("Bait away from raid!") shouted **GET OUT**, which sends you the wrong way. | Apollyon's Blade, Firearms, Antivirus X, Soldier S0, Valia Pira, Treno Catoblepas | New callout **AWAY FROM PARTY** (spread colour, own voice clip). It now fires as soon as the bait is on you, not only once you're already clipping someone. |
| Tankbusters were only called when they were on *you*. Cactbot calls them for everyone; for a healer that's the useful part. | Every tankbuster (20 in these dungeons) | New setting "Call tankbusters on other players too", default on. |

### Still different from Cactbot (by design, for now)

- **Direction words before the AoE appears.** Cactbot says things like "get behind", "go sides", "out then in", "go left" (about 25 of the 225 triggers). We draw the AoE, colour it by time, show green safe ground and an arrow, and shout GET OUT only if you're standing in it. Saying the direction too would need per-fight work; worth it only if the arrow isn't enough in practice.
- **Fight-specific tips.** "Absorb all orbs", "stretch tether", "kill adds", "cleanse X", "point laser away from rocks". When the BossMod module has a hint for these, it shows as free text (no voice). Some have no module hint; those would need module changes, one at a time.

## Rest of Dawntrail (trials, Extremes, normal raids, Savage, alliance, Unreal, Ultimate)

43 fights matched to a BossMod module. Raw list: `research/dt-other-gaps.txt`.

| Problem | Fights | Fixed |
|---|---|---|
| Timeline fights mark raidwides and tankbusters on the timeline, not with a component, so there was no RAIDWIDE/TANKBUSTER callout. | Most Savage, Extreme and Ultimate fights (e.g. R1S Bloody Scratch, R2S Call Me Honey, Valigarmanda Ex, Queen Eternal Ex, Zoraal Ja Ex, FRU) | The overlay now reads the fight timeline: RAIDWIDE / TANKBUSTER when the next one is within 6 s. Tankbusters follow the same "on other players too" setting. |
| Vamp Fatale (normal): the Hardcore tankbusters were set up as spreads, so only the tank got a callout. | R9N | Added a tankbuster component next to the spreads (`// FORK` lines in the module). |

Checked by hand and fine (different names, same mechanic): Byakko Unreal's "Highest Stakes" (towers in BossMod, Cactbot says stack), Doomtrain's Derailment Siege (stack in BossMod, Cactbot says towers).

Not compared:
- r7n, Arkveld (normal and Extreme) and Zelenia (normal) do have BossMod modules; Cactbot just has no triggers for them, so there was nothing to compare. Seiryu and Suzaku Unreal have no BossMod module; they get the fallback callouts below.
- The alliance raid "walk" files cover several bosses in one file, so the per-fight match is unreliable. The alliance bosses I could match have the usual components.

## Endwalker and older

Same check, per expansion. Raw lists: `research/ew-gaps.txt`, `research/05-shb-gaps.txt`, `research/04-sb-gaps.txt`, `research/03-hw-gaps.txt`, `research/02-arr-gaps.txt`.

| Expansion | Fights matched to a BossMod module | Flagged for a missing mechanic type | Cactbot fights with no BossMod module |
|---|---|---|---|
| Endwalker | 71 | 29 | 0 |
| Shadowbringers | 46 | 11 | 14 (most Eden Savage, three Unreals) |
| Stormblood | 53 | 9 | 9 (most Omega Savage) |
| Heavensward | 26 | 10 | 9 |
| A Realm Reborn | 1 | 0 | about 45 (BossMod has few ARR fights) |

Fixed for every fight at once:
- **Tank cleaves set up as baits.** Many fights (P3N, P4N, P8N, P12N, Endsinger, Zodiark...) make the tankbuster a "bait" on the tank, flagged as party damage, so healers got nothing. A bait that only lands on tanks now gives TANKBUSTER (same "on other players" setting).

Most of the other flags are BossMod handling a mechanic with a fight-specific piece of code instead of a standard component (towers in P8S and the criterion dungeons, line stacks in P2S, knockbacks in Zodiark). Those draw fine on the radar; they just don't produce a big callout. The fallback's "Always" mode below covers them if you want the extra calls.

## Fallback callouts: something for every fight Cactbot knows

`tools/gen-fallback-callouts.js` reads every Cactbot fight file and builds `BossMod/Fork/Callouts/FallbackCalloutTable.g.cs`: zone, ability or head-marker ID, and which of our callouts it means (raidwide, tankbuster, spread, stack, knockback, look away, tower, in, out, behind, front, sides). That's about 3,300 entries from 428 fight files. Only IDs and our own categories go in; no Cactbot wording.

In game, `FallbackCallouts` watches boss casts and head markers in the current zone and shows the matching callout with a countdown to the cast ending. Setting: Callouts → "Basic callouts for fights BossMod doesn't cover":
- **Only when no BossMod fight module is running** (default): fills in fights BossMod doesn't have, and trash.
- **Always:** also adds them on top of BossMod modules. That gives Cactbot-style early "behind / sides / in" calls, but may double up or briefly disagree with the module.
- **Off.**

Of the 80 Cactbot fights with no BossMod module, 59 now get fallback callouts. The other 21 have no usable Cactbot triggers either: they're timeline-only, or only warn about interrupts and adds.

Limits: no AoE drawing or safe ground for these, just text and sound. Head markers are assumed to go off about 5 s after they appear. Timeline-only Cactbot warnings are matched by ability name, so they only fire if the boss actually casts that ability with a cast bar.

To refresh after a Cactbot update:

```powershell
git -C "D:f14 bossforkBossModForkesearchcactbot" pull
```

```powershell
node "D:f14 bossforkBossModFork	oolsgen-fallback-callouts.js" "D:f14 bossforkBossModForkesearchcactbot" "D:f14 bossforkBossModForkBossModForkCalloutsFallbackCalloutTable.g.cs"
```
