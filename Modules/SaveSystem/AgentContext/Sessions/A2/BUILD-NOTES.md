START-READ: 101k (over START_MAX 80k; system prompt and tools were ~60k before any read)

# A2 builder batch 1 (rows 1-4): build notes

## Built
Upgrade chain for format versions (library, whole file) and data versions (game, per saved object). Public API: `[DataVersion(n)]` and `UpgradeStep<TData>` only. Code in `Runtime/Upgrades/`, hooks in `SaveFileStore`, `LoadedSaveData`, `SaveFileEntry`, `SavedObjectEntry`, `SavePathGenerator`. Docs: two API pages, menu group, GLOSSARY wording. Details in PROGRESS.md "Handover".

## Commits
See the A2 batch 1 commit on library main (one commit).

## Checked
- Row 1 TEST PASS: `FormatUpgradeTests.OlderFormatVersion_RunsEveryStepInOrder_AndLoadsAsTheCurrentFormat`, `..._AfterSaving_IsStoredInTheCurrentFormat`, `MissingFormatStep_...`
- Row 2 TEST PASS: `DataUpgradeTests.OldDataVersion_RunsEveryStepInOrder_AndRestoresTheUpgradedData`, `UpgradedData_IsSavedWithTheCurrentDataVersion`, `MissingStep_LogsOneErrorNamingTheClassAndTheMissingVersion_AndKeepsTheSavedData`
- Row 3 TEST PASS: `FormatUpgradeTests.OlderFormatVersion_CopiesTheOriginalToTheBeforeUpgradeBackup_AndSavingNeverChangesIt`, `DataUpgradeTests.Upgrade_CopiesTheOriginalFileToTheBeforeUpgradeBackup_AndTheLibraryNeverDeletesIt`
- Row 4 TEST PASS: `DataUpgradeTests.StepThatThrows_*` (2), `FormatUpgradeTests.FormatStepThatThrows_*` (2). Message: "The saved data of 'torch' in the save file 'GameProfiles/aaa/Game' is at data version 1 of TorchData, but the upgrade step TorchDataUpgradeStepFrom1To2 (data version 1 to 2) failed: torch step exploded. ... kept in 'Backups/before-TorchData-v1-to-v2/GameProfiles/aaa/Game'."
- All 13 new tests seen failing first (13/13 red), then green.
- Suites: EditMode 432/432, PlayMode 34/34. Compile clean (Lab, Unity 7). Lint: 0 new; old "Runtime/Core has 18 scripts" (A3).
- Warnings: no new warning in touched files; the two my code first added (static array in the store, AppDomain scan) were fixed.

## Not checked
- UNVERIFIED Unity 6.3 and 6.7 compile. Guards used: `#if UNITY_6000_7_OR_NEWER` for `CurrentAssemblies.GetLoadedAssemblies()` (checked it exists in 6.7.0b4 docs), else AppDomain.
- Rule 5 click: store errors name the file key but have no click (the store has no object or settings page), same as the existing store errors.

## Surprises
- A failed data upgrade hits only that one saved object, not the whole file: it keeps its new-game values, its old data stays in the file and is never saved over, and other objects in the same file load. A failed format upgrade hits the whole file: it loads defaults and saving it is refused for the session.
- A file whose format upgrade failed is never saved over this session, so a fixed step in a later build still finds the original.
- Data upgrade backups put the class name in the folder: `Backups/before-PotionData-v1-to-v3/...`.
- Old test `TryRead_DifferentFormatVersion_LogsAWarning` (older file loads as is) now tests a newer file instead; older files go through the chain.
- One Info log line per upgrade, naming the file and the backup copy.
- Saved entries now carry `"dataVersion"` when it is above 1.

## Decided without you
- Data steps work on the JSON of one saved object, not the whole file, because only at restore does the save system know each object's class.
- Steps are found on the first old entry, not at startup, so games with nothing to upgrade pay nothing.
- Two steps from the same version: an error names both, the first is used.

## Repo state
Uncommitted after the commit: `Samples/01 Save A Field/Save A Field.unity` (rewritten by Unity, not by my edits; left for the owner/checker), `AgentContext/Wayfinder/ORCH-STATE.md`, `RUN-LOG.tsv` (orchestrator's), other modules' AgentContext metas (not mine).
