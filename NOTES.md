# NOTES – how BossMod Reborn is put together (and our plan)

Written in Phase 0 against upstream commit `30dea8f` (2026-12-04).

## Repo layout

| Path | What it is |
|---|---|
| `BossModReborn.sln` | Solution: two projects. |
| `BossMod/BossModReborn.csproj` | The plugin. ~4,000 `.cs` files, 3,100 of them boss modules. |
| `BossMod.SourceGen/` | Roslyn source generator. At build time it finds every boss module, zone module, rotation module, action definition and `ConfigNode` and writes the registries (`GeneratedRegistries.cs` is only the contract). New config classes are picked up automatically. |
| `manifest.json`, `BossMod/BossModReborn.json` | Dalamud plugin manifest (name, internal name, API level). |
| `Data/` | Screenshots for the repo page. |
| `LICENSE` | BSD 3-Clause, © Andrew Gilewsky (awgil). Must stay. |
| `THIRD_PARTY_NOTICES.md` | KamiToolKit (MIT) and RebornMaterial (LGPL-3, linked as a separate DLL). Must stay. |

## Build

- `dotnet build BossMod/BossModReborn.csproj -c Release` → `BossMod/bin/Release/`.
- Targets **.NET 10** (`net10.0-windows10.0.26100.0`), x64, **Dalamud API level 15**.
- Dalamud reference DLLs come from `%APPDATA%\XIVLauncher\addon\Hooks\dev\` on Windows, or `$DALAMUD_HOME` on Linux/macOS. With them, clean upstream build takes ~45 s with 0 warnings.
- `DalamudPackager` produces the dev-plugin manifest next to the DLL. A post-build step deletes everything from the output except the plugin DLL/JSON, `RebornMaterial.dll` and the preset JSONs.

## Startup

`BossMod/Framework/Plugin.cs` – `Plugin : IAsyncDalamudPlugin`.

1. Constructor: resolves game version, sets up FFXIVClientStructs, the DX11 arena renderer and `Service` (Dalamud services).
2. `LoadAsync`: loads config (`Service.Config.LoadFromFile`) and the autorotation preset DB.
3. `InitOnFrameworkThread`: builds everything: `WorldState`, `AIHints`, `BossModuleManager`, `ZoneModuleManager`, `AIHintsBuilder`, `MovementOverride`, `ActionManagerEx`, `WorldStateGameSync`, `RotationModuleManager`, `AIManager`, IPC, DTR bar, windows. Registers `/bmr`.
4. `DrawUI` (every frame): syncs world state from the game, updates boss/zone modules, builds `AIHints`, runs autorotation + AI, draws windows, then `ExecuteHints()` (targeting, jumping, interacting, fate sync, cancelling statuses, leaving duty).

**Config**: `Config/ConfigRoot.cs` holds one `ConfigNode` per class. Fields marked `[PropertyDisplay]` appear in the settings UI automatically. Saved as Dalamud's plugin config JSON (file name = internal name). `/bmr cfg <type> <field> <value>` edits from chat.

**Commands**: `/bmr` (settings, `d` debug, `r` replays, `ar` autorotation, `radar`, …) and `/bmrai` (AI mode, in `AI/AIManager.cs`).

**Settings UI**: `RebornUI/` (Material-style window, the default) plus the older `Config/ConfigUI.cs`.

## Where the radar and AoEs are drawn

- `BossModule/BossModuleMainWindow.cs` – the radar window. Calls `BossModule.Draw(...)`.
- `BossModule/BossModule.cs` `Draw` → `DrawArena`: for each active component, `DrawArenaBackground` (AoE zones), then the arena border, party, `DrawArenaForeground` (tethers, safe-spot markers, arrows), then enemies and the player.
- `BossModule/MiniArena.cs` – the drawing API (`ZoneCircle`, `ZoneCone`, `ZoneDonut`, `ZoneRect`, `AddLine`, `TextWorld`, …). Every call draws both the 2D radar and, when "Project radar into 3D world" is on, the same thing on the ground in the game world (via `Framework/Dx11ArenaRenderer.cs`, `Framework/Camera.cs` and `Framework/WorldOverlayNode.cs`).
- `BossModule/AOEShapes.cs` – shape types (`AOEShapeCircle`, `Cone`, `Donut`, `Rect`, `Cross`, …). Each has `Check(pos, origin, rot)`, `Draw(arena, origin, rot, color)` and `Distance(...)`.

## Where AoE timing lives

- `Components/GenericAOEs.cs` – `AOEInstance` has `Activation` (a `DateTime`: when the AoE resolves). Almost every AoE mechanic is a subclass (`SimpleAOEs`, `ChasingAOEs`, `Exaflare`, `ConcentricAOEs`, …) that returns its live `AOEInstance`s from `ActiveAOEs(slot, actor)`.
- `GenericAOEs.DrawArenaBackground` is the single place where these are drawn: `c.Shape.Draw(Arena, c.Origin, c.Rotation, c.Color)`. **This is our hook for Phase 3.**
- `Activation` is usually the cast finish time (`Module.CastFinishAt(spell)`) or a scripted delay. Some modules leave it `default` (no timing) – those need a fallback colour.
- `GenericAOEs.AddAIHints` hands every risky AoE to `AIHints.AddForbiddenZone(shapeDistance, activation)`. So `AIHints.ForbiddenZones` is a complete, timed list of "don't stand here" shapes for the current frame, across all components. **This is our input for Phase 4.** (Some non-AoE components also add forbidden zones, e.g. stack/spread positioning.)
- Components that draw shapes themselves without `GenericAOEs` (some older/special mechanics) won't get time colouring; they keep their module-chosen colour.

## Where hint text comes from

- `BossComponent.AddHints(slot, actor, TextHints)` – per-player text plus a "risk" flag (e.g. `"GTFO from aoe!"`, `"Stack!"`, `"Spread!"`). `AddGlobalHints` – raid-wide text (e.g. `"Raidwide"`, `"Tankbuster"`). `AddMovementHints` – arrows.
- `BossModule.Draw` gathers them and draws them under the radar or in `BossModuleHintsWindow` (separate hints window).
- The state machine (`BossModule/StateMachine*.cs`) has named states with timers ("Knockback", "Raidwide"…), shown as "mechanic timers".
- Typed components we can use for callouts: `Components/StackSpread.cs` (stack/spread), `Knockback.cs`, `Gaze.cs` (look away), `Towers.cs`, `GenericAOEs` (am I standing in one?), `Hints.cs` (cast hints like raidwides).

## Everything that is automation

| Area | What it does |
|---|---|
| `AI/` | AI mode: follows party members, dodges, targets and attacks on its own. `/bmrai`. |
| `Autorotation/` | Rotation engine, presets, plans, `Standard/` rotations for every job (akechi, kage, veyn, xan), `MiscAI/` (auto-target, follow, normal movement), `Utility/` (auto-use defensives). |
| `ActionQueue/` | Action definitions per job (also used to *read* cooldowns and action names – partly needed). |
| `ActionTweaks/` | Auto auto-attack, auto-dismount, cancel cast, out-of-combat actions, smart rotation (auto-turn), animation-lock tweak, manual queueing. |
| `Framework/ActionManagerEx.cs` | Hooks the game's action manager: executes queued actions, faces directions, toggles autos, dismounts. Also *observes* actions and cooldowns (needed by world state). |
| `Framework/MovementOverride.cs` | Hooks player movement input to move the character. |
| `Framework/Plugin.cs` `ExecuteHints` | Sets target/focus target, jumps, interacts with objects, cancels statuses, cancels casts, leaves duty, fate-syncs. |
| `Framework/IPCProvider.cs` | IPC so other plugins can drive BMR (AI on/off, presets, movement, …). |
| `Framework/RSR.cs` | Talks to Rotation Solver Reborn. |
| `Framework/MultiboxManager.cs`, `MultiboxUnlock.cs` | Multibox support. |
| `Framework/DTRProvider.cs` | Server-bar entries for AI/autorotation. |
| `QuestBattle/` | Auto-plays solo quest battles (moves and uses actions). |
| `Modules/**` | A few files are AI-only: `*AIExperiment.cs`, `FRUAI.cs`, `Ex3TitanAI.cs`, `Global/DeepDungeon/AutoClear.cs`, `Quantum/.../AutoPotion.cs`. Many modules also call `hints.ActionsToExecute.Push(...)` from `AddAIHints` (e.g. auto-use knockback immunity, potions) – harmless once nothing executes the queue. |
| `BossModuleConfig.AllowAutomaticActions` | Lets modules use actions. |

`AIHints` itself is **not** automation – it's the data structure ("don't stand here", "this is the safe spot"). It also carries action requests that only matter if an executor runs. We keep `AIHints` and drop every executor.

## Plan for phases 1–6

General rule: new code lives in `BossMod/Fork/` (namespace `BossMod.Fork`). Edits to upstream files are tiny and marked `// FORK:`. Every touched/deleted upstream file goes into `FORK.md`.

### Phase 1 – identity
- Name **"BossMod Calls"**, internal name / assembly `BossModCalls`, command **`/bmc`**. Its own config file and config folder come for free from the internal name.
- Touch: `BossModReborn.csproj` (AssemblyName, packager names), both manifests, `Plugin.cs` (name, command), `Service.WindowSystem` name, cleanup target.
- Build, write dev-plugin set-up instructions into `PROGRESS.md`.

### Phase 2 – strip automation (two layers)
1. **Hard guarantee at the root**: our own `Plugin.cs` never creates the AI manager, rotation manager, movement override, IPC, RSR or multibox, and has no `ExecuteHints`. `ActionManagerEx` keeps only the hooks that *observe* actions; the detours that execute, queue, turn or dismount are removed.
2. **Delete whole folders** that become dead: `AI/`, `QuestBattle/`, `ActionTweaks/` (except what observation needs), most of `Autorotation/`, AI-only module files, IPC/RSR/multibox/DTR, automation debug pages and settings tabs. Fix the remaining references with small `// FORK:` edits.
- Touch: `Framework/Plugin.cs`, `Framework/ActionManagerEx.cs`, `Framework/WorldStateGameSync.cs`, `RebornUI/*`, `Config/ConfigUI.cs`, `Debug/MainDebugWindow.cs`, and module files the compiler complains about.

### Phase 3 – time-coloured AoEs
- `Fork/AoeTiming/AoeTimeColors.cs` + `ForkConfig` (thresholds, colours, smooth fade, flash).
- One `// FORK:` line in `Components/GenericAOEs.cs` `DrawArenaBackground`: if the module didn't pick a colour, use `AoeTimeColors.For(activation, now)`. No timing → default AoE colour (listed in FORK.md).
- Unit tests for the colour function.

### Phase 4 – safe ground + arrow
- `Fork/SafeGround/` – samples a grid around the player inside the arena bounds against `AIHints.ForbiddenZones`, grouped into "waves" by activation time. Safe now = outside every zone in wave 1; best = outside waves 1–3. Draws green squares (dim/bright) under everything and an arrow from the player to the nearest bright cell.
- Hook: one `// FORK:` call in `BossModule.DrawArena` after the background, so it shows on the radar and in the 3D world.
- Toggles for green, bright green and arrow. Unit tests for the grid/wave logic.

### Phase 5 – callouts
- `Fork/Callouts/` – reads the active module's components each frame (stack/spread, knockback, gaze, towers, "you're in an AoE", raidwide/tankbuster casts) plus hint text keywords, turns them into short commands ("GET OUT", "STACK", "SPREAD", "LOOK AWAY", "KNOCKBACK"), and draws them big in the middle of the screen with ImGui's foreground draw list.
- Four colours: **red** = move / get out, **green** = stack / pile in, **yellow** = spread, **purple** = look away / special.
- Voice: research TTS under Wine first (results in PROGRESS.md), then add an off-by-default voice option.

### Phase 6 – practice mode
- `/bmc practice [1-4|stop]`. A `PracticeModule` (a real `BossModule` subclass, anchored on the player) so it goes through exactly the same drawing, colouring, safe-ground and callout code. Fake `GenericAOEs` components spawn scripted waves around the player; a "HIT!" marker flashes if the player is inside a shape when it resolves.
- Upstream already has `Debug/FakeAoeTest.cs` – checked for ideas.
