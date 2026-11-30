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

## Handover (builder 1, stopped at ctx ~170k, clean state)
Done: step 0 (Rally compiles, 0 errors). F30 edit made in Rally GameManagment.prefab (SceneStartRequester: fireOnEverySceneChange: 1, one line, uncommitted; not yet proven in a player).
Owner file byte copies: scratchpad owner-backup + Rally Logs/owner-backup-13-2 (hashes.txt). Real save backed up (6 files) in Rally Logs/save-backup-13-2 + hashes (not yet restored; unchanged because no run happened).
BLOCKED: Steam is running (steam.exe, steamwebhelper.exe). The safety rule needs Steam closed before any Play or player run. I did not close the owner's Steam. No flow, parity or input run was started.
Next, in order, once Steam is closed (owner or orchestrator decides):
1. Check `tasklist | grep -i steam` is empty. Rally Editor on library branch rally-save-v1 (6c79128). Recheck recompile 0 errors.
2. Parity: `bash AgentScripts/Probes/run_scenario.sh parity_<name>` for the 9 names in Rally, compare with Parity/baseline (strip command in Parity/README.md). SetToOne only for 1,2,5.
3. Dev player (BuildOneLevelPlayer.Run Dev, RALLY-DOGFOOD.md) for P1-P8 + F30 proof; R1-R8 in Editor.
4. Owner additions 2, 2b, 3 (Pause via state Toggle input actions, no Input Toggle Requester, scratch copy; Esc, queued gamepad Start, Back/O).
5. At the end: restore GameManagment.prefab UniqueId if Unity rewrote it (keep fireOnEverySceneChange 1 only if the F30 proof passes and the owner keeps it), restore save, ProjectSettings diff empty, lint --since 77a2ae7.
Uncommitted Rally paths: owner files (4 fonts, catalog, MainMenu.unity churn, pointer), GameManagment.prefab (F30 line), ProjectRallyShift.slnx (Unity churn), AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs (earlier, untracked).
