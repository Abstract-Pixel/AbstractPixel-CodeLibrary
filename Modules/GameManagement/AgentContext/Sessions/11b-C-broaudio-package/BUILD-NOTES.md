# Build notes, 11b-C (F03: the module works without BroAudio)

## Built
- New assembly `AbstractPixel.GameManagement.BroAudio` in `Runtime/Audio/BroAudio/` (asmdef, `versionDefines` com.ami.broaudio to `ABSTRACTPIXEL_BROAUDIO`, no define constraint).
- `GameStateAudioTrigger.cs` moved there with `git mv` and its `.meta` (script GUID unchanged, so scenes and prefabs keep the component). (Fixed after the checker found B1: see "B1 fix" below; the `#if`/`#error` branch is gone.)
- `ILoopHandle` and `StateLoopBook` stay in the main assembly (no BroAudio use). `Runtime/AssemblyInfo.cs` got `InternalsVisibleTo("AbstractPixel.GameManagement.BroAudio")` so the trigger still sees them.
- `ABSTRACTPIXEL_BROAUDIO` define constraint and version define removed from the 4 old asmdefs; the `"BroAudio"` reference removed from the runtime asmdef.
- Tests: `Tests/Audio/BroAudioAssemblyTests.cs` and `MissingBroAudioCheckTests.cs`, 13 `F03_` cases. The first 8 failed first; after B1 the 2 changed cases failed first.
- FAILURE-SCENARIOS.md row F03 reads `FIXED 811be3c`.

## Asmdefs changed (the list the hand-off needs)
1. `Runtime/AbstractPixel.GameManagement.asmdef` (constraint, version define and BroAudio reference removed)
2. `Runtime/Debugger/AbstractPixel.GameManagement.Debugger.asmdef` (constraint and version define removed)
3. `Editor/AbstractPixel.GameManagement.Editor.asmdef` (constraint and version define removed)
4. `Tests/AbstractPixel.GameManagement.Tests.asmdef` (constraint and version define removed; `UNITY_INCLUDE_TESTS` kept)
5. New: `Runtime/Audio/BroAudio/AbstractPixel.GameManagement.BroAudio.asmdef`
No other GameManagement asmdef had the constraint (grep). The Samples asmdefs never had it. Other modules (BroAudioTimeline, SceneTransitionSystem, Rumble) keep their own constraints; not this ticket.

## Commits (library)
- `game-management-rework`: 811be3c. `main`: be4e0eb (merge, no fast-forward). Not pushed (the orchestrator pushes at close).
- Not committed by me: this session folder and the FAILURE-SCENARIOS.md row edit (docs, on main; the orchestrator commits by path).
- Scratch project (outside every repo, never committed): `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\GmNoBroAudioTest` (Lab manifest minus BroAudio, library `file:` path to the Lab's copy). Compile it again with: `Unity.exe -batchmode -nographics -quit -projectPath <that folder> -logFile <log>`, then search the log for `CS1029`.

## My one check
- Tests 369 of 369. Scratch compile: the one GameManagement error is the `#error` naming BroAudio. Lab and Rally (6.3) compile clean. Play with the trigger from the new assembly: Play, Pause open, Pause close with no errors. Details in CHECKS.md.

## Known gaps
- Volume check cannot be done as written: the trigger sets no volume (see CHECKS c9). Sound was not listened to.
- Scratch project log also holds 2 errors from the Settings module (`Settings/Tests/PlayMode/SettingsSaveTests.cs`, `SettingsManager` and `BoolSetting` not found). Not GameManagement, not BroAudio; cause not looked into (Settings PlayMode test assembly, maybe its own define). Because of them the scratch project never reaches a clean state; the checker can look at whether this is old.
- F24 and F25 stay OPEN (low). F24 (build step) and F25 (overlay setup): sent to ticket 11e (leftovers) or the owner walk 11h; the hand-off lists them.
- Rally 6.3 compile: 393 warnings project-wide, none printed for GameManagement (not diffed against a before count).

## B1 fix (fix builder)
- The checker found that the new assembly had no define constraint, so without BroAudio its `#error` stopped `Assembly-CSharp` (the project's own scripts) from compiling.
- Fix (owner's orchestrator picked option 1): `defineConstraints: ["ABSTRACTPIXEL_BROAUDIO"]` back in the BroAudio asmdef; `#if`/`#else`/`#error` deleted from `GameStateAudioTrigger.cs`; README line 7 reworded and a Troubleshooting section added.
- Added `Editor/Audio/MissingBroAudioCheck.cs`: with no BroAudio, opening a scene that holds the trigger script GUID logs one warning that names `com.ami.broaudio` and its URL. Cheap and keeps the compile requirement: it only runs in the Editor and reads the scene file only when the package is missing.
- Not covered by that warning: prefabs and binary-format scenes. A prefab with the trigger shows Missing Script with no library message.
- Commits: gmr 2c5b816, main merge 7ea75e3 (not pushed). Rows: the `-r2` rows, c15 and c16 in CHECKS.md. Scratch compile now builds `Assembly-CSharp.dll`.
- The two old Settings test errors (N2) still make the batch end with "Scripts have compiler errors"; with them removed from a temporary copy the batch exits 0.

## Decisions made without you
- New folder `Runtime/Audio/BroAudio/` (not a folder outside `Audio`), so `StateLoopBook` and `ILoopHandle` stay in the main assembly and tests keep covering them without BroAudio.
- Rally checked out at the gmr commit 811be3c, not main (main does not compile in Rally, as the 11b-B hand-off says).

## Repo and editor state
```
== LAB  learn  fab1b7f   M LocalPackages/AbstractPixelLibrary (pointer, owner decision); M ProjectSettings/ProjectSettings.asset (line endings); ?? Assets/GameManagement/ (owner's); owner prototype deletions
== LIB  main  7ea75e3 (after the B1 fix)    M FAILURE-SCENARIOS.md (F03 row, for the orchestrator to commit); M ORCH-STATE.md (orchestrator's); ?? Sessions/11b-C-broaudio-package/ (this folder)
== RALLY  game-management-rework  de6ce5477   owner files modified (equal to _gm-backups/rally-11bB); ?? BuildOneLevelPlayer.cs (not this stage's); pointer modified
== RALLY LIB  (detached)  2c5b816 (B1 fix; code equal to main 7ea75e3)   M DebuggerOverlayPanel.asmdef asset (Unity 6.3 rewrite, left); untracked docs folders (old)
```
Lab Editor: Play stopped, compiled. Rally Editor: compiled, prefab restored. Scratch project has its own Library folder (large) and stays on disk.

## Traps found
- The `unity` CLI in Rally takes underscore names (`recompile`, `console`, `console_status`, `clear_console`); `unity command console` in Rally prints the whole buffer (30 KB).
- `unity command console get` in the Lab prints the whole buffer; pipe it through a filter or pass `--since`.
- A merge of an identical file changes its time, so `wait_compile.sh lab <assembly>` says STALE although nothing changed.
- `git add -A -- <path>` fails when a path is the old name of an already staged rename; leave the old path out.
