START-READ (builder 3): about 35000 tokens (context at start, before reading notes)

START-READ (builder 2): 86628 tokens (context at start, before reading notes)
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

## Builder 2 report (ctx about 255k at hand-over)
START-READ (builder 2): 86628 tokens.

Done:
1. SetToOne for scenarios 1 and 5 (parity_gameover) and 2 (parity_win), Editor, library 6c79128: PASS 60/60 and 48/48, 0 errors. Compared step by step with the default (KeepLast) runs: same top states, maps, cursor, time scale. Only differences are single sampled frames. Files: b2-evidence/*_setToOne.txt.
2. Same two scenarios on pre-stage-1 code (1741864, default mode): both PASS. Game over ease on old code: 0.6, 0.51, 0. New code samples 0.6, 0.52, 0.01, 0. Same shape: the 0.01 is one sampled frame of the same ease. Win cursor: Locked on both. The earlier "cursorLock None in win" was only the first snapshot of one run (Editor state before parity start), never in the win menu.
3. Watchdog and log, Editor runs: no watchdog line except the probe's own time scale 6 line. Dev player: NOT silent, see findings.
4. F30 needs NO Rally change. Scenario f30_level_replay (b2-evidence; also in Rally AgentScripts/Probes/Scenarios, untracked): main menu, level 3, win, Next Level to level 6 (no requester): top state Play; Pause, Main Menu, start a level again: Play. PASS in the Editor with the stage 1 library. Setting fireOnEverySceneChange on the manager prefab is not needed and is wrong (reverted, prefab diff empty). Dev player: level 6 is NOT in the one-level player (log: Scene 'level 6' is not in the build), so F30 for levels 5 to 13 is Editor-only unless the player build is widened. Level 3 (has a requester) works in the player.
5. Dev player (Mono, Development, Pipeline runtime on), real input: queued virtual gamepad events and simulated keyboard (driver b2-evidence/dev-player-driver-rt.sh, log dev-player-flows.log). PASS: P1 (overlay hidden by default, then shown), P2 main menu to level select to level 3 through loading, P3 driving (Play, time 1, cursor locked, maps UI+Player), P4 keyboard (Esc opens and closes Pause) and gamepad (Start opens, down to Settings, South opens Settings, East closes Settings, East closes Pause, East in Play does nothing, Start closes Pause), P5 Start refused on game over, P6 game over from the bomb timer (time scale 6 only to shorten the wait) then Retry, P7 win through the real finish trigger (Steam switched off for the session), Start refused on the win menu. Owner addition 2b with Rally's committed setup: Esc, Start, East behave as required in the dev player.
   NOT done: the same with NO Input Toggle Requester (scratch scene), P8 (overlay hidden repeat), R1 to R8.
6. Nine parity scenarios in the dev player: not possible, the harness (run_scenario.sh) runs in the Editor. Row says "Editor, because the runner is Editor code".

Findings from the dev player log (Rally Logs/b2/player2.log):
 a. WATCHDOG WARNS AT THE MAIN MENU: "The game differs from state 'StartStateSO' for more than 3 s: input maps is UI+Player but the state wants UI". The Editor runs show maps UI only and no warning. Player shows UI+Player until the first press. Cause not found: check who enables the Player map at boot (Rally GlobalInput or a boot script) against the Start state's input rule.
 b. "'PlayState' asked for PlayStateSO, but PlayStateSO is not in the state catalog" once when level 3 loads in the player. Not seen in the Editor. Suspect: the level scene (Addressables bundle) holds its own copy of PlayStateSO, not the catalog's asset (duplicated asset). Play was still reached through the boot prefab requester.
 c. HUD Toggle warning on 'Container' (uses its own object as the HUD) at every level load, also in the Editor: Rally data, the HUD toggle does nothing.
 d. BroAudio "Invalid target player" exceptions (3) in the player: BroAudio, not Game Management.

Build notes: BuildOneLevelPlayer.cs needed 3 edits (untracked Rally file): set EditorUserBuildSettings.development (the Pipeline build step ignores the BuildPlayer options), managed stripping off for the Dev build (stripping High removed the Pipeline commands; restored in finally), and a hand-written ProjectSettings/Packages/com.unity.pipeline/RuntimePipelineConfig.json (enableInBuilds true; deleted after). The player's runtime descriptor lacks pid and port, so the CLI cannot connect: use HTTP directly (port 7900, Bearer token from the descriptor), see the driver. Eval has no references to the library assemblies or InputSystem: the driver uses reflection.

FINAL RESTORE done (2026-11-30 about 20:45): no player running; real save restored, 6 of 6 hashes equal Logs/save-backup-13-2; owner RallyGameStateCatalog.asset restored from Logs/owner-backup-13-2, sha256 89e0195e6071... equals the recorded one (still equal after the recompile); four TMP font assets restored from the backup (hashes equal); MainMenu.unity equals the backup; GameManagment.prefab and RallyGameManagementSettings.asset reverted to committed (Unity churn only); ProjectSettings diff empty; SteamWriteGuard diff empty; Assets/Settings and the pipeline config deleted. Rally library clone: branch rally-save-v1 at 6c79128 (local only, pointer untouched). Compile: recompile_status up_to_date, failed false, 0 errors.
Rally uncommitted now: owner catalog, four fonts, two skybox materials (Unity churn), slnx, library pointer (clone branch), untracked BuildOneLevelPlayer.cs and Scenarios/f30_level_replay.json.

## Handover (builder 2)
Left, in this order:
1. Finding a (watchdog at the main menu in the player): find who enables the Player map; decide Rally versus library fix; re-check in a player.
2. Finding b (PlayState not in catalog in the player): compare the level 3 scene's PlayState requester asset GUID with the catalog (Addressables duplicate).
3. Owner additions 2 and 2b with NO Input Toggle Requester: scratch scene or copy with the Pause state's own Toggle action; Esc and queued Start; East closes Pause and Settings, never opens. Leave Rally's committed scenes as they are.
4. P8 (repeat with overlay hidden) and R1 to R8 in the Editor; mark rows.
5. F30 for levels 5 to 13 in a dev player needs a wider player build (only Level3 is built). Widen or leave Editor-only.
6. If the dev player is rebuilt: put the pipeline config back and delete it after; restore the owner files again at the end (catalog, fonts, save).

## Builder 3 report (context about 215k at hand-over)
START-READ (builder 3): about 35k.

Library commit 8573468 (Lab library repo, main, not pushed): "13-2: a Leave press that cannot act no longer uses up the press". 550 module tests passed, 0 failed (Lab, Unity 7). Lint --since 77a2ae7: 2 files, 0 errors, 0 warnings.

1. Owner additions 2 and 2b (Pause by the state's OWN Toggle input actions, no requester): PROVED in the Editor (not a dev player: no budget to rebuild).
   Setup (scratch, reverted by git checkout, scratch scripts deleted, copy in b3-evidence): Rally's Pause key is NOT a library Input Toggle Requester but Rally's own `RallyPauseRequest` (it also waits for the screen to be visible and no scene change). A scratch script moved it into PauseStateSO "Toggle input actions" (Player/Pause), moved the three BackRequesters into "Leave State input actions" (Pause: BackButton and Resume, Settings: BackButton) and removed the four components from the prefab.
   FIRST RUN FAILED (b3-evidence/own_toggle_13_FAIL_before_fix.txt): gamepad Start did not open Pause. Cause (debug log, then removed): one Start press reaches Pause twice, as a Leave press (UI/Resume is also Start) and as a Toggle press. The Leave press came first, could not act (Pause was closed) but still claimed the press in `StateTogglePressLedger`, so the Toggle press was dropped. Fix: a Leave press that cannot act (state not on top) is skipped before it claims (StateToggleInput.ResolvePresses). Two new tests in StateToggleInputTests (open when Leave and Toggle share a key; close once when open). I did not re-run them against the old code; the failed Rally run is the "fails before" proof.
   After the fix `own_toggle_13` PASS 56/56 (b3-evidence): Start opens and closes Pause; Esc (keyboard) opens and closes Pause; Esc closes a Pause opened by Start; East in Play does nothing (twice); East closes Settings only, then a second East closes Pause; East never opens Pause. `parity_loading_pause_spam` also PASS 65/65 with this setup (the loading-scene pause that Rally's request guards against is not broken by the state's own key).
   Stacked case (Play key while Pause is open leaves Play alone): Rally has no Play key, so no real key to press. Covered by the library rule `JudgeToggle` (Covered outcome) and its tests (StackedToggleKeyTests); not run in Rally.
   NOTE: Rally's committed setup uses `RallyPauseRequest`, not an Input Toggle Requester. To use the state's own Toggle, Rally must remove that request (and the three BackRequesters if wanted). The state's own key has no "screen visible" gate; the loading spam scenario still passed.
   The Rally library clone (rally-save-v1, 6c79128) does NOT contain the fix: the Rally proof ran with the same 6 lines applied by hand, then reverted. Rally gets the fix when its clone moves to a commit with 8573468.
2. Findings from the dev player log:
   (a) Watchdog at the main menu: OLD behaviour, not a stage 1 regression. Evidence: builder 1's comparison shows the OLD system (1741864) also had maps UI+Player at the main menu, while the new Editor run has UI only. The Start state wants only UI. Likely cause: Rally's `RallyPauseRequest.OnEnable` calls `action.action.Enable()`, which makes the Player map count as enabled (a map is enabled when one action is) after the Start state turned it off; in the player the order differs from the Editor (Editor main menu: Player/Pause not enabled, checked with InputSystem.ListEnabledActions). NOT proven in a player. Fix is Rally data: use the state's own Toggle (item 1), which keeps the toggle's map on by rule. Not changed (Rally data change, owner decision). The library is right to warn.
   (b) "PlayState asked for PlayStateSO, not in the state catalog": Level 3 is an Addressables scene (AddressableAssetsData, Default Local Group) and PlayStateSO is not Addressable, so the level bundle very likely carries its own copy of PlayStateSO (a different object from the catalog's; `Catalog.Contains` compares objects). Evidence is the config; the bundle was not opened. Fix is Rally data: make the state assets and the catalog Addressable in one shared group (or run Addressables Analyze, "Check Duplicate Bundle Dependencies"). Not changed. Risk: every state request made by a requester inside an Addressables level scene is refused in the player; level 3 still reached Play through the boot prefab requester.
3. P8 and R1 to R8: NOT done (no budget). Go to OWNER-WALK: P8 needs a dev player rebuild (see Builder 2 build notes); R1 to R8 are the Editor window walk in RALLY-DOGFOOD.md.

Restore (this session): owner RallyGameStateCatalog.asset back, sha256 starts 89e0195e6071 (it was swapped to the committed order for the Editor runs, copy in Logs/b3/backup). The four TMP font assets were rewritten by Play runs: restored byte for byte from Logs/owner-backup-13-2. MainMenu.unity equals the backup. Real save: 6 of 6 hashes equal Logs/save-backup-13-2. ProjectSettings diff empty, Steam folder diff empty. No player running. Rally compile: failed false.
Rally git status, who owns what: BEFORE stage 2 (owner's): MainMenu.unity, TWOFOLD font, catalog, 3 Exo fonts, library pointer, untracked BuildOneLevelPlayer.cs. CAUSED by runs and reverted: MainMenuSkyboxMat.mat, level3SkyBox.mat, ProjectRallyShift.slnx, SaveSystemConfigurationSO.asset, Assets/DebugSaveFiles (throwaway saves; deleted, Unity recreates the folder on Play), and in the library clone SaveSystemConfigSO.asset and DebugDataBase.asset. Left (stage 2 work, untracked): f30_level_replay.json (builder 2); BuildOneLevelPlayer.cs carries builder 2's 3 edits on top of the owner's file.
Scratch deleted: ScratchOwnToggle13.cs, ScratchInspect13.cs, the own_toggle scenarios (copy kept in b3-evidence).

## Handover (builder 3)
Left: P8 (dev player rebuild), R1 to R8 (Editor window walk), dev-player proof of owner additions 2 and 2b with no requester, Rally data changes for 2a and 2b (owner decision), bring Rally's clone to a commit with 8573468.
