# 28: Scene system + Save System on Unity 6.7 LTS

Owner request 2026-12-10. Same bar as ticket 27, for `Modules/SceneManagment`, `Modules/SceneTransitionSystem` and `Modules/SaveSystem`.

## Do
1. Use a 6.7 LTS project (`../SettingsStrangerTest` or `../GmStrangerTest`, fast-forward its library clone first; never the Lab's Unity 7 Editor). If the scene system needs its settings asset, set it up through the module's own setup, in a throwaway copy if it changes project files.
2. List every console warning and compile warning from these modules on 6000.7.0f1 (and obsolete-API notes, `UAC*` analyzers).
3. **Fix each warning for real.** Move to the new API. No `#pragma warning disable`, no `[Obsolete]` suppress, no `NoWarn`. Only if the real fix breaks the system: leave it, and write why in the ticket table.
4. New API must keep 6.3 compiling: guard with `#if UNITY_6000_7_OR_NEWER` and keep a working 6.3 branch.
5. Look for 6.7 changes these modules should adopt (scene loading, `EntityId` instead of instance IDs, `Object.FindObjectsByType` etc.). Port where the old way is deprecated.
6. The 11 Save sample-guard failures (URP parts in Save samples): fix by removing URP parts from the samples (library samples must be graphics-free).
7. Run Scene + Save EditMode and PlayMode tests, then use the samples in Play with real input (keyboard + gamepad): scene load, transitions, save/load.
8. Code: readable, one type per file, ~400 lines, zero new warnings (`CODING_STANDARDS.md`).

9. **BUILD (owner request 2026-12-10, via orchestrator):** after the Editor checks, a real Windows build of the test project, **NOT a Development Build** (owner change 2026-12-10: Development Build unticked everywhere). It must include library `efb3f569` (ValueTypeSO `using UnityEditor` inside `#if UNITY_EDITOR`); say in the BUILD rows that the build compiled with it. List every build warning word for word with its file, or say none. Check the `*_Data/Managed` folder: no Samples and no Editor assemblies. Write exactly what was run; anything not run is NOT VERIFIED with steps, never PASS. Do not touch Rally. Library samples are Editor-only, so add a small test scene in the test project's own `Assets` (not the library) that uses the runtime API: load scenes with a transition, save, quit, relaunch, load, check the data came back. Read `Player.log` for errors and warnings. Stills from inside the build with `ScreenCapture.CaptureScreenshot` (no Windows capture). One BUILD row per system in the table, PASS/FAIL with the log lines.

## Table (builder fills)
| Warning / change | File | Fix | Proof |
|---|---|---|---|
| Compile warnings from Scene, Transitions, Save on 6000.7.0f1 | all 40 assemblies of the three modules (GmStrangerTest) | **None to fix**: a clean compile (`CleanBuildCache`) shows 0 warnings from these modules. The only 7 compile warnings are UAC0009 in Game Management (ticket 27's follow-up) | Console dump + Bee `tundra.log.json`: 7 x UAC0009, all `GameManagement/Runtime` |
| Obsolete APIs (`FindObjectsByType` sort mode, instance IDs) | Relocation, SaveSystem editor | Already ported behind `UNITY_6000_7_OR_NEWER` (tickets 04, 27). No `GetInstanceID`/`InstanceIDToObject`/`FindObjectsOfType` left | grep, 0 compile warnings |
| Save samples carry URP parts (10 guard failures) | Save samples 01 to 08 scenes, `Goblin.prefab` | Removed `UniversalAdditionalCameraData` x6, `UniversalAdditionalLightData` x4; URP `Lit.mat` x4 -> library Sample Default material; removed 4 stray `EmptyPrefab` objects (missing prefab, a save component each, test leftovers). YAML edit, no Unity re-save, so 6.3 opens them as before | `LibrarySamplesReferenceOnlyTheLibraryTests`: 192 of 193 pass on 6.7 (was 182) |
| 11th guard failure (Settings Menu sample) | test project only | Not a library fault: the 6.7 Editor re-saved the clone's copy of the scene and added URP parts + TMP churn. Library file is clean; clone copy restored with `git checkout` | committed file has 0 URP guids |
| Toolbar picker button on 6.7 | `SceneManagement/Editor/ScenePicker/ScenePickerToolbarHint.cs` (+ 2 empty Unity 7 placeholders deleted in `ScenePickerPopup.cs`, `ScenePickerToolbar.cs`) | 3 guards `UNITY_7000_0_OR_NEWER` -> `UNITY_6000_7_OR_NEWER` (`MainToolbar.OpenMainToolbarPicker` exists on 6.7); wording "Unity 7" -> "Unity 6.7 and newer". 6.3 still shows the tip (guard undefined there) | `f8526991`; 6.7 compile clean (0 warnings); LOOK `tickets/28-stills/setup-done-6-7.png` shows the button. Scene System page row: NOT VERIFIED (shows only on a set-up project; recheck after step 9 setup) |
| BUILD: Scene system in a non-development build (load with a transition) | test project `Assets` scene | NOT STARTED (step 9) | |
| BUILD: Save System in a non-development build (save, quit, relaunch, load) | test project `Assets` scene | NOT STARTED (step 9) | |

## Added by owner
9. BUILD test: Windows Development Build of the test project with a small test scene in its own Assets (samples never ship). Scene loads with transition; save, quit, relaunch, load, data back. Player.log clean. One BUILD row per system.
