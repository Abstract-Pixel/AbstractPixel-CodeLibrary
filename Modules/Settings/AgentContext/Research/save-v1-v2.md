# Save system v1 (Rally) and v2 (Lab): facts for the Settings plan

Found 2026-11-29 by a read-only helper. Paths: V1 = `ProjectRallyShift/LocalPackages/AbstractPixelLibrary/Modules`,
V2 = `Abstract_Pixel_Lab/LocalPackages/AbstractPixelLibrary/Modules`. The official diff is
`V2/SaveSystem/Documentation/Project/v1-to-v2.html`.

## What Settings touches (only three places)

- `Settings/Runtime/Core/SettingsManager .cs:9-10`: v1 `[Savable(SaveCategory.Settings)]` + `ISavable<SettingsDTO>`; v2 `ISavable<SettingsDTO, SaveFiles.Settings>`.
- `Settings/Runtime/UI/UIImplementations/AbstractSettingUI.cs:131`: v1 `SaveActions.SaveDataOf(SaveCategory.Settings)`; v2 `SaveActions.Save<SaveFiles.Settings>()`.
- `Settings/Editor/SettingDebugToolbarDrawer.cs:143-170`: v1 `SavePathGenerator`; v2 `SaveStorage`.
- Nothing a `#if` can check today: v2 defines no symbol, and both clones say package version 1.1.0.

## Old saves

- **v2 cannot read v1 files** (stated in v1-to-v2.html). Different format (v1 `DataMap` by bridge id; v2 `Entries` with `FormatVersion`) and different folders under `persistentDataPath/SaveFiles`.
- No importer exists; v2's `Migrate()` is an empty stub (`V2/SaveSystem/Runtime/Storage/SaveFileStore.cs:196-198`).
- An unreadable file is moved to `Unreadable/` and the game starts empty: a bare switch would silently reset every Rally player's settings, bindings, levels, leaderboard runs, ghosts and achievements.

## Rally's use of v1

11 scripts, about 50 call sites: `LevelGhostSaveLibrary`, `RunLeaderboardManager`, `InputSettingsSavable`, `RallyLevelManager`,
`AchievementSaveOrchestrator` (savables); `RallylevelUIManager` (`OnLoadScopeCompleted`), `AchievementManager`
(`OnLoadAllCompleted`), `LevelFinishTrigger` (`SaveDataOfDeferred`); editor tools using the removed `SavePathGenerator`;
`ManagerBootScene.unity`, `GameManagment.prefab`.

## Helper's judgement

Moving Rally to v2 is medium to big. The code change is mechanical; the risks are a v1-to-v2 importer for players'
files (must be tested on real saves) and timing (v2 loads before Start; scope loads and deferred saves are gone).
