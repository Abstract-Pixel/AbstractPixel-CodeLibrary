# B2 checks (checker)
START-READ: ~110k (system prompt, tools and skills ~62k of it)

## State
- `bash $T/repo_status.sh`: library main 880cadce, Rally game-management-rework f69e8140d = builder commits. Both Editors ready, stopped.
- Owner hashes before: `check-owner-hashes-before.txt` (Rally modified files, SteamWriteGuard.cs, Lab DebugDataBase.asset). SteamWriteGuardMenu.cs is not at the PIPELINE path (not found), so not hashed.
- Rally compile: `unity command recompile` + `recompile_status` -> completed, 0 errors (Assembly-CSharp.dll 03:30, after my fix).
- Lab tests: `unity command test run --mode editor --filter AbstractPixel.SaveSystem.Tests --filter-type Assembly` -> 471/471 Passed (`check-lab-tests.txt`).
- Rally tests: `unity command run_tests --mode editor --filter Assembly-CSharp-Editor --filter_type assembly` -> 202 total, 192 passed, 10 failed, all RunTimeRulesTests (KNOWN); RallyV1SaveConverterTests 10/10 (`check-rally-tests.txt`).
- Lint: changed Rally file grep for var/GetInstanceID: none; 93 lines. (lint_gm.sh is for the library; library hook unchanged by me, builder's lint 0.)

## Rows
| Id | Kind | Result | Commit | Evidence | Stale if |
|---|---|---|---|---|---|
| 1 | TEST | PASS | f69e8140d, 1daf52f1b | EachDataKind_ConvertsWithEveryValueEqual_{Progress,Leaderboard,Ghosts,Achievements,Settings,Input}; plus Play: live SettingsManager values and LevelGhostSaveLibrary (Level 7) equal the v1 file | Rally V1Converter folder, library Runtime/Migration/** |
| 2 | TEST | PASS | f69e8140d | SecondStart_WithTheMarker_DoesNothing | same |
| 3 | TEST | PASS | f69e8140d | Originals_AreCopiedWholeToTheBackup_AndTheOldFilesAreUntouched (Input/Achievements are replaced in place after backup: surprise 1) | same |
| 4 | TEST | PASS | f69e8140d | OneUnreadableFile_IsSkipped_TheOthersConvert_AndTheErrorNamesTheFileAndTheBackup | same |
| 5 | TEST | PASS | f69e8140d | NoV1Files_DoesNothing_AndLogsNothing | same |
| 6 | PLAY | PASS | 1daf52f1b | `check-01-level-select.png` (Stage 2, Level 8 best 00:35.1, S rank); log "Converted 4 v1 save files to v2 (0 unreadable)"; scenario b2_converted_menu PASS 0 errors; `check-real-save-after-restore.txt` 6/6 OK | same |

## Row 6 steps (exact)
1. New backup `save-backup-b2check-20261202-033148` + `.hashes` (6 files), checked OK against the live folder.
2. Real save moved to `SaveFiles.b2check-real-aside-20261202-033148`; backup copied in as `SaveFiles`.
3. `editor_play`; console: converter line above. `run_scenario.sh b2_converted_menu.json` PASS.
4. Converted GameProfile.json had `"FileName": "GameProfile"` and `"ProfileID"` (after fix). Before the fix the builder's copy says `"GameProfileData"` and has no ProfileID.
5. `eval_file` in Play: SettingsManager.CaptureData() equals v1 SettingsProfile values (12 int, 15 float, 4 bool shown match); ghosts: Level 7 (same as v1).
6. Guard: stop, delete `v1-converted.txt`, Play again. First guard (LastSaved) did not stop it: 3 files reconverted, a second profile made, Settings same bytes. Changed guard to "a profile has its GameProfile file"; delete marker again, Play: 0 converter lines, 2 profiles, every non-backup file hash unchanged.
7. Fresh copy again with final code: converted 4 files, FileName/ProfileID right.
8. Test copies kept: `SaveFiles.b2check-guard-test-…`, `SaveFiles.b2check-converted-…`. Real save moved back, 6/6 hashes OK.

## Owner files after
`sha256sum -c check-owner-hashes-before.txt`: Play rewrote Exo2-Black/Bold/Regular SDF.asset (dynamic atlas) and MainMenuSkyboxMat.mat (_Tint float drift). All four were already modified before the run with the same churn; not reverted (owner files). Everything else OK.
