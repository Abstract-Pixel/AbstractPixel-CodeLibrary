# A4 bug list

## A4-N1 CLOSED (fix round 597051e8; scene and Game Management `Find` left as follow-up) (small, rename only): bare names in new code
Owner rule 2026-12-01: every new name as specific as possible.
- `Runtime/Config/Finding/SaveSystemConfigSource.cs`: `Find()` -> `FindSaveSystemConfig()` (callers: SaveStartup, SaveFileAccess, SaveFileLookup, GameProfileList, SaveSystemConfigSO). The scene and Game Management sources also use `Find`, so rename all three or none.
- `Editor/Preferences/HierarchyLabelPreferences.cs`: event `Changed` -> `HierarchyLabelSwitchChanged`; `IsShown(...)` -> `IsBadgeKindShown(...)`; private `Write(...)` -> `WriteSwitch(...)`.
- `Editor/Preferences/SaveSystemPreferencesProvider.cs`: `Create()` -> `CreateSaveSystemSettingsProvider()`; `BuildPage()` -> `BuildSaveSystemPreferencesPage()`; `CreateToggle` -> `CreateSwitchToggle`.
- `Core/Editor/PreloadedAssetsList.cs`: `WithOnly<TAsset>` -> `WithOneAssetOfType<TAsset>`; `AreSame` -> `HaveSameAssetsInSameOrder`.
- `Editor/Config/SaveSystemConfigAssets.cs`: `CreateFolders` -> `CreateAssetFolders`.

Steps to see: read the files. Expected: names say what they do. Actual: one-word names. Rows to rerun: 1, 2, 3, 5 (tests only, no behaviour change).
