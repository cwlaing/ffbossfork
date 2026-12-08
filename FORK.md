# FORK.md – every way we differ from upstream BossMod Reborn

Upstream: https://github.com/FFXIV-CombatReborn/BossmodReborn (remote `upstream`).
Our new code lives in `BossMod/Fork/` (namespace `BossMod` for the two replaced framework classes, `BossMod.Fork` for everything else).
Every edit inside an upstream file is marked with a `// FORK:` comment (or `<!-- FORK: -->` in XML).
To see the full list at any time: `git diff --stat upstream/main HEAD`.

## Rules we follow
1. New features go in `BossMod/Fork/`.
2. Upstream files we must replace wholesale are **deleted** and re-created under `Fork/` with the same class name (`Plugin`, `ActionManagerEx`). When upstream changes one of them, git reports a "modify/delete" conflict: that's our cue to read their change and port anything useful into our copy.
3. Small edits to upstream files get a `// FORK:` comment and a line in this file.
4. Upstream types that kept code still *reads*, but whose feature we deleted, get an inert stand-in in `Fork/Compat/RemovedAutomationStubs.cs` instead of editing every reader.

## Identity (Phase 1)
| File | Change |
|---|---|
| `BossMod/BossModReborn.csproj` | `AssemblyName` → `BossModCalls`; output cleanup keeps `BossModCalls.*` and `EmptyPresets.json`; preset JSONs replaced by `Fork/EmptyPresets.json`. The project file name and root namespace are unchanged on purpose (embedded resource names depend on it). |
| `BossMod/BossModReborn.json` → `BossMod/BossModCalls.json` | Renamed (manifest must match the assembly name). Name "BossMod Calls", internal name `BossModCalls`, no repo/icon URLs. |
| `manifest.json` | Same manifest changes. |
| `.github/workflows/*` | Deleted – the private repo must never try to build/publish to the Dalamud repo. |

Command is `/bmc`. Config file and folder are Dalamud's `pluginConfigs/BossModCalls.json` and `pluginConfigs/BossModCalls/`, so nothing is shared with BossMod Reborn.

## Automation removed (Phase 2)

### Deleted whole folders / files
| Path | What it was |
|---|---|
| `BossMod/AI/` | AI mode (`/bmrai`): follow, auto-dodge, auto-target. |
| `BossMod/ActionTweaks/` | Auto auto-attack, auto-dismount, cancel cast, smart facing, animation-lock and cooldown rewriting, manual action queue, out-of-combat auto actions, per-job dash settings. |
| `BossMod/Autorotation/Standard/`, `MiscAI/`, `Utility/` | Every job rotation, auto-target/follow/positional movement, auto defensives. |
| `BossMod/Autorotation/UIRotationWindow.cs`, `UIPresetEditor.cs`, `UIPresetDatabaseEditor.cs` | Autorotation windows and preset editor. |
| `BossMod/QuestBattle/<expansion>/` | Scripts that auto-play solo quest battles. |
| `BossMod/Framework/Plugin.cs` | Replaced by `Fork/Framework/Plugin.cs`. |
| `BossMod/Framework/ActionManagerEx.cs` | Replaced by observe-only `Fork/Framework/ActionManagerEx.cs`. |
| `BossMod/Framework/MovementOverride.cs` | Hooked movement input to move the character. |
| `BossMod/Framework/IPCProvider.cs` | Let other plugins drive BMR. |
| `BossMod/Framework/RSR.cs` | Rotation Solver Reborn integration. |
| `BossMod/Framework/MultiboxManager.cs`, `MultiboxUnlock.cs` | Multibox support. |
| `BossMod/Framework/DTRProvider.cs` | Server-bar AI/autorotation toggles. |
| `BossMod/Debug/` | Debug window – had buttons that use actions, teleport and interact with objects. |
| `BossMod/DefaultRotationPresets.json`, `RebornPresets.json` | Autorotation presets. |
| `Modules/Global/DeepDungeon/` + `*FloorModule.cs` (4 deep dungeons) | Deep dungeon auto-clear (auto-navigate, auto-open coffers, auto-pomander). Deep dungeon **boss** modules are kept. |
| `Modules/Shadowbringers/Foray/DuelFarm.cs`, `Modules/Stormblood/Foray/{EurekaFarm,Anemos,Pagos,Pyros,Hydatos}.cs` | Bozja/Zadnor/Eureka auto-farm zone modules. Foray **boss** modules are kept. |
| `Modules/Dawntrail/Savage/M02SHoneyBLovely/AI/`, `M04SWickedThunder/AI/` | AI experiments. |
| `Modules/Dawntrail/Ultimate/FRU/FRUAI.cs`, `Modules/RealmReborn/Extreme/Ex3Titan/Ex3TitanAI.cs`, `Modules/Dawntrail/Quantum/Q1FinalVerse/AutoPotion.cs` | AI-only components. |

### Kept on purpose (inert)
- `Autorotation/` core types (`RotationModule`, `RotationModuleManager`, `Preset`, `Plan`, `RotationDatabase`, …) and `QuestBattle/QuestBattle.cs`, `UnmanagedRotation.cs`: the source generator requires them and the replay viewer / cooldown planner read them. **Nothing creates a `RotationModuleManager`**, so no rotation ever runs.
- `ActionQueue/`: action definitions (names, cooldown groups) used all over the boss modules.
- `AIHints`: the "don't stand here / safe spot" data that modules produce. We use it for Phase 4. Its action requests are cleared every frame (see `BossModule.cs` below) and nothing reads its movement/target fields.
- A handful of solo-duty boss modules still contain `UseAction(...)` calls (e.g. `DeathUntoDawn/P2LunarOdin.cs`). Those only *queue a request* into `AIHints.ActionsToExecute`, which nothing executes.

### Edited upstream files
| File | Change |
|---|---|
| `BossModule/BossModule.cs` | Always clear `hints.ActionsToExecute` after modules add hints (upstream only did it when automation was off). |
| `Config/ConfigUI.cs` | Removed autorotation preset editor and tab (classic settings window, only used if the Material UI fails). |
| `RebornUI/MaterialUI.cs` | `Start(...)` no longer takes the rotation/AI managers; "Autorotation" and "Automovement" pop-out windows removed. |
| `RebornUI/Settings/SettingsWindow.cs` | Removed Action tweaks, AI, Autorotation and preset pages; added our pages (`ForkSettingsPages`); hides leftover automation nodes (`ForkSettingsFilter`). "Zone modules" moved to the boss-module section. |
| `RebornUI/Settings/SettingsLayout.cs` | Removed layouts for the automation pages and AI helpers; "Duty automation" page renamed "Zone modules" without quest automation fields; "Allow modules to automatically use actions" removed from the boss-module page. |
| `RebornUI/Settings/SettingsRenderer.cs` | One line: hides automation fields via `ForkSettingsFilter.Visible`. |
| `Replay/Visualization/ReplayDetailsWindow.cs` | Removed autorotation selector (window deleted). |
| `Modules/.../Quest/...` (8 files: `P1Furcas`, `P1TerminusIdolizer`, `P2TerminusLacerator`, `P1TelotekGamma`, `NyelbertsLament`, `P1GuidanceSystem`, `P2SapphireWeapon`, `EmissaryOfTheDawn`) | Removed the "AI quest partner" rotation class and its `ActivateOnEnter`. Radar/hints for these fights still work. |
| `Modules/Dawntrail/Variant/.../V12PariOfPlenty.cs` | Removed an unused `using` of the deleted rotation namespace. |
| `Modules/RealmReborn/Extreme/Ex3Titan/Ex3TitanStates.cs` | Removed activation of the deleted `Ex3TitanAI` component. |

### Stand-ins (`Fork/Compat/RemovedAutomationStubs.cs`)
`ActionTweaksConfig`, per-job `*Config` (PCT, SCH, WHM, RPR, DNC, GNB, WAR, DRG, PLD), `RotationSolverRebornModule`, `AI.AIConfig`, `AI.AIManager` (always null), `Autorotation.MiscAI.NormalMovement` (always null), `AutoDismountTweak`, `MovementOverride` (read-only: legacy-movement setting + forced-movement direction), `FakeAoeTest` (no-op), `Autorotation.Class*Utility.IDLimitBreak3` (limit break IDs). None have settings UI.

## Fork features (Phases 3–6)
### Phase 3 – AoE colours by time left
| File | Change |
|---|---|
| `Components/GenericAOEs.cs` | One line in `DrawArenaBackground`: draws through `Fork.AoeTimeColors.Draw` instead of `Shape.Draw`. |
| new `Fork/Logic/AoeColorLogic.cs` | Pure colour/stage logic (unit tested). |
| new `Fork/AoeTiming/AoeTimeColors.cs` | Reads settings, picks outline vs fill, keeps special module colours. |
| new `Fork/ForkConfig.cs` → `AoeTimingConfig` | Settings page "AoE timing colours". |

**Where the timer colours don't apply (falls back):**
- AoEs whose module gives no activation time (`Activation == default`) → "unknown timing" colour (same teal as upstream's AoE colour by default).
- AoEs a module paints in a *special* colour (safe zones, "go here" highlights, vulnerable, etc.) keep that colour. Plain AoE and "danger/next" colours are replaced (toggle: "Also recolour AoEs a module marked as next").
- Mechanics that draw their own shapes instead of going through `GenericAOEs` (some tethers, towers, knockback arrows, a few bespoke module drawings) are unchanged.

### Phase 4 – where to go
| File | Change |
|---|---|
| `BossModule/BossModule.cs` | Two lines in `DrawArena`: `Fork.SafeGroundOverlay.DrawBackground` (green ground, under the AoEs) and `DrawForeground` (arrow, before enemies/player are drawn). |
| new `Fork/Logic/SafeGridLogic.cs` | Pure grid + wave logic (unit tested). |
| new `Fork/SafeGround/SafeGroundOverlay.cs` | Builds danger zones from `AIHints.ForbiddenZones`, draws green/bright cells and the arrow, plus a filled world arrow. |
| new `Fork/ForkServices.cs` | Wires the live hints in; first-run default turns on "project radar into 3D world" once. |

Known limits: knockbacks, stack/spread markers and gazes have no ground shape, so they don't change the green ground (callouts cover them). Module "goal zones" (their preferred spots) decide the arrow target when present; otherwise the nearest bright cell. If no cell is safe through the next three waves, the arrow points at the nearest cell that is safe for the next wave.

## Phase 5: big callouts and voice

| File | What |
|---|---|
| new `Fork/Logic/CalloutLogic.cs` | Fixed callout vocabulary (`CalloutId`), the 4 colour kinds (Move red, Stack green, Spread yellow, Special purple), priorities, mapping of module hint text to short commands, and `CalloutTracker` (min display time, urgent callouts cut in). Unit tested. |
| new `Fork/Callouts/CalloutOverlay.cs` | Each frame reads the live module: standing in a forbidden zone going off within 6 s (GET OUT), StackSpread, Gaze, Knockback (unless immune), Towers, predicted tankbusters/raidwides, then the module's risk hint text. Draws the winner with ImGui's foreground draw list, black outline, countdown underneath. `Inject()` lets practice mode and `/bmc callout test` feed callouts through the same path. |
| new `Fork/Callouts/VoicePlayer.cs` | Plays `Voice/<CalloutId>.wav` with winmm `PlaySound` from memory; volume by scaling the samples. |
| new `Fork/Voice/*.wav` | 16 clips (22 kHz mono), rendered once on Windows with System.Speech (voice "Microsoft David", rate 2). To re-record, see UPDATING.md. |
| `BossModReborn.csproj` | `// FORK` line copying `Fork/Voice/*.wav` to `Voice/` in the output. |

No IINACT/ACT dependency: everything comes from BMR's own module state.

Why pre-recorded clips: SAPI under Wine needs a native speech engine installed in the prefix with winetricks, and is reported broken in several Wine versions. Native Linux speech (espeak-ng / speech-dispatcher) isn't reachable from inside Wine without a bridge, and SteamOS's read-only root plus the Flatpak sandbox make installing one awkward. PlaySound is old, simple and implemented by Wine on top of PulseAudio/PipeWire.

Cactbot (Apache-2.0) was used only as a style reference; the wording is our own short phrasing, no text copied.

## Phase 6: practice mode

`/bmc practice 1|2|3|4` starts a drill where you stand; `/bmc practice stop` ends it; `/bmc practice` lists them.

| # | Drill |
|---|---|
| 1 | Three overlapping circle waves, 2.5 s apart, two rounds (random positions). |
| 2 | Line through the middle plus a donut at once, then three 90° cones turning the same way. |
| 3 | Full cover: one half of the arena, then the other half 2 s later. Wait on one side, step into the half that just went off. Two rounds. |
| 4 | Callouts only: every callout type once, 3 s apart (voice too, if on). |

| File | What |
|---|---|
| new `Fork/Practice/PracticeModule.cs` | A real `BossModule` (circle arena, radius 20, centred on the player) with one never-ending state so it counts as an active fight. `PracticeAOEs` is a `GenericAOEs`, so drawing, time colours, green ground, the arrow, AI hints and GET OUT callouts all run through the same code as a real fight. When a wave goes off with the player inside, it shows HIT! (a callout) and counts it. |
| new `Fork/Practice/PracticeScenarios.cs` | The four timelines. |
| new `Fork/Practice/PracticeController.cs` | Start/stop, refuses during a real fight, small status line at the top of the screen, result in chat ("2 waves, clean!"). |
| `BossMod.SourceGen/RegistryGenerator.Snapshots.cs` | `// FORK` one condition: skip `BossMod.Fork.PracticeModule` in module registration, like upstream's DemoModule (it is created by hand and has no fight data). |

Nothing in practice touches the game: the waves exist only in the plugin. The fake boss uses SpawnIndex -99 like the demo module, so the manager never unloads it for distance; finishing marks it destroyed so the manager unloads it normally.
If "auto-record replays" is on, a drill starts a replay recording like any fight.


## Callout sounds and timer clean-up

| File | What |
|---|---|
| new `Fork/Logic/ChimeSynth.cs` | Synthesises a short alert sound per callout colour (three fast beeps = move, low rising = stack, high falling = spread, up-and-back = special, low buzz = hit). No sound files. Unit tested. |
| `Fork/ForkConfig.cs` | Callouts page: "Sound when a callout appears" (Off / Alert sound / Spoken words, default Alert sound) replaces the old voice on/off. Spoken words fall back to the alert sound when there's no clip (free-text callouts). Plus "hide the Enrage in 9999s placeholder and far-off mechanics" (default on, 30 s). |
| `Fork/Callouts/VoicePlayer.cs`, `CalloutOverlay.cs` | `PlayWav` for in-memory sounds; plays the alert or clip when a callout appears. |
| new `Fork/Logic/TimerFilter.cs` | Decides whether the mechanic timer line is worth showing. States of 1000 s or more are placeholders (`TrivialPhase` uses a 10000 s "Enrage"). |
| `BossModule/StateMachine.cs` | `// FORK` early return in `Draw()` when `ForkTimerLine.Show` says no. |

## Callout fixes from the Cactbot comparison

See `research/CACTBOT-COMPARISON.md`.

| File | What |
|---|---|
| `Fork/Logic/CalloutLogic.cs` | New `BaitAway` callout ("AWAY FROM PARTY", spread colour). Hint rules: "GTFO …" always means GET OUT (it used to say STACK/SPREAD for "GTFO from stack/spreads"); "bait away from raid" is BaitAway, not GET OUT. |
| `Fork/Callouts/CalloutOverlay.cs` | Reads `GenericBaitAway` directly: a bait on you gives AWAY FROM PARTY with a countdown. Tankbusters on other players are called too (setting). |
| `Fork/ForkConfig.cs` | "Call tankbusters on other players too", default on. |
| new `Fork/Voice/BaitAway.wav` | "Away from party", same voice as the others. |
| `Fork/Callouts/CalloutOverlay.cs` | Also reads the fight timeline (`StateHint.Raidwide` / `Tankbuster`) so timeline fights get RAIDWIDE / TANKBUSTER. |
| `Fork/Callouts/CalloutOverlay.cs`, new `Fork/Logic/MustKillAdds.cs` | KILL: NAME xN (on by default) for a hand-checked list of adds that wipe the party if they live. |
| `Fork/Callouts/CalloutOverlay.cs`, new `Fork/Logic/SkillAdvice.cs` | Job cooldown suggestions (White Mage): a second line under the big callout with the skill icon. Reads raidwides from the callout signals, tankbuster targets from `PredictedDamage`, readiness from `ActionDefinitions` and the client cooldowns. `/bmc skill test` previews it. RAIDWIDE is now only called for healers and tanks by default (setting). |
| new `Fork/Logic/RaidwideProfile.cs`, generated `Fork/Logic/RaidwideProfileTable.g.cs`, `tools/gen-raidwide-profiles.js` | Fight data for the suggestions: for each raidwide action ID in dungeons and trials, whether it is big, leaves a bleed, how many hits, and seconds until the next big or multi-hit raidwide. Built from Cactbot timelines and trigger IDs (IDs only), plus the IDs of BossMod's own `Components.Raidwide*` in dungeon, trial and extreme modules, plus hand-checked corrections in `tools/raidwide-overrides.json` (made by `tools/make-raidwide-overrides.js`). Reports: `research/audit/raidwides.tsv` (timeline), `research/audit/raidwides-by-id.tsv`, and `research/RAIDWIDES-<EXPANSION>.md` (`tools/report-raidwides.js <Expansion>`: every Dawntrail fight, attack and White Mage pick). A big raidwide that also leaves a bleed gets Temperance before Asylum. The overlay matches hostile casts against it; a known raidwide cast with no other warning also gets a suggestion. |
| `Modules/Dawntrail/Raid/M09NVampFatale/*` | `// FORK`: `HardcoreTankbuster` component (the Hardcore circles are tankbusters; upstream only had them as spreads). On upstream merges, keep it unless upstream fixes this itself. |
| `Fork/Callouts/CalloutOverlay.cs` | Baits that only land on tanks count as tankbusters (many tank cleaves are set up as baits flagged as party damage). |
| new `Fork/Callouts/FallbackCallouts.cs` | Callouts from boss casts, finished abilities (with a delay) and head markers, by zone. Used for fights with no BossMod module, and for gap-fill rows (`FillsGap`) on top of a module. |
| new `Fork/Logic/FallbackCalloutEntry.cs` | The table row type (kept in Logic so the tests can load the table). |
| new `Fork/Callouts/FallbackCalloutTable.g.cs` | Generated by `tools/gen-fallback-callouts.js` from Cactbot's trigger IDs (Apache-2.0, https://github.com/OverlayPlugin/cactbot). IDs and our own categories only. |
| new `tools/gen-fallback-callouts.js` | The generator. Pass `research/audit/audit.json` as the third argument to mark gap-fill rows; hand-checked rows are in its `MANUAL` list. |
| new `tools/audit-callouts.js`, `research/AUDIT.md`, `research/audit/` | Per-fight audit of Cactbot triggers against BossMod's modules, with results and the commands to rerun it. |
| `Fork/ForkConfig.cs`, `Fork/ForkServices.cs` | "Extra callouts from a built-in list" (Off / fights without a module plus known gaps / always), wiring. |

## Directions, next up, Esuna, per-type styles, presets, drills 5-6, public release

| File | What |
|---|---|
| new `Fork/Logic/DirectionLogic.cs` | GO BEHIND / GO FRONT / GO TO SIDES / GET IN / GET OUT from where the nearest bright-green spot is compared to the boss. Replaces plain GET OUT when you're standing in something (setting). Unit tested. |
| new `Fork/Logic/NextUpLogic.cs` | Formats the "next up" line from the fight timeline (setting, count, window, size, position, colour). |
| `Fork/Callouts/CalloutOverlay.cs` | Directions, next-up line, ESUNA: NAME for cleansable debuffs (healers and Bard; uses upstream `Utils.StatusIsRemovable`), per-type show/sound/volume/size/colour. |
| new `Fork/Callouts/CalloutStyles.cs` | Settings page "Callouts: each type", a table with a Test button per type. |
| new `Fork/Presets.cs` | Settings page "Presets": save/load/delete named presets (JSON files in the config folder or a folder you choose), copy/paste a preset as one line of text. `/bmc preset list|save|load <name>`. |
| new `Fork/Practice/PracticeMechanics.cs` | Fake spreads, stacks, baits, gazes, knockbacks, towers, raidwides and tankbusters built on the real component types. |
| `Fork/Practice/*` | Drill 5 runs through every callout type with an on-screen caption; drill 6 is "follow the calls" with random boss cleaves. |
| new `Fork/Voice/Esuna.wav` | Same voice as the others. |
| new `.github/workflows/release.yml`, `repo.json` | Release build: push a tag like `1.0.1.0` and GitHub builds the plugin, publishes `latest.zip` and bumps `repo.json`, which Dalamud reads as a custom plugin repository. |
| `README.md`, `BossMod/BossModCalls.json`, `THIRD_PARTY_NOTICES.md` | Public-facing description, clearly marked as an unofficial fork; Cactbot attribution. |

## STOP EVERYTHING / DON'T MOVE / MOVE

| File | What |
|---|---|
| new `Fork/Logic/StayMoveLogic.cs` | Reads upstream's `Components.StayMove` state for you (pyretic, acceleration bombs, freezing, Sphene's Authority's Hold and ~50 other fights). Warns a few seconds early (setting, default 6 s) with a countdown, stays up while the debuff is active, ticks at 3-2-1 (setting). Unit tested. |
| `Fork/Logic/CalloutLogic.cs` | New ids StopEverything and DontMove (MOVE already existed); priority just under GET OUT; hint text "Stop everything!", "Don't move!", "Move!" from other components maps onto them. |
| `Fork/Callouts/CalloutOverlay.cs` | Reads StayMove as typed data (its own hint text is skipped so it isn't called twice); countdown ticks. |
| `Fork/Logic/ChimeSynth.cs` | New Tick sound. |
| `Fork/Practice/*` | Drill 5 now has 16 steps, including all three. |
| new `Fork/Voice/StopEverything.wav`, `DontMove.wav` | Same voice as the others. |

## Tethers, tank swaps, interrupts, Doom, kill adds, hide, kite; callout list window; line-stack fix

| File | What |
|---|---|
| `Fork/Logic/CalloutLogic.cs` | New callouts GRAB / STRETCH / PASS / BREAK TETHER, INTERRUPT, PROVOKE, PASS AGGRO, HEAL TO FULL, CLEANSE YOURSELF, KILL ADDS, HIDE, KITE, mapped from module hint text. "share damage" counts as STACK; "pyretic"/"freezing" text as STOP/MOVE. Checked against every hint text in the modules so existing mappings didn't get worse. |
| `Fork/Callouts/CalloutOverlay.cs` | INTERRUPT from the AI hints (enemy flagged ShouldBeInterrupted and casting something interruptible), only for tanks and physical ranged. KILL: NAME for an add the module ranks above the boss, unless you're already targeting it. Line stacks (GenericBaitStack, a GenericBaitAway subclass) now say STACK ON YOU / STACK instead of AWAY FROM PARTY. |
| new `Fork/Logic/CalloutCatalog.cs` | Every callout with its group, what it means, what to do, and whether it's on by default (KILL ADDS is off). Unit tested: every CalloutId is listed and every spoken one has a clip. |
| new `Fork/Callouts/CalloutListWindow.cs` | `/bmc calls` window (also on the "Callouts: each type" settings page, which it replaces): groups you can open and close, tick box per callout, search, all on/off, reset, and per callout its description, sound, volume, size, colour and a Test button. |
| `Fork/Practice/PracticeScenarios.cs` | Drill 5 has 28 steps, covering the new callouts. |
| new `Fork/Voice/*.wav` | 12 new clips in the same voice. |
