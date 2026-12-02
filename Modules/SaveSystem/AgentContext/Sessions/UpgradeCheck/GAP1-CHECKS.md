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

## 6. Rally dev player build, all three gaps: PASS
- Steam closed first (`steam.exe -shutdown`, owner rule: players only with Steam closed); checked before each launch.
- Rally library at `bd1de6e8` + the same temporary `Gap1CheckStep`. Mono dev build with `BuildOneLevelPlayer.Run ["Dev"]`
  into `Builds/GmDogfood/Dev` (SaveSystem dll 15:18, contains the step). No release build.
- Backup: new `save-backup-gap1row6-20261202-150749` + `.hashes`, 6/6 OK. Test save = real save (v1 Achievements, no FormatVersion) + `v1-converted.txt`.
- Each launch: `Start-Process -FilePath RallyShift.exe -WorkingDirectory Builds/GmDogfood/Dev`, closed with CloseMainWindow.
- Launch 1: step ran once, "Upgraded ... 1 to 2 ... kept in 'Backups/before-v1-to-v2/...'", "Local save loaded: 12
  unlocked, 4 stats". On quit the file stayed v1: Rally saves Achievements only when a stat or unlock changes (see note).
- Launch 2: step ran again (file still v1, expected). Called the game's own `SaveActions.Save<SaveFiles.Achievements>()`
  through the dev player's runtime eval. File became `FormatVersion 2`, `FileName Achievements`, data identical to the
  v1 data (python compare True), sha 0a0b25e5... So the write came only from the gap 1 Changed flag.
- Launch 3: 0 step / Upgraded lines, "Local save loaded: 12 unlocked, 4 stats", file sha unchanged.
- Exceptions: 0 in all three logs. (Run 2 shows `mono_reraise_exception` only as a frame name in the stack a dev build
  prints for every log line; no exception was thrown.)
- Restore: real save back, `sha256sum -c` 6/6 OK, 6 files; test folder kept as `SaveFiles.gap1row6-test-after`.
  Test code removed, library back at `606d3c00`, dev build rebuilt clean (dll 15:25, no `Gap1CheckStep`).
  Rally and library `git status --porcelain`: same as before.
- Side events: the Rally Editor crashed during the code switch; reopened with `unity open`. Its "Recovering Scene
  Backups" dialog was answered Yes (keeps work). Rally already tracks `Assets/_Recovery` (0/1/2.unity, unchanged);
  the new `0 (1).unity` was moved to the session notes folder `rally-scene-recovery-gap1row6/`, out of Rally.

Note (not a bug): in Rally the upgraded Achievements file is written at the game's next save of that file, which happens
only when an achievement or stat changes. Until then each launch runs the format step again (cheap, and the original is
kept). The library does what it promises; whether the game should save once after load is the game's choice.
