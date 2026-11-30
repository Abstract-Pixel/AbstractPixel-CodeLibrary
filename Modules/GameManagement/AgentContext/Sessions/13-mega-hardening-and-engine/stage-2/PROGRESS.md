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

## Parity results (Editor, default KeepLast, library rally-save-v1 6c79128, committed catalog order)
Owner said in chat (2026-11-30): parity or better, working pause, main menu, settings, game over, win, no freeze, pause on controller is enough. So the committed catalog order replaced the owner's reorder (his version is byte-copied in Rally Logs/owner-backup-13-2).
Cause of the first FAIL: the owner's reorder made Play the first state, so the main menu started in Play. With the committed order, main menu starts in Start.
All nine PASS (parity_pause_quit failed once at step 14, Resume not selected, passed on rerun: timing, editor focus was off in the first run).
Diff vs Parity/baseline (old system): Settings is one merged state (intended, Session 4); Settings menu listed twice in visibleMenus in 2 scenarios (recorder or two reactors, minor, check); inputMaps ['UI'] in main menu (old ['UI','Player']); timeScale 0.01 in gameover (ease, new); cursorLock None in win (new); topState 'none' gone in loading_pause_spam and lone_level (better, a state is always on).
Owner addition 3 PROVED for menu and pause: I ran parity_menu and parity_pause on the code before stage 1 (library 1741864, Rally compiles on it) and compared: topState, inputMaps, timeScale, cursorLock, visibleMenus are all SAME as with stage 1. So old-list Rally states enable and disable the same maps as before. The baseline difference ['UI'] vs ['UI','Player'] is older than stage 1.
Clone switched back to rally-save-v1 (needed `checkout -f` because Unity's untracked .meta files blocked it), DLL fresh, parity_lone_level PASS.
Real save hashes equal the backup. Steam guard and ProjectSettings diffs empty.

## Handover (builder 1, ctx ~230k, clean state)
Done: step 0, Steam guard, nine parity scenarios default mode, owner addition 3 (menu + pause).
Left, in this order:
1. SetToOne for scenarios 1, 2, 5 (parity_gameover for 1 and 5, parity_win for 2) and compare.
2. gameover/win/win-cursor: confirm cursorLock None in parity_win and timeScale 0.01 in gameover are the same on the pre-stage-1 code (rerun those two on 1741864 like above, use `git checkout -q --detach 1741864`, back with `git checkout -q -f rally-save-v1`, focus the Editor before every run).
3. Watchdog silent + player log clean (check the console of a normal run for [GameWatchdog] lines; run output showed no watchdog warnings in the visible warn lists).
4. F30: levels 5 to 13 need a SceneStartRequester (data) or test fireOnEverySceneChange on a level-only requester; do NOT set it on the manager prefab (requests Play at the main menu).
5. Dev player (BuildOneLevelPlayer.Run Dev) P1-P8, R1-R8, owner additions 2 and 2b: Pause by state Toggle actions, Esc, queued Start, Back/O closes Pause and Settings only.
6. At the end: restore GameManagment.prefab if Unity changed UniqueId, ProjectSettings diff empty, lint --since 77a2ae7.
Uncommitted Rally paths: 4 fonts, catalog (now = committed HEAD, owner reorder saved), MainMenu.unity (Unity mesh churn), slnx, BuildOneLevelPlayer.cs (untracked).

## Orchestrator request (after b0b7b32): dev player first
The owner wants proof in a DEVELOPMENT player, not only the Editor. Every CHECKS row must say "dev player" or "Editor". All rows so far (S2-3 to S2-5) are Editor runs. Next builder:
1. Build with `unity command run_script --file AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs --entry BuildOneLevelPlayer.Run --args '["Dev"]'` (Mono, Dev only, never Release). Steam guard covers DEVELOPMENT_BUILD; no -allowSteamWrites.
2. Run P1-P8, R1-R8, input proofs (Esc, queued Start, Back/O, F30) in that player. Check whether run_scenario.sh can drive a player (it uses run_script in the Editor); if not, run parity in the Editor and write "Editor, because <reason>" in the row.
3. At the very end restore the OWNER's catalog from Logs/owner-backup-13-2 (Assets/.../RallyGameStateCatalog.asset, hash 89e0195e6071) and check the hash. Until then the committed order stays in place (owner agreed in chat).
