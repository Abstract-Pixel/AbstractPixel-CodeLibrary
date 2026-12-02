# Gap 3 build notes (file name after a format upgrade)

Change: `SaveFileStore.TryUpgradeFormat` now sets `FileName` and `ProfileID` of an upgraded `SaveFileData` from the key
it loaded (new `SavePathGenerator.GetFileNameFromKey` / `GetGameProfileIdFromKey`), after the chain and before
parsing. A step can't get them wrong. Backup loads use the main key. Manifest and meta data have no such fields, so
they are untouched. Steps need not return anything special: docs had no text on this, so no doc change.

Tests (FormatUpgradeTests, written first): global, game profile, scene and backup-load; each with a step that sets a
wrong FileName and drops ProfileID. Before the fix: 4 of 478 failed ("Settings" expected, "SomeClassName" found).
After: all pass (478 passed, 0 failed).
Events and Reload read `file.Data.FileName` (LoadedSaveData), so a correct FileName on the loaded data is what they need;
no separate event test was added.
Gap 1 (write back) not touched.

## Quality pass (owner's extra rules)
- Warnings in the touched files (SaveFileStore, SavePathGenerator, FormatUpgradeTests), read after compile with
  `unity command console --level warning` and the recompile output: before 0, after 0. (The only warnings are older ones in
  Samples tests, not touched.)
- Reread the diff as a stranger. Simplified: moved the inline FileName/ProfileID block into the small method
  `SetFileIdentityFromKey`; replaced the `?:` in `GetGameProfileIdFromKey` with a plain `if`; `StartsWith` now uses
  `StringComparison.Ordinal` (no culture surprises). Tests rerun: 478 passed, 0 failed.
