# Upgrade check: bugs logged, not fixed

Found in Rally Play mode 2026-12-02 (CHECKS.md). None can hurt a player today: the library ships no format steps.

1. **(FIXED in gap 1 build) A format-upgraded file is never written back.** `SaveFileStore.TryUpgradeFormat` upgrades in memory only, and
   `LoadedSaveData.Capture` sees the data as unchanged (same entries, same dataVersion), so `Save` skips the file.
   Old text stays on disk; the chain runs again on every load. Proven: v1 Achievements, explicit Save, next Play
   upgraded again. Fix idea: mark the loaded file Changed (or write it once) when the read upgraded the format.
   Not a few lines: crosses SaveFileStore -> LoadedSaveData and needs its own tests.
2. **A file without `FormatVersion` counts as the current format.** `SaveFileData.FormatVersion` defaults to 2 and
   `TryReadStoredFormatVersion` defaults to current, so a v1 text at a v2 path (Achievements, Input) loads as an empty
   v2 file, silently. Rally is safe only because its converter runs first. The comment says every file since v2 has
   the field, so "missing = 1" seems right, but that is a design change; owner decision.
3. **`FileName` is not set after a format upgrade.** `TryUpgradeFormat` keeps whatever the step returns. Same effect
   as B2's converter bug 1 (events and Reload can't find the file). Matters once format steps exist.

## Owner decision 2026-12-02
- Fix all three. One builder and one checker per gap, run one after another (same files).
- Gap 2 rule: a file with no `FormatVersion` is format version 1.
- Order: gap 2, then gap 3, then gap 1 (gap 1 builds on the other two).

## Gap 3 check 2026-12-02
- Gap 3 fixed. The checker found the built fix named the file from the cleaned key ("Player Data" -> "Player_Data");
  moved to `LoadedSaveData.GetOrRead` (`78ee55c0`). See GAP3-CHECKS.md. Gap 1 still open.

## Gap 1 check 2026-12-02
- Gap 1 fixed and checked (GAP1-CHECKS.md). Found the glossary data not regenerated; fixed in `bd1de6e8`. All three gaps pass end-to-end in Rally Play mode. No open bugs.
