# 11b-C handoff

## Result
Stage C of the 11b mega ticket is built and verified. Row F03 (the module must compile without the BroAudio package) is fixed for the module's own code. The checker found bug B1 (without BroAudio, the project's own scripts did not compile). The fix builder fixed it, and the re-checker closed it on library `main` 7ea75e3 (docs close 585f00d). Checker verdict PASS. 374 of 374 module EditMode tests pass. Lint on the changed files: 0 errors, 0 warnings. Nothing from this hand-off is committed.
Not done: the volume check (c9) cannot be done unattended, because the ticket text does not match the code (the trigger sets no volume). Also open: c14 (an Esc check that failed once, unclear), and the low rows F24 and F25. See "For stage E".

## Verification
- VERDICT: PASS (`VERIFY-1.md`). The checker's five passes: (1) F03 against the parent commit 5c3b607 (fails there, passes on HEAD); (2) scratch project without BroAudio, batch compile; (3) volume row judged (the trigger sets no volume); (4) Lab Play of Sample 01 with real queued Esc, Pause opened and closed; (5) Rally compile and owner files. Then code review (one finding, B1) and a re-check of every stale row on 7ea75e3 (re-checker, medium effort).
- Verified commit: library `main` 585f00d (code identical to 7ea75e3).
- Files: this folder: `BUILD-NOTES.md`, `CHECKS.md`, `PROGRESS.md`, `PROGRESS-CHECK.md`, `VERIFY-1.md`, `BUG-LIST.md`, `HANDOFF.md`. Code under `Modules/GameManagement/Runtime`, `Editor`, `Tests`.

## Checks run
`CHECKS.md` has 26 rows (builder rows c1 to c13, c1b, the fix builder's `-r2` rows, and c15 and c16 for the new Editor warning). Current results:

| Result | Count | Rows |
|---|---|---|
| PASS | 24 | c1, c2, c3, c4, c5, c6, c7, c8, c10, c11, c12, c13 (first runs, with RE-CHECK notes from the re-checker), c1-r2, c2-r2, c3-r2, c13-r2, c4-r2, c5-r2, c6-r2, c7-r2, c10-r2, c1b, c15, c16 |
| NOT POSSIBLE UNATTENDED | 1 | c9 (volume and sound by ear) |
| FAIL | 1 | c14 (Esc reopen, third and fourth press did nothing; not this ticket; the re-checker's 4 of 4 Esc cycles are in `VERIFY-1.md` and the c8 re-check note) |
| UNVERIFIED | 0 | none carries that label |

- Input: real queued Esc with the Game view focused (c8, c14, re-checker). All other rows are code calls, batch compiles, file reads or file-hash checks.
- Scratch project compile: the B1 steps were run again (c3-r2): `Assembly-CSharp.dll` is built and no GameManagement error appears. The two Settings test errors still appear (see "For stage E", N2).

## What changed
- Code, library `game-management-rework` and `main`:
  - `811be3c` (F03): `GameStateAudioTrigger.cs` moved with `git mv` (with its `.meta`, so its script GUID is unchanged) to `Runtime/Audio/BroAudio/`. New assembly `AbstractPixel.GameManagement.BroAudio`. `be4e0eb` merged into main.
  - `2c5b816` (B1 fix): the BroAudio assembly is skipped without the package (`defineConstraints: ABSTRACTPIXEL_BROAUDIO`); the `#if`/`#error` branch is gone; new Editor warning. `7ea75e3` merged into main.
  - `585f00d` (docs close, re-check): docs and checks only.
- Asmdefs changed (the list the ticket asked for):
  1. `Runtime/AbstractPixel.GameManagement.asmdef`: constraint, version define and BroAudio reference removed.
  2. `Runtime/Debugger/AbstractPixel.GameManagement.Debugger.asmdef`: constraint and version define removed.
  3. `Editor/AbstractPixel.GameManagement.Editor.asmdef`: constraint and version define removed.
  4. `Tests/AbstractPixel.GameManagement.Tests.asmdef`: constraint and version define removed (`UNITY_INCLUDE_TESTS` kept).
  5. New: `Runtime/Audio/BroAudio/AbstractPixel.GameManagement.BroAudio.asmdef` (references the main assembly and BroAudio; version define `com.ami.broaudio` to `ABSTRACTPIXEL_BROAUDIO`; constraint `ABSTRACTPIXEL_BROAUDIO`).
  No other GameManagement asmdef had the constraint (grep). Samples asmdefs never had it.
- Other files: `Runtime/AssemblyInfo.cs` gives `InternalsVisibleTo` to the BroAudio assembly, so the trigger can still use `StateLoopBook` and `ILoopHandle` (they stay in the main assembly). New Editor script `Editor/Audio/MissingBroAudioCheck.cs`. README line 7 reworded, plus a Troubleshooting section. Tests: `Tests/Audio/BroAudioAssemblyTests.cs` and `MissingBroAudioCheckTests.cs` (13 `F03_` tests).
- Developer-facing effect: without BroAudio, the module and the project's own scripts compile. The one BroAudio file is skipped. Opening a scene that holds the trigger shows one Editor warning that names `com.ami.broaudio` and its URL. Prefabs with the trigger are not scanned (they show Missing Script with no message).
- Assets: none.
- `FAILURE-SCENARIOS.md` row F03 (working tree, not yet committed) still reads `PARTLY FIXED`. It should read FIXED with the commit that closes it once the orchestrator commits.

## Repo and editor state
| Repo | Branch | HEAD | State |
|---|---|---|---|
| Library | main | 585f00d | Code = 7ea75e3. Uncommitted, not this hand-off's: `Wayfinder/ORCH-STATE.md` (M, orchestrator's), `Sessions/11a-code-read/FAILURE-SCENARIOS.md` (M, F03 row), many untracked `.meta` files and session folders. This folder: `BUILD-NOTES.md`, `PROGRESS.md`, `HANDOFF.md` and several `.meta` files are untracked; `BUG-LIST.md`, `CHECKS.md`, `PROGRESS-CHECK.md`, `VERIFY-1.md` are already tracked. Left alone. |
| Library | game-management-rework | 2c5b816 | Same code as main (B1 fix). Not pushed by the builders; the orchestrator pushes at close. |
| Lab | learn | fab1b7f | Library pointer modified (owner decision, not recorded whether to move it). `ProjectSettings.asset` M, line endings only. Owner prototype deletions in `Assets/GameManagementUIPrototype/Editor/`. Untracked `Assets/GameManagement/` and `.meta` (owner's, sha256 unchanged per CHECKS c6). Play stopped, compiled. |
| Rally | game-management-rework | de6ce5477 (Rally's own) | Library clone detached at 2c5b816, so the pointer shows modified. Owner files modified against Rally's commit: `MainMenu.unity`, `RallyGameStateCatalog.asset`, `TWOFOLD uncomplete DeSigN SDF.asset`, `Exo2-Black/Bold/Regular SDF.asset`. Bytes equal the owner backup (below). Untracked `AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs` (not this stage's). |

Backups (owner files, Rally): `ActiveProjects/_gm-backups/rally-11bB/` (`manifest.sha256` inside, all 7 files OK after the compile) and `_gm-backups/rally-11bC/` (copies taken during this stage, including `gm.prefab.copy`).
Scratch project (outside every repo, not committed, has its own large Library folder): `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\GmNoBroAudioTest`.

## Decisions made without you
- New folder `Runtime/Audio/BroAudio/` (not outside `Audio`), so `StateLoopBook` and `ILoopHandle` stay in the main assembly and their tests keep running without BroAudio.
- B1 fix: option 1 (constraint back, silent skip, `#error` removed). The orchestrator chose it because the owner was away.
- Added the Editor-only missing-package warning (`MissingBroAudioCheck.cs`). It is not in the ticket. It only scans scenes, and it only reads a scene file when the package is missing.
- The volume check (c9) was not run as written. The trigger sets no volume (grep: no GameManagement code calls `SetVolume`), so the checker judged the regression by code read and a Play run (c8). The ticket text is wrong on this point.
- Rally was checked out at the gmr commit (811be3c, then 2c5b816), not `main`, because `main` did not compile in Rally at that time (per 11b-B).

## Not done / not verified
| Item | Reason | Where carried |
|---|---|---|
| c9 volume and sound by ear | The trigger sets no volume; the Lab has no BroAudio library with a sound; the ticket's step does not match the code | "For stage E" |
| c14 Esc reopen (FAIL) | Third and fourth Esc did nothing in 3 runs; 4 of 4 in the re-check with focus. Unclear if a bug or the key script | "For stage E" |
| Prefabs holding the trigger | The Editor warning scans scenes only (checker's note) | Not carried; note for the owner |
| F24 and F25 (low) | Left OPEN by the ticket; not touched | "For stage E" |
| N2 Settings PlayMode test errors | Not GameManagement; blocks only the Settings test assembly | "For stage E" |
| Rally Play check | Not run (compile only) | Not carried; compile is PASS |
| UNVERIFIED APPENDED: 0 | No row in `CHECKS.md` has the UNVERIFIED label (checked). The NOT POSSIBLE row and the FAIL row are listed here instead | Not appended to any list |

## Traps found
- The trigger sets no volume. The ticket's "read the volume before and after" step cannot be done as written.
- The Settings module's PlayMode tests (`Modules/Settings/Tests/PlayMode/SettingsSaveTests.cs`) do not compile without BroAudio. Batch compiles end with "Scripts have compiler errors" until they are removed. In a temporary copy without them, the batch exits 0.
- A merge of an identical file changes its time. `wait_compile.sh` then says STALE even though nothing changed. Same trap as `Tools/TRAPS.md`.
- `git add -A -- <path>` fails when a path is the old name of an already staged rename. Leave the old path out.
- The `unity` CLI in Rally uses underscore names (`recompile`, `console`, `console_status`, `clear_console`). `unity command console` in Rally and in the Lab prints the whole buffer (30 KB). Pipe it or pass `--since`.
- Rally's Editor rewrites `GameManagment.prefab` on every compile. Restore it from the backup copy after each compile (`gm.prefab.copy` in `_gm-backups/rally-11bC/`).
- Queued keys need the Game view focused and held 40+ frames. The one Esc failure in c14 may have been lost focus (re-checker's view).

## For stage E
Pending from this stage. None of them can be done unattended. Each item says what it would take and which ticket should carry it. These are suggestions. The orchestrator and the owner decide.

1. **c9, volume and sound by ear (NOT POSSIBLE UNATTENDED).** The ticket asks to read the volume the trigger sets before and after Pause. The trigger sets none (grep). What it would take: install a BroAudio library with at least one sound in the Lab, open and close Pause by hand, and listen. Also rewrite the ticket's step to "the sound plays on open and stops on close". Carry to **11h** (owner walk), after the ticket text is fixed.
2. **c14 and note N1, Esc reopen (FAIL, unclear).** In Sample 01 Play, real Esc: the first press opened Pause, the second closed it, and the third and fourth did nothing (3 runs, with and without the trigger). The re-checker got 4 of 4 with the Game view focused. Same symptom as 11b-B note N5 (one-off). What it would take: a Play run with the Game view focused, 5 or more Esc cycles, and a log of each press. If it shows again, check `BackPressLedger` and the deferred toggle. Carry to **11d** (player walk, group e: pause with Esc).
3. **Note N2, Settings PlayMode test errors.** `SettingsSaveTests.cs` lines 75 and 124 (CS0246 `SettingsManager`, `BoolSetting`). The Settings runtime is skipped without BroAudio by a define constraint, but its test assembly is not. What it would take: give the Settings test assembly the same constraint (or a matching one). This is a change in the Settings module, not GameManagement, so the owner should confirm it. No ticket in the map names it. The nearest is **11c-stranger-test** (the no-BroAudio check); I did not read that ticket's text.
4. **F24, failed Development build leaves debugger assets in Preloaded Assets (low, OPEN).** `Editor/Debugger/DebuggerBuildSteps.cs` (cleanup runs only after a successful build). What it would take: run the cleanup on any build exit, and check a cancelled build. Carry to **11e** (versions and builds), the best fit; not verified.
5. **F25, overlay reads settings once (low, OPEN).** `Runtime/Debugger/DebuggerOverlay.cs`. A player where the settings load after `AfterSceneLoad` leaves the overlay without a toggle. What it would take: a player build with a late settings asset. Carry to **11d** (player walk: overlay still works), or 11e.
6. Also still open from earlier stages (from 11b-B and 11b-D): the mouse, gamepad and by-eye checks from 11b-B (k7, k6, dragging on the 100-state page) go to **11h**. Low rows F28 and F29 go to **11e**.

- Owner Rally font files are byte-equal to the backup in `ActiveProjects/_gm-backups/rally-11bB`. Keep them as they are unless the clone moves again.
- Ask the owner whether `Assets/GameManagement/` and the Lab's library pointer stay as they are (open from 11b-A).

## Next session
- Next stage: 11b-D (random tests), then stage E (leftovers). Read `Wayfinder/tickets/11b-D-random-tests.md` first, then the stage E ticket the orchestrator writes, with the items above.
- Do not redo: the 374 of 374 module suite; the Lab compile and the Rally compile (on the 2c5b816 code); the scratch-project compile (c3-r2); the Sample 01 Esc runs (c8 re-check); the owner-file hash checks (c6-r2). All hold until the next code change.
- Half set up: Rally's library clone is detached at 2c5b816. Rally was compiled on that code only. The 11b-B hand-off says `main` did not compile in Rally at 72825c7; `main` 585f00d was not compiled in Rally here. Keep Rally on the `game-management-rework` code until someone checks `main` in Rally. Back up the owner's Rally files before any clone move (`_gm-backups/rally-11bB` exists).
- Lab: Play stopped; the library pointer is modified; the owner's prototype deletions and `Assets/GameManagement/` belong to the owner. Leave them.
- Nothing from this hand-off is committed. The orchestrator commits this folder by path on library `main` (task ID first in the message).
