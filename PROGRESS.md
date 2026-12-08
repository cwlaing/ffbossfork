# PROGRESS

_Last updated: end of overnight session 1 (2026-12-07). All phases 0–6 are done. Nothing has been tested in game yet._

The repo is a fork of BossMod Reborn, on branch `main`, with one commit per step. `FORK.md` lists every change to upstream, and `UPDATING.md` explains how to pull in new upstream fights.

## 1. What got done

- **Phase 0: notes.** `NOTES.md` has the codebase map (startup, config, radar and AoE drawing, timing, hints, automation, build) and the plan.
- **Phase 1: own identity.**
  - The plugin is "BossMod Calls": `BossModCalls.dll`, internal name `BossModCalls`, command `/bmc`.
  - It keeps its own config, so it can't clash with BossMod Reborn.
  - The build gives 0 warnings and 0 errors.
- **Phase 2: no automation.** Removed:
  - AI, autorotation (including all job rotations), movement override and action tweaks.
  - Every path that uses actions, targets or interacts.
  - IPC, the debug window, deep-dungeon auto-clear, and the farm/quest automation.

  What's left only watches. Details are in `FORK.md`.
- **Phase 3: AoE colours by time left.**

  | Time left | Look |
  |---|---|
  | More than 6 s | Faint grey outline |
  | 4–6 s | Yellow |
  | 2–4 s | Orange |
  | Under 2 s | Red, with an optional flash |
  | Unknown | Olive |

  Thresholds, colours, smooth fade and flash are all in settings. Shown on the radar and on the floor.
- **Phase 4: safe ground.**
  - Green ground means safe from the next wave. Bright green means safe through the next 3 waves.
  - An arrow (radar and floor) points to the nearest bright spot, or to the module's own preferred spot when it gives one.
  - Module safe spots and markers are kept. Every piece has its own toggle.
- **Phase 5: big callouts.**
  - Big text in the middle of the screen: "GET OUT", "STACK", "SPREAD", "LOOK AWAY", "KNOCKBACK", "TAKE TOWER", "TANKBUSTER" and more, with a countdown underneath.
  - There are 4 colours by type:

    | Colour | Type |
    |---|---|
    | Red | Move |
    | Green | Stack |
    | Yellow | Spread |
    | Purple | Look away / special |

  - Size, position, colours and minimum display time are adjustable.
  - The text comes from BossMod Reborn's own fight data, not IINACT/ACT.
  - Optional voice, off by default, plays pre-recorded clips.
- **Phase 6: practice.**
  - `/bmc practice 1`–`4` and `/bmc practice stop`.
  - The drills run through exactly the same code as a real fight: a fake boss module whose AoEs are real BossMod Reborn AoEs.
  - A HIT! callout appears when a wave goes off on you. The status line and chat show waves and hits.
- **Tests:** 41 unit tests (colour timing, safe-ground grid, callout logic) in `Tests/BossModCalls.Tests`. All pass.
- **Callout audit (0.1.3.0):** every Cactbot trigger was checked against BossMod's modules, fight by fight (`research/AUDIT.md`). The misses now come from the built-in list on top of the module: 340 rows. Examples: Alexandria Holo Ark, Origenics Psychokinetic Charge, R5S Let's Pose, R9S towers, Doomtrain towers.
- **Docs:** `FORK.md`, `UPDATING.md`, `NOTES.md` and this file.

### Commands

| Command | What |
|---|---|
| `/bmc` | Settings ("AoE timing colours", "Safe ground", "Callouts" pages) |
| `/bmc practice 1` | Three overlapping circle waves |
| `/bmc practice 2` | Line + donut, then a cone sequence |
| `/bmc practice 3` | Full cover: step into the half that just went off |
| `/bmc practice 4` | Callouts only |
| `/bmc practice stop` | End a drill |
| `/bmc callout test` | One callout of each colour |
| `/bmc radar`, `/bmc r`, `/bmc resetcolors` | As in BossMod Reborn |

## 2. Decisions I made

- **Name:** "BossMod Calls", command `/bmc`. The repo is a fork of BossMod Reborn, on branch `main`, with remote `upstream` = BossmodReborn.
- **Replaced instead of edited:**
  - Upstream's `Plugin.cs` and `ActionManagerEx.cs` are replaced by our own copies in `Fork/`, so merges don't fight over dozens of lines.
  - Our `ActionManagerEx` only observes (it needs to know your casts and cooldowns for timers).
- **Inert leftovers:** a few autorotation and quest types still exist, empty, because BossMod Reborn's code generator and replay viewer need them. Nothing runs them. Quest-battle modules can still queue actions, but the queue is cleared every frame and nothing reads it.
- **Removed outright:**
  - Deep-dungeon auto-clear. It also held the trap radar, so that's gone. Deep-dungeon boss modules remain.
  - The debug window, which had buttons that use actions and teleport.
- **Module colours:**
  - Plain AoEs get the timer colours.
  - So do AoEs a module paints in its "danger / next" colour. The setting "Also recolour AoEs a module marked as 'next'" is on by default, so every AoE uses one scheme.
  - Other special colours (safe zones, highlights) are left alone.
- **Floor drawing on by default:** on first run, the fork turns on BossMod Reborn's "project radar into the 3D world" once, so colours and green ground show on the floor (better on a TV). You can turn it off; it won't be forced back.
- **Arrow fallback:** if nowhere is safe through the next 3 waves (full-cover patterns), the arrow points to the nearest spot that's safe for the next wave.
- **What triggers callouts:**
  - You're standing in an AoE that goes off within 6 s.
  - Stack, spread, gaze, knockback (skipped if you're immune) and towers.
  - Predicted tankbusters on you, and raidwides.
  - The module's "risk" hints, reworded.

  BossMod Reborn's generic "GTFO from aoe!" text is ignored, because the timed check does it better. Hints that can't be mapped are shown, shortened, in red, but not spoken.
- **Callout wording:** written by me in the Cactbot style. Cactbot is Apache-2.0, but I copied no text from it, so no notice is needed.
- **Voice:** pre-recorded clips, not live text-to-speech. Research summary:
  - **Windows SAPI under Wine:** needs Microsoft's speech engine installed into the Wine prefix (winetricks), and Wine bug reports show it breaking between versions.
  - **The usual Dalamud TTS plugin (TextToTalk):** its "System" voice is Windows-only. Linux players use a separate LinuxTTS plugin that needs espeak installed on the host.
  - **Native Linux speech (espeak-ng, speech-dispatcher):** can't be called from inside Wine without a bridge, and read-only Linux gaming distros and Flatpak sandboxes make that awkward.
  - **What I did:** recorded 16 short clips with Windows' own voice ("Microsoft David"). They're played with winmm `PlaySound`, an old, simple API that Wine implements on top of PulseAudio/PipeWire. Volume is applied in the plugin. Speed is fixed in the recording, so I removed the speed setting.
  - **Other options**, if the clips don't play under Wine:
    - Record your own wav files with the same names (instructions in `UPDATING.md`).
    - Install SAPI with winetricks into XIVLauncher's prefix. I'd need to add a SAPI path.
    - Use TextToTalk with a cloud voice. That needs an account; not done.
- **Practice mode:**
  - A real boss module ("fake boss" at your feet, arena radius 20) is added to the module manager and made active.
  - It refuses to start during a real fight.
  - A real fight that starts takes over the display as usual.
  - It needed one `// FORK` line in BossMod Reborn's code generator, so it isn't treated as a fight with game data. This is the same exemption the demo module gets.
- **Tests:** the test project isn't added to upstream's `.sln`, to keep merges clean. Run it on its own. It covers pure logic only, because Dalamud can't run outside the game.

- **Later addition:** callouts now beep by default, with a different sound per colour (Callouts → "Sound when a callout appears"; Spoken words is still there). The useless "Enrage in 9999s" timer and timers more than 30 s away are hidden.

## 3. Setting up a dev build

1. **Repo:** `origin` is https://github.com/cwlaing/ffbossfork. Keep the `upstream` remote; it's how updates come in.

2. **Dev plugin set-up** (one-time; normal users install from the custom repo URL in README.md instead).
   1. Build:

      ```powershell
      dotnet build BossModBossModReborn.csproj -c Release
      ```

      The output folder is `BossModinRelease`: `BossModCalls.dll`, `BossModCalls.json`, `RebornMaterial.dll`, `EmptyPresets.json` and the `Voice` folder.
   2. If the game runs on another machine, copy or sync that folder there (a sync tool, a network share or a USB stick).
   3. In game, open `/xlsettings` → **Experimental** → **Dev Plugin Locations**, add the folder and save. Under Wine, a Linux path like `/home/<user>/bmc` is written `Z:home<user>mc`.
   4. Open `/xlplugins` → **Dev Tools** → **Installed Dev Plugins**, and enable **BossMod Calls**.
   5. **Disable BossMod Reborn** in `/xlplugins`. Running both draws everything twice.
   6. BossMod Reborn settings aren't copied. Set the radar up again under `/bmc`.
   7. After each new build, reload the plugin: `/xlplugins` → Dev Tools → the reload button, or toggle it off and on.

   Note: the build uses the Dalamud libraries from XIVLauncher (`%APPDATA%XIVLauncheraddonHooksdev`). If the game's Dalamud gets a newer API version, update XIVLauncher on the build machine and rebuild.
3. **Things to judge in game:**
   - Whether the default text size (64) and position (30% from the top) suit your screen.
   - Whether the colours are readable.
   - Whether the voice is loud enough and plays at all under Wine.

## 4. In-game test checklist

Do these in game with BossMod Reborn disabled.

**Install and safety**
- [ ] BossMod Calls loads; `/bmc` opens settings with three new pages: AoE timing colours, Safe ground, Callouts.
- [ ] Settings show no AI, autorotation, presets, "allow automatic actions", quest-battle automation or dash options.
- [ ] Nothing ever moves you, uses an action, targets something or leaves a duty on its own (watch a whole dungeon).

**Practice (do these first; no party needed)**
- [ ] `/bmc practice 1`:
  - Circles appear as grey outlines, then turn yellow → orange → red, and flash just before they go off.
  - Green ground and bright green ground show; the arrow points to bright green.
  - Standing in a circle when it goes off shows red **HIT!**. Dodging every wave ends with "clean!" in chat.
- [ ] `/bmc practice 2`:
  - The line and donut are safe only near the middle, beside the line.
  - The cones then turn the same way each time.
- [ ] `/bmc practice 3`:
  - At first there's no bright green anywhere. The arrow points to the half that goes off second.
  - After the first half goes off, the arrow points into it.
- [ ] `/bmc practice 4`: every callout shows once, in the right colour, readable from the couch.
- [ ] `/bmc practice stop` ends a drill early and prints the score.
- [ ] Practice won't start during a real fight.

**Callouts**
- [ ] `/bmc callout test` shows GET OUT (red), STACK (green), SPREAD (yellow), LOOK AWAY (purple), one after another.
- [ ] Changing size and position in settings moves the text at once.
- [ ] Turn on "Speak callouts", then run `/bmc practice 4`. You should hear each callout. **Tell me whether it plays under Wine.**
- [ ] In a real fight: stack and spread markers, gazes, knockbacks and towers each get a callout a few seconds before they resolve.

**Real fights** (a normal dungeon, then a trial you know well)
- [ ] AoE colours follow the timing.
- [ ] Green ground and the arrow make sense, and don't lag the game. If they do, raise "Grid size (yalms)" in Safe ground settings to 1.5 or 2.
- [ ] Shapes appear on the floor in 3D (first-run default), not just on the radar.
- [ ] Module safe spots and arrows from BossMod Reborn itself still show.

- [ ] `/bmc callout test`: each of the four callouts makes a different sound, and you can hear it under Wine.
- [ ] In a dungeon boss without a timeline, the hints window no longer shows "Enrage in 9999s".

- [ ] A fight BossMod has no module for (e.g. an old ARR dungeon boss): basic callouts (RAIDWIDE, TANKBUSTER, SPREAD...) still show and beep.
- [ ] As a healer, a tank cleave in a normal raid (e.g. P8N Flameviper) shows TANKBUSTER.

- [ ] `/bmc practice 5`: stand still; every callout type shows with a label saying what's being tested (including GO BEHIND / GO TO SIDES / GET IN / GET OUT).
- [ ] `/bmc practice 6`: follow the calls; the direction words point the right way.
- [ ] Callouts: each type page: change one type's size/colour/sound and press Test.
- [ ] Presets: save one, change something, load it back; copy it and paste on the other machine.
- [ ] In a fight with a timeline (any trial), the "next up" line shows the next one or two mechanics.
- [ ] As WHM, a cleansable debuff on someone shows ESUNA: NAME.
- [ ] `/bmc practice 5`, steps 13-15: STOP EVERYTHING, DON'T MOVE and MOVE each say the words, count down from about 5 and tick at 3, 2, 1.
- [ ] Sphene (The Interphos): Authority's Hold shows STOP EVERYTHING with a countdown before it goes off.
- [ ] `/bmc calls`: the window opens; groups open and close; untick a callout and it stops showing; Test works; what-to-do text reads well.
- [ ] Origenics / Alexandria line stacks say STACK (or STACK ON YOU), not AWAY FROM PARTY.
- [ ] As a tank or Bard/Machinist/Dancer, an interruptible cast shows INTERRUPT.
- [ ] `/bmc practice 5`, steps 17-28: each new callout is said out loud.
- [ ] Alexandria, last boss: Holo Ark shows RAIDWIDE about 5 s before the hit (no cast bar).
- [ ] Origenics, last boss: Psychokinetic Charge shows KNOCKBACK.
- [ ] In a fight with a module, nothing doubles up badly (one callout at a time, no flicker between two calls).
- [ ] `/bmc skill test`: RAIDWIDE with the Liturgy of the Bell icon and name right under it, then TANKBUSTER with AQUAVEIL ON TANK.
- [ ] As WHM in The Interphos: LITURGY OF THE BELL before Royal Banishment (5 hits); plain raidwides suggest PLENARY INDULGENCE instead of TEMPERANCE when a big one is under 2 minutes away.
- [ ] As WHM in Worqor Lar Dor: ASYLUM before Skyruin (DoT), LITURGY OF THE BELL before Hail of Feathers and Tulidisaster.
- [ ] As WHM in The Windward Wilds: LITURGY OF THE BELL as Forged Fury starts casting (3 hits).
- [ ] As WHM in a real fight: suggestions appear about 6 s before raidwides/tankbusters, only for skills off cooldown, and go away when used.
- [ ] Alexandria adds phase: KILL: LIGHTNING GENERATOR x6 counts down as they die.
- [ ] As a DPS, RAIDWIDE no longer shows (setting "Call RAIDWIDE for").

## 5. Where to pick up next

- Run the checklist above and note anything wrong. Most likely to need tuning:
  - Callout wording and priorities: `Fork/Logic/CalloutLogic.cs` (the rule table and `BasePriority`).
  - Default sizes and colours: `Fork/ForkConfig.cs`.
- If voice doesn't play under Wine, try your own wav recordings first. Then decide between SAPI-through-winetricks and dropping voice.
- Pulling upstream follows `UPDATING.md`; push results to `origin`.
- Ideas I didn't build:
  - A callout history line (last 3 calls).
  - Per-fight callout overrides.
  - Practice drills for stack/spread and knockback (those need fake party members).
  - Using the bundled Dalamud font at a larger size instead of scaling the default font, which can look soft at very large sizes.
