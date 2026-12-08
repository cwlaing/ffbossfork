# Updating from upstream BossMod Reborn

BossMod Calls is BossMod Reborn with automation removed and a few features added. Upstream adds new fight modules almost daily; this is how to pull them in.

Everything the fork changes is listed in `FORK.md`. New code lives in `BossMod/Fork/`. Every edit to an upstream file is marked `// FORK:` (or `<!-- FORK -->` in XML).

## 1. Fetch and look first

```powershell
cd <path to your clone>
git fetch upstream
git log --oneline main..upstream/main | Measure-Object -Line
git diff --stat main...upstream/main
```

Skim the stat for anything outside `BossMod/Modules/`. Module changes are almost always safe. Pay attention to:

- `BossMod/Framework/` (upstream's Plugin.cs and ActionManagerEx.cs are deleted here; our copies are `BossMod/Fork/Framework/`).
- `BossMod/BossModule/` (BossModule.cs, AIHints.cs, BossModuleManager.cs).
- `BossMod/Components/GenericAOEs.cs`.
- `BossMod.SourceGen/`.
- `BossMod/RebornUI/`.

## 2. Merge

Use a branch so `main` stays good if the merge goes wrong:

```powershell
git switch -c merge-upstream
git merge upstream/main
```

### Conflicts you will see

| Kind | What to do |
|---|---|
| **modify/delete**: upstream changed a file we deleted (AI/, Autorotation/Standard, ActionTweaks/, Debug/, deep dungeon AutoClear, farm modules, Framework/Plugin.cs, ...) | Keep our deletion: `git rm <file>`. If upstream changed `Framework/Plugin.cs` or `Framework/ActionManagerEx.cs`, read their diff (`git diff main...upstream/main -- <file>`) and copy anything non-automation (new services, new windows, startup order) into `BossMod/Fork/Framework/`. |
| **content** conflict on a `// FORK:` line | Take upstream's version of the surrounding code, then re-apply our one-line change. The `FORK.md` table says what each edit is for. |
| A **new** upstream file that uses deleted automation (AI, autorotation, ActionTweaks, `MovementOverride`, `UseAction`) | Delete it, or stub what it needs in `BossMod/Fork/Compat/RemovedAutomationStubs.cs`. Add it to `FORK.md`. |
| A **new module** that calls `UnmanagedRotation.UseAction` or similar inside a quest battle | Fine. Those queues are inert here and `ActionsToExecute` is cleared every frame. |

Then `git add -A` and `git commit`.

## 3. Build and test

```powershell
dotnet build BossMod/BossModReborn.csproj -c Release
```

```powershell
dotnet test Tests/BossModCalls.Tests
```

Typical build errors after a merge, and their fixes:

- **Missing type from a deleted automation folder.** Add an inert stub to `Fork/Compat/RemovedAutomationStubs.cs`, or delete the new file that needs it.
- **BMSG000/BMSG400 source-generator errors.** The generator expects `Autorotation/RotationModuleManager.cs`, `QuestBattle/QuestBattle.cs` and `UnmanagedRotation.cs` to exist. If upstream changed them, merge the change but keep them inert.
- **BMSG001 about `PracticeModule`.** The generator's skip line (`// FORK` in `BossMod.SourceGen/RegistryGenerator.Snapshots.cs`) got lost. Put it back.

Re-check that nothing new can act in the game:

```powershell
git grep -n -E "UseAction\(|ExecuteCommand|SetTarget|TargetSystem|Interact|LeaveDuty|ForcedMovement" -- BossMod ":!BossMod/Modules"
```

Every hit should be one of these:

- AIHints fields that modules fill but nothing here acts on (`ForcedMovement`, `InteractWithTarget`, `ShouldLeaveDuty`).
- Reads of game state (`WorldStateGameSync` reading the focus target and the misdirection angle, packet decoding for replays).
- The stubs.

A hit that *writes* to the game (calls a game function, sends a command, moves the character) is the thing to remove. As of the first fork version (December 2026) there are none.

## 4. Try it

1. Load `BossMod/bin/Release` as a dev plugin (see PROGRESS.md for setup).
2. Reload the dev plugin.
3. Run `/bmc practice 1`, then `2`, `3` and `4`.
4. Run `/bmc callout test`.

If all four drills look right, the fork features survived the merge.

Then finish the merge:

```powershell
git switch main
git merge merge-upstream
git branch -d merge-upstream
```

## 5. Update FORK.md

Record any new deletion, stub or `// FORK:` edit you made.

## Re-recording the voice clips

The clips in `BossMod/Fork/Voice/` were made on Windows with System.Speech ("Microsoft David", rate 2, 22 kHz 16-bit mono). To change the voice or wording, run this in Windows PowerShell 5.1 (not PowerShell 7):

```powershell
Add-Type -AssemblyName System.Speech
$s = New-Object System.Speech.Synthesis.SpeechSynthesizer; $s.Rate = 2   # $s.SelectVoice("Microsoft Zira Desktop") for a female voice
$fmt = New-Object System.Speech.AudioFormat.SpeechAudioFormatInfo(22050, [System.Speech.AudioFormat.AudioBitsPerSample]::Sixteen, [System.Speech.AudioFormat.AudioChannel]::Mono)
$s.SetOutputToWaveFile("BossMod\Fork\Voice\GetOut.wav", $fmt); $s.Speak("Get out"); $s.SetOutputToNull()
```

File names must match the `CalloutId` names in `Fork/Logic/CalloutLogic.cs`. Any 16-bit PCM wav works, including your own recordings.
