# Gap 2 checks (missing FormatVersion = 1), checker, 2026-12-02

Commit checked: `cad75a99`. Fix commit by me: `c3655adb` (glossary-data.js refresh).

## 1. Diff review: PASS
- `TryReadAndParse` now takes the number from the file text, so a missing number no longer looks current (the parsed
  object's field defaults to 2). `TryReadStoredFormatVersion` defaults to `FirstFormatVersion` = 1. Clear names, comments
  say why.
- New files: `SaveFileData`, `GameProfileManifest`, `SaveSystemMetaData` all default `FormatVersion` to current, and
  `SaveJson` ignores only nulls (not defaults), so every written file has the number. Test `NewFile_IsWrittenWithTheCurrentFormatVersion` guards it.
- No step from 1 (library list is empty today): `TryUpgradeFormat` logs one error naming the file, the step and the
  before-upgrade copy, returns false (nothing loaded), and blocks writing the key. No silent empty load.
- No test or fixture writes v2-shaped text without the number: the only hand-written save text in tests is in
  `FormatUpgradeTests.cs`, and the old-shape texts there are meant to be v1. The suite passes, so no fixture relied on
  "missing = current".
- Small problem found and fixed: `GLOSSARY.md` was edited but `Documentation/assets/glossary-data.js` not refreshed,
  so `SaveSystemDocsTests.GlossaryData_MatchesGlossaryMd` failed (473/474). Ran the menu item
  Tools > External Project Tools > Save System > Update Glossary Data; committed `c3655adb`.

## 2. Tests catch the bug: PASS
`SaveFileStore.cs` set back to `cad75a99~1` in my copy only, recompiled, ran the 3 new tests:
- `FileWithoutFormatVersion_CountsAsFormatVersionOne_AndRunsTheStepFromOne`: Failed, `Expected: 1 But was: 0` (step never ran).
- `FileWithoutFormatVersion_AndNoStepFromOne_KeepsTheFile_LogsAnError_AndIsNotSavedOver`: Failed, `Expected: False But was: True`
  (loaded as empty) and the expected error never came.
- `NewFile_IsWrittenWithTheCurrentFormatVersion`: Passed. Expected: it guards new files, not the bug.
Fix restored with `git checkout`, diff empty.

## 3. Lab SaveSystem tests: PASS
`unity command test run --mode editor --filter AbstractPixel.SaveSystem.Tests --filter-type Assembly`
after `c3655adb`: 474 passed, 0 failed (before it: 1 failed, the glossary test above).

## 4. Rally Play mode: PASS
- Rally library fetched Lab `main` (objects only) and was detached at `cad75a99` (a straight descendant of `606d3c00`;
  only SaveFileStore.cs, its tests and notes differ). Recompile: 0 errors.
- Backup: new `save-backup-gap2chk-20261202-143829` + `.hashes`, 6/6 OK. Real save moved to
  `SaveFiles.gap2chk-real-aside`.
- Test folder: `Global/Achievements.json` = real v1 file (sha 95661142...), plus `v1-converted.txt`.
- `editor_play`. Console:
  `[SaveSystem] The save file 'Global/Achievements' is at format version 1, but there is no upgrade step from format version 1 to 2. The file was not loaded, so its data starts from defaults this session, and it is not saved over, so a fixed upgrade step can still load it. The file as it was is also kept in 'Backups/before-v1-to-v2/Global/Achievements'. Update the Abstract Pixel Library, or report this file to its makers.`
- After Play the file sha was still 95661142... (untouched); before-upgrade copy written.
- Note: Rally's achievements then started fresh and copied 16 unlocks from Steam into memory ("0 sent to Steam").
  That is Rally's normal Steam sync, not a save write; the file stayed untouched.
- Test folder kept as `SaveFiles.gap2chk-test-after`.

## Restore
- `editor_stop`, real save moved back, `sha256sum -c save-backup-gap2chk-20261202-143829.hashes`: 6/6 OK.
- Rally library back on `main` at `606d3c00`. Unity had made `B4.meta`, `UpgradeCheck.meta` and empty folders while on the
  newer commit; removed. `git status --porcelain` of Rally and its library: same as before. Rally recompile: 0 errors.
