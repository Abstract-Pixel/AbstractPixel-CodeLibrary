# Gap 1 checks (format-upgraded file written back), checker, 2026-12-02

Commit checked: `c404406f`. My commit: `bd1de6e8` (glossary data, 2 edge-case tests). This file: next commit.

## 1. Correctness: PASS
- `SaveFileStore.TryUpgradeFormat` adds the key to `keysUpgradedWhenRead` only after a successful upgrade;
  `WriteOver` (the one write path) removes it after a successful write. `LoadedSaveData.GetOrRead` sets `Changed`
  from `IsStoredInOlderFormat`. Tests: next Save writes the current FormatVersion, next load runs no step,
  `Backups/before-v0-to-v2/...` holds the original, a current-format file and a missing file are not marked changed.
- Edge cases, new tests by me (`FormatUpgradeWriteBackTests`):
  - `FormatStepThatThrows_FileIsNotMarkedChanged_AndStaysAsItWas`: one error naming the step's message, nothing
    marked changed, the file on disk keeps its old text after WriteChanged.
  - `UpgradedFile_ReadTwiceBeforeSaving_IsStillWrittenOnce_AndKeepsTheFirstBackup`: two loads, then Save: file at v2,
    the before-upgrade copy is still the original, the next load marks nothing changed.

## 2. Tests catch the bug: PASS
Set `Changed = false` in `GetOrRead` in my copy, recompiled: `IsMarkedChanged`, `AfterSaving_IsStoredInTheCurrentFormat`,
`AfterSaving_RunsNoFormatStepOnTheNextLoad` failed (plus my two-reads test). These are the three that prove the bug.
The other three pass without the fix, as they should (they guard against marking too much). Fix restored.

## 3. Full suite: PASS after my fix (FAIL as built)
- As built: 484/485. `SaveSystemDocsTests.GlossaryData_MatchesGlossaryMd` failed: the builder edited GLOSSARY.md but did
  not regenerate `Documentation/assets/glossary-data.js`. The build notes' "485/485" was not true.
- Fixed (`bd1de6e8`): ran Tools > External Project Tools > Save System > Update Glossary Data. Now 487 passed, 0 failed.

## 4. Rally Play mode, all three gaps: PASS
- Backup: new `save-backup-gap1chk-20261202-145740` + `.hashes`, 6/6 OK. Real save moved aside; test copy = real save + `v1-converted.txt`.
  Real `Global/Achievements.json` is v1 (DataMap) with NO FormatVersion.
- Rally library detached at `bd1de6e8` (has `c404406f`). Temporary `Gap1CheckStep` 1->2 (DataMap -> Entries, same mapping
  as CHECKS.md Q1, and `FileName = "WrongName"` on purpose).
- Play 1: `[GAP1CHECK] format step 1->2 ran` once, `Upgraded the save file 'Global/Achievements' from format version 1
  to 2 ... kept in 'Backups/before-v1-to-v2/Global/Achievements'`, `Local save loaded: 12 unlocked, 4 stats.` (gap 2:
  no FormatVersion read as 1).
- File on disk right after: `FormatVersion: 2`, `FileName: Achievements` (gap 3), Entries data identical to the v1
  DataMap data (python compare: True). So the game changed nothing; the write came from gap 1's Changed flag.
- `SaveActions.Reload<SaveFiles.Achievements>()`: "Local save loaded: 12 unlocked, 4 stats", no step (gap 3 + gap 1).
- Play 2: no GAP1CHECK, no Upgraded line; file sha f2ea575c... unchanged (gap 1).
- Note: Steam was open (Editor Play, same as earlier checkers). Log: "0 sent to Steam". No build, no player.
- Restore: test code removed, library back at `606d3c00`, Unity's orphan .meta files from the newer commit removed,
  test folder kept as `SaveFiles.gap1chk-test-after`, real save moved back, `sha256sum -c` 6/6 OK, 6 files.
  `git status --porcelain` of Rally and its library: same as before. Rally console errors: 0.

## 5. Code quality: PASS, no runtime changes by me
- Small and readable: one set, one query (`IsStoredInOlderFormat`), one assignment. Names plain; comments say why.
- No duplicate code: the before-upgrade copy is the shared `TryKeepBeforeUpgradeCopy` that `DataUpgrades` also uses.
  Clearing happens in `WriteOver`, the single write path, so no second "written" bookkeeping.
- No `var`, no API newer than Unity 6.3 (no guards needed). Warnings in touched files: 0.
- Changed: added the two edge-case tests, refreshed the generated glossary data.
- Noted, not changed: a key read by a store without a later write stays in the set for the session; harmless (tiny set,
  cleared on write).
