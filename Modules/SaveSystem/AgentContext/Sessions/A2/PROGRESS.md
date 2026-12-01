# A2 builder batch 1 progress

Start size: 101k (over START_MAX 80k). Biggest reads: system prompt and tools (~60k before any read), LoadedSaveData.cs, SaveFileStore.cs, PIPELINE.md.
Base: library main b9366f0.

- [x] 1 Format chain: older format version runs every step in order, loads as current (ctx 248k, all four rows built together)
- [x] 2 Data version 3 with steps 1-2 and 2-3 loads a version 1 file; missing step gives one clear error
- [x] 3 Before-upgrade backup, never deleted
- [x] 4 Throwing step: old file unchanged, defaults, error names file, step, backup; others load

Context reached WRAP_AT (248k) right as row 4 finished, so this batch stops here.

## Handover

**Done (rows 1-4).** Design, so rows 5-7 build on it:
- `Runtime/Upgrades/`: `DataVersionAttribute` and `UpgradeStep<TData>` (the only public parts), `IUpgradeStep`, `UpgradeChain` (runs steps oldest first, stops at the first missing/throwing/non-JSON step), `UpgradeFailure`, `DataUpgrades` (finds `UpgradeStep<>` classes by reflection on first need, per session).
- Format version (whole file): `SaveFileStore.TryReadAndParse` reads typed first; only an explicit older `FormatVersion` in the text runs `FormatUpgradeSteps()` (empty list today). Failure: file loads nothing, its key goes in `keysNotToWrite`, every write to it is refused with an error (`IsWriteAllowed`).
- Data version (per saved object): `SaveFileEntry.DataVersion` ("dataVersion", left out when 1). `LoadedSaveData.TryRestore` calls `DataUpgrades.TryUpgrade` before restoring; `Capture` writes the class's current version. Failure reuses `SaveIdsThatFailedToRestore`: that object keeps new-game values, its old entry stays in the file.
- Data class = `SavedObjectEntry.DataClass`: TData, or the script class for [Save] fields.
- Before-upgrade copy: `SaveFileStore.TryKeepBeforeUpgradeCopy` -> `Backups/before-v<old>-to-v<new>/<key>` (format) or `Backups/before-<DataClass>-v<old>-to-v<new>/<key>` (data). An existing copy is never replaced.

**Next row: 5** (newer file). Seams ready: `SaveFileStore.WarnAboutNewerFormat` (still loads with a warning, as before) should instead add the key to `keysNotToWrite`; the newer-data case in `DataUpgrades.TryUpgrade` already refuses the restore and keeps the entry. Row 6: `GameProfileManifest` and `SaveSystemMetaData` already go through `TryReadAndParse` (they are `IVersionedSaveData` read by the same store); a test with an older-format manifest should pass, check `SaveProfileManager` reads through the store, not storage. Row 7: a Lab sample data class with `[DataVersion(2)]` plus one step, scratch only.

**Open findings:** none known. Lint's "Runtime/Core 18 scripts" is the old A3 finding.

**Uncommitted:** `Samples/01 Save A Field/Save A Field.unity` (Unity rewrote it during the test runs, or before; not mine to commit or revert blind). Run-state files in `AgentContext/Wayfinder` belong to the orchestrator.

## Batch 2 (rows 5-7)
- [x] 5 Newer file: format newer blocks saves (error), other files save; newer data version keeps that object's entry (ctx ~190k)
- [x] 6 Manifest and meta data go through the chain (tests only, code already did)
- [x] 7 Play mode: scratch Health [DataVersion(2)] + step upgraded a v1 file; scratch reverted
