# B2 build notes: BUILT (pass 2)
Built: library hook SaveEventBus.OnSaveSystemStarted (+2 tests, docs page line); Rally converter (3 scripts in ProjectServices/SaveSystem/V1Converter), 10 EditMode tests for rows 1-5, fixtures trimmed from the real v1 save.
Commits: library main 880cadce (hook, not pushed); Rally game-management-rework f69e8140d (converter, tests, fixtures, library pointer 1bc14ffc -> 880cadce).
Checked:
- Lab EditMode `unity command test run --mode editor --filter AbstractPixel.SaveSystem.Tests --filter-type Assembly`: 470/471 first; EachTypePage_ListsEveryPublicMember failed (new event not on the api page, NEW per check_known_failures). Added it to Documentation/api/SaveEventBus.html; SaveSystemDocsTests rerun 0 failed. Lab compile fresh (wait_compile lab AbstractPixel.SaveSystem).
- Lint Lab: `lint_gm.sh --since HEAD --module SaveSystem` 3 files, 0 errors, 0 warnings. Rally files: no var/GetInstanceID/crammed lines (grep), all under 400 lines.
- Rally compile: `unity command recompile`, DLLs 03:19, 0 CS errors/warnings in my files. (wait_compile.sh rally Assembly-CSharp does not work: it looks for an asmdef in the library.)
- Rows 1-5 TEST: `run_tests --mode editor --filter Assembly-CSharp-Editor --filter_type assembly`: 191/202, 10 known RunTimeRulesTests + my row-4 test (slash mismatch, test now compares full paths); rerun RallyV1SaveConverterTests 10/10.
- Row 6 PLAY: backup save-backup-b2play-20261202-032149 (+ .hashes); real save moved aside, copy in place. Log: "[Rally save converter] Converted 4 v1 save files to v2 (0 unreadable). The v1 originals are kept at '...SaveFiles\Backups\v1-original'." Gamepad scenarios (b2_converted_menu.json, b2_converted_boards.json, PASS, 0 errors): b2-04-level-select.png (Stage 2 open, Level 8 best 00:35.1 = v1 35.1987, S rank), b2-05-boards.png (My Runs: S rank 0:35.19). Second Play: 0 converter lines, still one profile, "12 unlocked". Restored: b2-real-save-after-restore.txt 6/6 OK. Converted copy kept at RallyShift/SaveFiles.b2-play-converted-20261202-032149.
Not checked: ghosts and settings in Play (only by the row-1 tests: field-by-field equal); Input in Play (real save has no Input.json); a player build (NEEDS BUILD: one-level Mono player with a v1 save copy, check the log line).
Surprises:
1. Input.json and Achievements.json have the same path in v1 and v2: the v2 file is written over the v1 one (after the whole-file backup). "Old folders untouched" holds for GameSaves/ and the other Global files.
2. The converted data goes into a NEW game profile (new ID), opened at once; v1 manifest fields (created date, last scene) are not carried over.
3. New public library event SaveEventBus.OnSaveSystemStarted.
4. Marker file v1-converted.txt in the save root. Deleting it makes the converter run again and overwrite the Global v2 files with v1 values.
5. On first start Rally's achievements log "No local achievement save yet" before "Local save loaded: 12 unlocked": its own order (all-loaded event before the Achievements file event), not the converter; the file kept its 12.
Decided without you: see DECISIONS-FOR-OWNER.md (pass 2 added 2 lines).
Dialogs pressed: Lab "Scene Backup Detected" -> Keep Backups; Lab "Scene(s) Have Been Modified" (Save A Field) -> Don't Save (-RealClick, took).
Warnings: none new in my files (before 0, after 0).
Repo state: library: only orchestrator files modified (TRAPS.md, WORKFLOW-INBOX.md, ORCH-STATE.md, RUN-LOG.tsv, TICKETS.md) + untracked session folders (B1, B2, A-exit meta): not mine to commit. Rally: owner files (MainMenu.unity, fonts, skybox mats, .slnx) and others' untracked AgentScripts, as before; my work committed. Rally library clone: DebugDataBase.asset (owner) + 2 deleted logs .meta, as before.
