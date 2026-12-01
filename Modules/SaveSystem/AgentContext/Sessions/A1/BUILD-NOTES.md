START-READ: 100k (over START_MAX 80k; tools, MCP, system prompt and skills are 60k of it). End: 243k. Batch 1 of 2.

## Built
- `lint_gm.sh --module <Name>` (5 lines). Store writes a file it already read and checked with ONE `storage.Write(key, text, backupKey)`: the swap (`File.Replace` with a backup path / memory copy) makes the backup; no read, no parse. Files it could not check (loaded from backup, unreadable) keep the careful path, which now also uses the one swap.
- SaveAll/Save write the open game profile's manifest only when a key under that game profile was written. Disk swap retry waits: none on Web (`SwapRetryDelaysFor`); a failed swap deletes its `.tmp` and logs one error.
- `SaveFileAddresses` is the one address module (`TryGetAddress(definition, SaveFileTarget, out address, out problem)`); `SaveFileAccess.TryGetKey`/`HasUsableScene` deleted, replaced by a 10-line lookup that logs the module's problem. `SaveFileTarget` now holds ids/names, not handles. `AddressOf` deleted. `SaveActivity` recording is `#if UNITY_EDITOR`.

## Commits
3eb087b (step 0), f931822 (rows 1-4). Diff b403885..f931822.

## Checked
- Row 1 TEST PASS: `WriteOnceTests.SaveAll_WithOneChangedFile_WritesItOnce_KeepsThePreviousTextAsItsBackup_AndNeverReadsItAgain` (counting adapter `WritePath/CountingStorage.cs`). Seen failing first (backup was a 2nd write).
- Row 2 TEST PASS: `WriteOnceTests.SaveAll_WithNothingChanged_WritesNoFileAtAll_ManifestIncluded`, `..._WithOnlyAGlobalFileChanged_LeavesTheGameProfileManifestAlone`, `..._WithAGameProfileFileChanged_WritesTheManifestOnce`. First two seen failing.
- Row 3 TEST PASS: `SwapFailureTests` (2 tests). Code was written before the test ran, so not seen failing. Grep: `Runtime` has one `Thread.Sleep` (`DiskStorageService.cs:220`), reached only when the retry list is not empty; empty on WebGLPlayer.
- Row 4 TEST PASS: `SaveFileAddressTests` (6 tests: each wrong combination, same text through SaveStorage and the session). Seen failing only as a compile error (API did not exist).
- Storage contract: 2 new tests (backup swap, Disk and Memory). EditMode suite: 412/413; the 1 failure is not from this work (Not checked 1).
- Compile clean in the Lab (no CS warning in touched files). Lint `--since b403885 --module SaveSystem`: 3 old findings only (Not checked 2).

## Not checked
1. UNVERIFIED `GlossaryData_MatchesGlossaryMd` fails, NEW: plan commit b403885 edited GLOSSARY.md without regenerating `assets/glossary-data.js`. Steps: Tools > External Project Tools > Save System > Update Glossary Data, rerun, commit.
2. Lint old findings for A3: `SaveSystemTests.cs` 418 lines (I added 1 line to a manifest test, was 417); `Runtime/Core` and `Tests/EditMode/Core` hold 18 scripts each.
3. UNVERIFIED PlayMode and sample tests not run; Unity 6.3/6.7 compile not run (no new API used). Row 6 (PLAY) is batch 2.
4. NEEDS BUILD: the Web path (no waits) is checked by test only; no WebGL build.

## Surprises
- Manifest (last saved time, playtime, last scene) is no longer written by a SaveAll that changed only Global files or nothing; playtime keeps counting and lands on the next game profile write. Three old tests now register a game profile object before SaveAll.
- SaveStorage error texts changed wording: "SaveStorage.ReadText<X>: The save file 'Y' ..." (file name, not class name); null SceneField and empty SceneField now give one shared message.
- A Scene save file with no scene name no longer throws inside load recording (`SaveSessionEvents.RecordLoads` skips the read). The per-frame "no scene name was given" log in a nameless scene (TRAPS.md) may be gone; not checked.
- A failed disk write now deletes its `.tmp` file; disk error text adds "no other program has the file open".

## Decided without you
- Backup key passed through `IDataStorageService.Write(key, text, backupKey = null)` instead of a new method (least code; 2 test fakes updated).
- Manifest and SaveSystemMetaData writes still use the careful path (one read + parse + one swap): not in the rows.

## Repo state
Library main f931822. Uncommitted, not mine: `AgentContext/Wayfinder/{ORCH-STATE.md,RUN-LOG.tsv,mega-A.md,tickets/A1,A2}` (orchestrator), many untracked `AgentContext/**.meta` (Unity, pre-existing). Mine, left for the orchestrator: `AgentContext/Sessions/A1/` (these notes, PROGRESS.md).
