# Bug list: exit check of mega A

| Id | What | Where | Steps / expected / actual | Rows to rerun | State |
|---|---|---|---|---|---|
| BUG-1 | Static-field warnings (UAL0010 and UAL0013) left in a file mega A changed | `LocalPackages/AbstractPixelLibrary/Modules/SceneManagement/Editor/Settings/SceneSystemSettingsAssets.cs`, class `SceneSystemSettingsAssets` (line 16: the type, line 22: the static `Changed` event). A4 commit 46bfc478 changed this file to use the shared preload helper. | Steps: force a clean rebuild in the Lab (`CompilationPipeline.RequestScriptCompilation(CleanBuildCache)`), read the Console. Expected: no warning in a file mega A touched. Actual: 2 warnings (UAL0010, UAL0013). Fix (about 3 lines, one file): put `[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]` on the class behind `#if UNITY_6000_7_OR_NEWER`, the same way the save module types have it. The scene module's other editor files have the same warning but mega A did not touch them. | AX6, AX2 (6.7 compile), AX1 EditMode | CLOSED (orchestrator fix, same pattern as the save module: Lab rebuild 0 errors, 0 warnings in this file, save EditMode 469/469) |

Left on purpose, not bugs (listed with the reason, as the prompt asks):
- UAC1001 in `SavableTarget.cs` (4) and `SaveFileEntry.cs` (1), UAC1015 in `SaveFileData.cs` and `GameProfileManifest.cs` (2): JSON save data classes; a fix could change saved data. The 6.7 count is the same before and after mega A (11).
- CS0618 for `IProcessSceneWithReport` in `SavableBridgeSceneBuildGuard.cs` and `SamplesBuildGuard.cs`: obsolete in Unity 7, replacement needs a different build hook; the owner walk sheet (A3 item 3) already says it is left on purpose. Both files existed before mega A (A3 moved one with `git mv`).
- CS0618 `FindObjectsByType` in two sample test files: not touched by mega A.
