# Rally on save v1: every save behaviour (written before the move to v2)

Paths start at Rally `Assets/[1]Project/`. v1 config: `ProjectServices/SaveSystemConfigurationSO.asset`.

## Config (v1)
- Startup policy `AutoSetUp` (config line `StartupPolicy: 1`): the first game profile is made and opened on its own.
- Ignored boot scenes: `ManagerBootScene`, `GameBootScene` (config `ignoredScenes`): no scene file is made for them.
- Debug path off, profile id length 6, primary file type json (`PrimaryFileExtension: 1`).
- Five categories: Input (Global, `Input`), Settings (Global, `SettingsProfile`, load before first frame), Achievements (Global, `Achievements`), Ghosts (Game profile, `Ghosts`), Game (Game profile, `Profile`). No encryption. No backups.

## What is saved, and when
| What | Code | File (v1) | When it saves | When it loads |
|---|---|---|---|---|
| Level progress (unlocked, completed, times, last played level) | `ProjectServices/LevelManager/LevelManagerScripts/Logic/RallyLevelManager.cs:9` (`[Savable(Game)]`), `RallySaveLevelProgressionHandler.cs` | Profile.json | `LevelFinishTrigger.cs:90` deferred save of Game, after `UnlockNextLevel` | every scene-group change and boot; `RestoreData` raises `OnLevelDataRestored`, UI redraws on `OnLoadScopeCompleted` (`RallylevelUIManager.cs:23`) |
| Run leaderboard (every local run) | `GameplaySystems/CompetitionSystem/LeaderBoards/RunLeaderboardManager.cs:18`, save at `:336` | Profile.json | deferred Game save when a run is recorded; never before the boot load finished (`isLoaded`) | `RestoreData` (`:99`) replaces memory, removes duplicate runs; extra save after load via `OnLoadCategoryCompleted` (`:81`) and `OnLoadAllCompleted` (`:80`) |
| Ghosts (best ghost per level) | `GameplaySystems/Car/CarSubsystems/CarGhostRecorder/LevelGhostSaveLibrary.cs:16` | Ghosts.json | not on the finish frame: at the next scene-group change (`:97`, `SceneEventBus.OnNewSceneGroupTransitionTo`) or on quit (`:42`) | boot and scene change |
| Old ghost inside Profile.json moved to ghost library | `RallySaveLevelProgressionHandler.cs` `MoveOldGhostToGhostLibrary` | Profile.json to Ghosts.json | on restore | on restore |
| Input rebinds (override JSON) | `InputSettingsSavable.cs:13`, saves at `:96`, `:198`, `:257` | Input.json | on every binding change and on reset (auto save flag) | a coroutine one frame after enable calls `LoadDataOf(Input)` (`:84`) |
| Achievements (local record, stats) | `ProjectServices/PlatformServices/Achievements/Core/AchievementSaveOrchestrator.cs:14`, save at `:142` | Achievements.json | at once on an unlock; stats on `Achievements.Flush` and on quit; never before the boot load finished | boot, then one Steam sync (`OnLoadAllCompleted`, `AchievementManager.cs:31`) |
| Settings (Settings module) | library `Modules/Settings` | SettingsProfile.json | by the Settings module | before the first frame |

## Behaviours worth keeping
1. Level finish: only the Game file is written, a couple of frames later, together with the leaderboard save (one write, off the crossing frame). Ghosts are never written on that frame.
2. Ghosts: written behind the loading screen or on quit only.
3. Achievements and the leaderboard never overwrite the real file before it was read.
4. Boot scenes are ignored by the scene file logic.
5. First profile is created on its own (AutoSetUp).
6. A saved leaderboard with repeated runs is repaired on load.

## Editor tools and probes that touch saves
- `GameplaySystems/CompetitionSystem/LeaderBoards/Editor/LeaderboardClearTools.cs`: "Clear My Local Runs" in Edit mode edits every profile file on disk (`ClearLocalRunsInSaveFiles`, `ClearRunsInSaveFile`); in Play mode the running manager clears. Uses `SavePathGenerator`, `FileDataStorageService`, the v1 file shape (`DataMap`).
- `.../LeaderBoards/Editor/RunLeaderboardManagerEditor.cs`: inspector buttons that call the clear tools.
- `ProjectServices/ProjectUtilties/PerformanceUtilities/DevBuildFinishEvent.cs:108`: dev-build probe points saves at `<build>_Data/ProbeSaveFiles` through `SavePathGenerator.CurrentRootPath`.
- AgentScripts probes using v1 calls: `Ghosts/ProbeGhostSaves.cs`, `PerfStaging/PerformanceUtilities/DevBuildFinishEvent.cs`, `Probes/Tools/BootSettingsTimeline.cs`, `Probes/Tools/ProbeSaveIsolation.cs`, `SceneSystem/SaveIdentitySnapshot.cs`.

## v1 things v2 does not have (decided in B1, see BUILD-NOTES)
- Deferred save (`SaveDataOfDeferred`): v2 has `SaveActions.Save<TFile>()` only, immediate.
- Redirect of the save root at run time (`CurrentRootPath`): v2 has the config's `UseDebugPath` (folder `DebugSaveFiles` next to Assets, or the build).
- Scope and category load events: v2 has `AddLoadListener<TFile>` and `OnLoadAllCompleted`.
