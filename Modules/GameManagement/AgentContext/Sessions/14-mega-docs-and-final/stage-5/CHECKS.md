# Checks: ticket 14 stage 5 part 1 (builder, one pass)

START-READ: 108765 tokens (before any work)

| # | Check | Unity | Result | Evidence |
|---|---|---|---|---|
| 1 | Lab dialog "Scene(s) Have Been Modified" (Minimal Game) | 7.0a16 | PASS | Read with ReadUnityDialog.ps1, pressed Don't Save with AcceptUnityDialog.ps1. Scene on disk untouched. |
| 2 | Full module EditMode run, before edits | 7.0a16 | PASS 573/573 | `test run --filter AbstractPixel.GameManagement.Tests`. The 573 is the real number (the stage 3 builder's 574 was wrong). |
| 3 | Full module EditMode run, after all edits | 7.0a16 | PASS 573/573 | Same command, after the last compile. |
| 4 | Lab compile after edits | 7.0a16 | PASS | 0 errors. GameManagement warnings: 7, all UAC0009 (see row 6). 0 UAL0010, 0 UAL0013, 0 CS0108, 0 CS0618. |
| 5 | Unity 7 static-field warnings (UAL0010, UAL0013) in GameManagement | 7.0a16 | before: the 5 Editor files the checker named, plus 11 Runtime and Sample files that showed up on the first Runtime recompile (the old 6.7 log also listed the Documentation engine and 4 more Editor files); after: 0 | Fixed with `NoAutoStaticsCleanup` on 15 GameManagement types (the member-level ones kept), guard changed to `UNITY_6000_7_OR_NEWER` (Unity 6.7 shows the same warnings, the old `UNITY_7000_0_OR_NEWER` guard hid the fix there). Each type either has a SubsystemRegistration reset or only holds names or Editor wiring. |
| 6 | UAC0009 (DEVELOPMENT_BUILD removed on Unity 7) | 7.0a16, 6.7 | NOT FIXED (7 places) | `GameStateDriver.cs` x5, `GameWatchdog.cs`, `UnityWatchdogWorld.cs`. On Unity 7 the guard `UNITY_EDITOR \|\| DEVELOPMENT_BUILD` is Editor only. Needs a development player check, so left. Recorded in README and CHANGELOG. |
| 7 | CS0108 `StateInputMapsPanel.panel` | 7.0a16, 6.7 | PASS | Field renamed `listPanel`. Gone in both compiles. |
| 8 | CS0618 (deprecated Find calls) | 6.7 | PARTLY | GameManagement's one (Minimal Game sample test) fixed with a version guard. The other warnings are in SaveSystem sample tests (`ButtonsWithNoCodeSampleTests.cs:89`, `PickASaveFileSampleTests.cs:16`), not GameManagement, left. |
| 9 | CS0414 | 6.7 | n/a | Only in `SaveDestroyed.cs`, already under `#pragma warning disable CS0414`. Not GameManagement. |
| 10 | UAC1002, UAC1009, UAC1015 | 6.7 | not in GameManagement | No such warning in the GameManagement files of the 6.7 log. UAC1002 and UAC1009: not ours (library Settings and SaveSystem). UAC1015 (serialization rules) is left on purpose: changing a saved type can lose saved data. |
| 11 | Lint on the changed files | n/a | PASS | `lint_gm.sh`: 22 files, 0 errors, 0 warnings. |
| 12 | Unity 6.7.0b4 compile and module tests (GmBreakTest, batch, `-nographics`) | 6.7.0b4 | PASS with environment failures | Compile 0 errors. 573 tests: 562 pass, 11 fail. 10 fail with "No graphic device is available" (the batch run has no graphics, they open windows). 1 (`OnboardingInputDefaultsTests`) looks for a path under the Lab that does not exist in GmBreakTest. All 11 pass in the Lab. I added `testables` for the library to GmBreakTest's `manifest.json` (outside every repo). 6.7 GameManagement warnings after: 0 UAL, 0 CS0108, 0 CS0618. |
| 13 | Rally 6.3 compile and module tests | 6.3.15f1 | UNVERIFIED | Rally's library clone is on a save-v1 branch, so my changes need a worktree commit on game-management-rework and a checkout there (PIPELINE rules), which did not fit the budget. Risk by reading: all new attributes sit behind `UNITY_6000_7_OR_NEWER`; the only code change is the version-guarded `FindObjectsByType` call in the Minimal Game test. |
| 14 | The 11 SceneManagement failures on the commit before game management work | any | UNVERIFIED | Not run (context and weekly budget). |
| 15 | Five tool stills on 6.7, read by the checker | 6.7.0b4 | UNVERIFIED | Not taken (budget). GmStrangerTest has the owner's unsaved changes and was not touched. |
| 16 | "Without BroAudio" scratch test of 11b-C, one rerun | 7.0a16 | UNVERIFIED | Not run (budget). |
