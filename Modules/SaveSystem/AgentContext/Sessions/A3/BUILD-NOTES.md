# A3 batch 1 build notes (rows 1, 2, 3, 4, 8)

## Built
Public API trim (see API-BEFORE.md / API-AFTER.md), cut list, SaveAll's OnSaveCompleted only for written files,
SaveStorage.EditSavedObject for the Settings toolbar, module README with Quick start, API doc pages updated.

## Commits
- library `6a488d3` A3: smaller daily save API, cut list, OnSaveCompleted only for written files

## Checked
- Row 1 TEST PASS: PublicApiShapeTests (4 tests); Lab compile clean (console groundTruth 0 errors) for SaveSystem, Editor, Tests, Samples, Settings.Editor.
- Row 2 TEST PASS: SaveCompletedTests.SaveAll_FileWithNothingNewToWrite_RaisesNoSaveCompleted, SaveEventBusTests.SaveAll_DoesNotTellAFileWithNothingNewToWrite.
- Row 3 TEST PASS: SaveStorageTests.EditSavedObject_ChangesTheMatchingObject_AndWritesTheFile, EditSavedObject_NoObjectMatches_ReturnsFalse_AndWritesNothing; `InternalsVisibleTo("AbstractPixel.Settings.Editor")` removed, Settings.Editor compiles.
- Row 4 PLAY (open only): all 9 sample scenes and Assets/Resources/SaveSystemConfig.asset opened by script eval after a console clear: 0 errors, 0 warnings. No scene used the removed `MonoSaveActions.Save`; sample 02 still calls `SaveAll`.
- Tests: EditMode 442/442, PlayMode 34/34.
- Row 8 LOOK: prepared (README Quick start 8 code lines, XML summaries on every public member in PublicAPI). The checker marks it.

## Not checked
- Tests were written before the code, but I ran them only after both, so I did not see each new test fail first.
- Sample tests: `AbstractPixel.SaveSystem.Samples.Tests` matched no EditMode tests; not run as PlayMode either. UNVERIFIED.
- Lint: `lint_gm.sh --since HEAD~1` said "no scripts to check". Full lint is row 6 (batch 2).
- Unity 6.7 and Rally 6.3 compile: not run. Only optional parameters were added (C# 4), so no version risk seen. UNVERIFIED.
- No sample was pressed through its IMGUI buttons (no agent tool can).

## Surprises
- SaveAll no longer fires OnSaveCompleted (so MonoSaveActions OnSaved) for a file with nothing new. A "Saved" label on a Save All button stays quiet when nothing changed. Save<TFile> still always fires.
- Any assembly calling SaveStorage now needs a reference to AbstractPixel.Core (the optional SceneField). Added to the Samples asmdef (Save rule 4: needed for SaveStorage's optional scene argument). Game code is fine: Core is auto-referenced.
- Lab config asset still has stale `EncryptFile: 0` lines; Unity ignores them and drops them on next save. Lab file, not touched.

## Decided without you
- SaveStorage has 4 file calls plus EditSavedObject (row 3 needs a public call; the ticket's "4 methods" counted the old file calls).
- EditSavedObject edits in place (Func returns true for the matched object): the toolbar both reads and writes, so a read-only call would still need internals.
- Kept 2 Register forms (ISavable<T> and object): one form would need runtime reflection to find ISavable.
- FileExtension keeps json and txt (only the obsolete values were on the cut list).
- A null scene now means "no scene", so NullSceneField_LogsOneError was removed (SceneFileWithNoScene covers it); SaveLocationTests.DefaultConfigAsset test removed with the stray asset it read. Two old tests that asserted "SaveAll always tells every file" were turned to the new rule.

## Repo state
Uncommitted after commit: ORCH-STATE.md, RUN-LOG.tsv (orchestrator's), A2 `.meta` files (not mine), A3 session notes (orchestrator commits them).
