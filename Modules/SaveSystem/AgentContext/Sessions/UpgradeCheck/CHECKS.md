# Upgrade check (verifier, 2026-12-02)

Rally Editor 6000.3.15f1, Rally library checkout 606d3c00 (Rally's `LocalPackages/AbstractPixelLibrary`).
All test code was temporary, in Rally's library checkout only, and is gone (see Discard).

## Two chains in the library
- **Format chain** (file level): `SaveFileStore.TryReadAndParse` -> `TryUpgradeFormat`, steps from `FormatUpgradeSteps()`
  (internal, empty list today, games can't add). Runs on the whole file text, knows nothing of the key.
- **Data chain** (object level): `DataUpgrades.TryUpgrade`, game steps `UpgradeStep<TData>` + `[DataVersion(n)]`.
  Runs on one entry's `data` inside a v2 file.

## Safety
- Backup: `save-backup-upgcheck-20261202-135948` + `.hashes` (6 files), `sha256sum -c` all OK before the runs.
- Real save moved to `SaveFiles.upgcheck-real-aside`, test copies used, moved back at the end.
- Test copies kept: `SaveFiles.upgcheck-q1-after`, `-q2-after`, `-q2fail-after`, `-q1save-after`.
- Every test folder had `v1-converted.txt`, so Rally's own V1 converter did nothing and only the library worked.

## Q1: v1 -> v2 through the library format chain (Global/Achievements.json)
Temporary change in `SaveFileStore.cs`:
1. `TryReadStoredFormatVersion`: missing `FormatVersion` -> 1 (was: current = 2), and the early return uses that number
   instead of `content.FormatVersion` (the field's default is 2, so a v1 text looked current).
2. `FormatUpgradeSteps()` returned one step 1->2: DataMap `"X GameObject #[a]" / "Y Component #b"` -> Entries `"a/b"`
   `{ name: "X/Y", data }` (same mapping as Rally's converter).

Test folder: `Global/Achievements.json` = copy of the real v1 file (sha 95661142...) + marker. `editor_play`. Console:
- `[UPGCHECK] library format step 1->2 ran`
- `[SaveSystem] Upgraded the save file 'Global/Achievements' from format version 1 to 2. The file as it was is kept in 'Backups/before-v1-to-v2/Global/Achievements'.`
- `[Achievements] Local save loaded: 12 unlocked, 4 stats.`

`unity command eval` `Achievements.LocalRecord.Data`: `CRASH_50,DIED_TO_BOMB,FINISHED_A_LEVEL,FINISHED_LAST_LEVEL,FIRST_REVERSE,F_RANK,NO_BRAKE_FINISH,NO_DAMAGE_FINISH,STAGE_1_CLEARED,STAGE_2_CLEARED,STAGE_3_CLEARED,TOP_SPEED | crash_count=50,damage_taken=775,death_count=5,recover_count=18` = the v1 file exactly. **PASS.**

Then `SaveActions.Save<AbstractPixel.SaveSystem.SaveFiles.Achievements>()` -> file on disk still v1 text (DataMap).
Next Play: chain ran again (2 lines), values again 12 unlocked, crash_count=50. See BUG-LIST 1.

### Without the temporary change (today's library)
A v1 file at a v2 path has no `FormatVersion`, reads as a v2 file with zero entries (the field default is 2), and loads
silently as empty. Rally is safe only because its converter runs first. See BUG-LIST 2.

### Answer
- **Can upgrade** (same path in v1 and v2): `Global/Achievements.json` (proven), `Global/Input.json` (same shape and
  path; real save has none, not run).
- **Can't**: every moved or renamed file: `Global/SettingsProfile.json` -> `Global/Settings.json`,
  `GameSaves/SaveProfiles/GameProfile<id>/*` (Profile, Ghosts, manifest) -> `GameProfiles/<id>/...`, and
  `SystemMetaData.json` -> `SaveSystemMetaData.json`. Why: the chain runs inside the read of one v2 key. It never looks
  at an old path, and a step gets only text, not the key, so it can't know which file it has either.
- **Small change that would cover moved files** (not built): a library list of moves, `(oldKey -> newKey, fromFormat)`.
  In `TryReadChecked`, when the new key and its backup are missing and the old key exists: read the old text, run the
  format chain, keep the old text as the before-upgrade copy, write the result under the new key, and leave the old
  file in place (or move it to Backups). Also pass the key to the format step (`Upgrade(string key, string text)`) and
  set `FileName` from the key after an upgrade, so `OnSaveCompleted`/`Reload` find it (B2 bug 1). Needs fix 2 below too.
  Rally's merges (one v1 profile into several v2 files) still need game code; that stays the converter's job.

## Q2: Settings v2 -> data version 3 (data chain)
Temporary change in the library `Modules/Settings/Runtime/Data/SettingsDTO.cs`: `[DataVersion(3)]`, steps
`UpgCheckSettingsFrom1To2` (adds `IntegerSettings.UpgCheckStep1`) and `UpgCheckSettingsFrom2To3` (adds
`BooleanSettings.UpgCheckAddedV3`; throws when `SaveFiles/upgcheck-throw.txt` exists). Settings was at data version 1,
so 1 -> 3 runs two steps.

Test file: `Global/Settings.json` from `SaveFiles.b2check-converted-20261202-033148` (v2 file, no dataVersion = 1),
sha 0f3bd977...

1. Play: `[UPGCHECK] Settings step 1->2 ran`, `[UPGCHECK] Settings step 2->3 ran` (once each), then
   `[SaveSystem] Upgraded the saved data of 'aee16383-.../27e1748e-...' in 'Global/Settings' from data version 1 to 3 of SettingsDTO. The file as it was is kept in 'Backups/before-SettingsDTO-v1-to-v3/Global/Settings'.`
2. Values: `eval_file` `SettingsManager.Instance.CaptureData()` vs the file: 12 int, 15 float, 4 bool all equal
   (e.g. FrameRateLimitSetting=4, RenderScaleSetting=1.1, FOVSetting=70, GamepadXSensitivitySetting=1.25,
   AdaptiveTriggersSetting=True). The two added keys don't show in CaptureData: SettingsManager rebuilds the DTO from
   its known settings only. Expected for this test field, not a bug.
3. `SaveActions.Save<AbstractPixel.SaveSystem.SaveFiles.Settings>()`: file rewritten (sha 3ac33c26...), entry has
   `"dataVersion": 3`, normal `Backups/Global/Settings.json` made.
4. Second Play: 0 UPGCHECK/Upgraded lines, file sha unchanged. **PASS.**
5. Failure: fresh copy + `upgcheck-throw.txt`. Error:
   `[SaveSystem] The saved data of '...' in the save file 'Global/Settings' is at data version 1 of SettingsDTO, but the upgrade step UpgCheckSettingsFrom2To3 (data version 2 to 3) failed: UPGCHECK planned failure. The object keeps its new-game values, and its saved data is kept in the file and isn't saved over. Fix UpgCheckSettingsFrom2To3. The file as it was before the upgrade is kept in 'Backups/before-SettingsDTO-v1-to-v3/Global/Settings'.`
   After an explicit Save the file sha was still 0f3bd977... (untouched); before-upgrade copy present. **PASS.**

Note: my first two Save calls failed to compile (`SaveFiles` needs `AbstractPixel.SaveSystem.`); fixed, results above
are from the working calls.

## Discard
- Rally library: `git checkout -- Modules/SaveSystem/Runtime/Storage/SaveFileStore.cs Modules/Settings/Runtime/Data/SettingsDTO.cs`.
- `git status --porcelain` of Rally, Rally library and Lab diffed against snapshots taken before: identical
  (only this folder is new in the Lab library). Rally recompiled clean (0 errors). No files created in code folders.

## Real save
Moved back; `sha256sum -c save-backup-upgcheck-20261202-135948.hashes`: 6/6 OK, 6 files.
