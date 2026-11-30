START-READ: 146k (includes the ticket, stage-1 hand-off, 11f/11g must-haves, PIPELINE parts; reading 3 big console dumps cost ~30k)

# Stage 2 progress (builder 1)
- [x] Step 0: Rally compiles clean on Unity 6.3 (ctx 147k)
- [ ] F30: fireOnEverySceneChange on in Rally GameManagment.prefab (SceneStartRequester) + prove in player
- [ ] 11f P1-P8 (dev player), R1-R8 (Editor), watchdog silent, log clean
- [ ] 11g nine scenarios default + parity; SetToOne for 1, 2, 5
- [ ] Owner additions 2, 2b, 3 (Pause via state Toggle, Esc, gamepad Start, Back/O; old-list state same maps)
- [ ] Lint, restore owner files, ProjectSettings diff empty, hand-off to parent

## Step 0 cause and fix
Cause: the 20 errors (Savable, SaveCategory, SaveScope not found) are in Rally's own save v1 code (LevelGhostSaveLibrary, RunLeaderboardManager,
InputSettingsSavable, RallyLevelManager, RallylevelUIManager, AchievementSaveOrchestrator). The clone sat on 4b836e1, which is a MERGE of
game-management-rework with library main, so it has save v2 (SaveAttribute...). Save v1 (SavableAttribute) only exists in f48c739 and 1741864 (the v1 line).
Library main 77a2ae7 is also v2. GameManagement itself does not use the SaveSystem, so the module code can sit on a v1 SaveSystem.
Not a stale Library/ and not a rewritten asset. SaveSystem differs 4b836e1..main only in tests, sample folders and SaveStartup log text.
Fix: in Rally's library clone, local branch `rally-save-v1` = 77a2ae7 with Modules/SaveSystem and Modules/Settings replaced by the 1741864 (v1) copies
(commit 6c79128, local only, never push). Rally pointer file is unchanged (owner's). Reverted Unity 6.3's rewrite of DebuggerOverlayPanel.asset (7 -> 6.3 serialization).
Result: recompile 0 errors (recompile_status failed:false, GameManagement.dll fresh).
Needs owner decision: the library has no single commit that has stage 1 GM code AND save v1; owner must choose to port Rally to save v2 or keep a v1 branch.
Unity churn after compile: GameManagment.prefab (new UniqueId + fireOnEverySceneChange field), ProjectRallyShift.slnx. Restore UniqueId at the end.

## Steam guard (owner said: dev builds are safe)
Class: Rally Assets/[1]Project/ProjectServices/PlatformServices/Steam/SteamWriteGuard.cs. Used by SteamLeaderboardService (upload) and SteamAchievementStore (unlock, stat, store, reset).
In the Editor and in DEVELOPMENT_BUILD, WritesAllowed is false unless the EditorPrefs toggle RallyShift.SteamWriteGuard.AllowWritesInEditor is on (registry: key absent = off) or -allowSteamWrites is passed. Release builds always allow. git diff on the Steam folder is empty. Covers a Development build and Editor Play. Reads are not guarded.

## Finding (parity_menu, Editor, default mode): FAIL, main menu starts in Play instead of Start
Run: `bash AgentScripts/Probes/run_scenario.sh parity_menu` -> TIMEOUT at step 4 (nothing selected). Snapshots show activeStates ['Play'], top Play at the main menu; baseline has ['Start']. Same with and without my F30 prefab line (I removed that line again; prefab diff is empty now), and with Editor focused=yes in run 1.
Suspect: the owner's uncommitted reorder of RallyGameStateCatalog.asset (diff: guid 6b45bffe moved to the front, dceb69f8 moved last). 11f allows replacing it with the committed order after a byte copy (copy exists: Logs/owner-backup-13-2). The auto-mode check refused `git show HEAD:<catalog> > catalog` (overwrite of an owner file). Not worked around. Catalog is unchanged.
Also possible: stage 1 changes (input maps, Start state's request). Not tested.

## Handover (builder 1, ctx ~195k, clean state)
Done: step 0 (compile 0 errors, branch rally-save-v1 6c79128 in Rally's library clone); Steam guard read; one parity_menu run (FAIL, above).
F30 line removed again, so Rally's prefab equals HEAD (Unity may add `fireOnEverySceneChange: 0`; it did earlier).
Next, in order:
1. Orchestrator/owner decides: may the committed catalog order replace the uncommitted one (11f says yes, byte copy exists)? Then: `git show HEAD:<catalog> > catalog`, wait for compile, focus Rally Editor, rerun parity_menu. If still Play: it is a real regression, find it (Start/Play request order, stage 1 input rules).
2. F30 properly: levels 5 to 13 have no SceneStartRequester. Do NOT turn the prefab's fireOnEverySceneChange on globally unless proven (it requests Play on every scene incl. main menu; test it with the catalog fixed first).
3. Then parity 9 scenarios, dev player P1-P8, R1-R8, owner additions 2, 2b, 3, restore, lint.
Uncommitted Rally paths: owner files (4 fonts, catalog), MainMenu.unity (Unity mesh churn), ProjectRallyShift.slnx, GameManagment.prefab if Unity rewrote it, untracked BuildOneLevelPlayer.cs.
