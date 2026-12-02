# Gap 3 checks (file name after a format upgrade), checker, 2026-12-02

Commits checked: `d3140867`, `98f87f8b`. Fix commit by me: `78ee55c0`. This file: next commit.

## 1. Correctness: FAIL as built, PASS after `78ee55c0`
- As built, `SaveFileStore.TryUpgradeFormat` took `FileName` from the last part of the storage key. The key holds a
  cleaned copy of the name (`SavePathGenerator.CleanKeyPart`: anything but letters, digits, `-`, `_` becomes `_`).
  A save file row named `Player Data` is stored as `Global/Player_Data`, so after an upgrade the file was named
  `Player_Data`. `LoadedSaveData.DropFilesNamed("Player Data")` (Reload) and save events compare with the row's name,
  so they still missed it. Same for a game profile ID with such characters.
- Proof: new test `UpgradedFileWithASpaceInItsName_KeepsItsRealName_SoReloadFindsIt` failed on `98f87f8b`:
  `Expected: "Player Data" But was: "Player_Data"`.
- Fix (`78ee55c0`): `LoadedSaveData.GetOrRead` sets `FileName` and `ProfileID` from the `SaveFileAddress` (the save file
  row's real name and game profile) after every read. It is the only runtime reader of `SaveFileData`
  (the Editor `HierarchySavedFileScan` reads entries only). The store's key-based code and the two
  `SavePathGenerator` key-parsing helpers are removed (no other users). Manifest and meta data have no such fields.
- Whatever a step returns no longer matters: the name is set after the chain, from the row. Backup loads use the same
  address, so they get the main file's name.
- `ProfileID` is set the same way but nothing in the runtime reads it; it is only written to disk.

## 2. Tests catch the bug: PASS
- Builder's record: 4 of 478 failed before the fix ("Settings" expected, "SomeClassName" found). Clear.
- After my move the 4 store-level tests read through `LoadedSaveData` (helper `FileNamesSeenAfterReading`). I removed
  the two lines from `GetOrRead` in my copy, recompiled: all 5 identity tests Failed. Restored: FormatUpgradeTests all pass.

## 3. Lab SaveSystem tests: PASS
`unity command test run --mode editor --filter AbstractPixel.SaveSystem.Tests --filter-type Assembly` on `78ee55c0`:
479 passed, 0 failed (478 + my new test).

## 4. Rally Play mode: PASS
- Backup: new `save-backup-gap3chk-20261202-144819` + `.hashes`, 6/6 OK. Real save moved to `SaveFiles.gap3chk-real-aside`;
  test copy = real save + `v1-converted.txt` (Rally's converter does nothing).
- Rally library fetched Lab `main` (objects only), detached at `78ee55c0` (includes `98f87f8b`; tested the fixed code).
- Temporary step 1->2 in `FormatUpgradeSteps()`: DataMap -> Entries (same mapping as CHECKS.md) and
  `FileName = "WrongName"` on purpose.
- Play: `[GAP3CHECK] format step 1->2 ran`, `[SaveSystem] Upgraded the save file 'Global/Achievements' from format
  version 1 to 2...`, `[Achievements] Local save loaded: 12 unlocked, 4 stats.`
- `eval_file` on the session's LoadedSaveData: `names=Achievements read=True || readAfterDrop=False ||
  readAfterReload=True names=Achievements`. So the name is right (not WrongName), dropping by name finds it, and
  `SaveActions.Reload<SaveFiles.Achievements>()` read it again (step ran again, 12 unlocked loaded again).
- Restore: Play stopped, test code removed with `git checkout`, library back on `main` at `606d3c00`, test folder kept as
  `SaveFiles.gap3chk-test-after`, real save moved back, `sha256sum -c save-backup-gap3chk-20261202-144819.hashes`:
  6/6 OK, 6 files. Unity's `B4.meta`, `UpgradeCheck.meta` and empty folders removed. `git status --porcelain` of Rally and
  its library: same as before. Rally compile: 0 errors. No build, no Steam write (Steam sync copied into memory only).

## 5. Code quality (gap 2 `cad75a99`, `c3655adb`; gap 3 `d3140867`, `98f87f8b`): PASS after my changes
- Gap 2: clear. `FirstFormatVersion` named, comments say why the number is read from the text. Tidied: the two test
  constants `NoNumberText` / `NoNumberCopyKey` moved up to the other constants; a doubled blank line removed in
  `SaveFileStore.cs`. Small cost noted, not changed: the text is parsed twice (object and JObject) on each read; clear and cheap enough.
- Gap 3: the builder's code was readable, but parsed the key back into a name, which is a trick and was wrong (row 1).
  Replaced with two plain assignments in the one place that knows the real name. Net: -13 runtime lines, two public
  helpers gone. Tests share one helper instead of repeating the setup.
- No `var`, plain names, no new API, nothing newer than Unity 6.3 used (no guards needed).
- Warnings in touched files (`SaveFileStore`, `SavePathGenerator`, `LoadedSaveData`, `FormatUpgradeTests`): 0 before, 0
  after (`console get --level warn`). The only SaveSystem one is the old UAC1015 in `SaveFileData.cs`, untouched.
