# A1 progress (builder batch 1: step 0, rows 1-4)

Start size: 100k (START_MAX 80k: over. Biggest: system tools 23k, MCP tools 15k, system prompt 12k, skills 10k, then TRAPS.md, lint_gm.sh, PIPELINE.md).
Base: b403885

- step 0: lint `--module`: done, 3eb087b
- row 1: write once: PASS (TEST), f931822, ctx 243k
- row 2: nothing changed writes nothing: PASS (TEST), f931822, ctx 243k
- row 3: Web has no sleep: PASS (TEST), f931822, ctx 243k
- row 4: one address module: PASS (TEST), f931822, ctx 243k
- row 5: file format setting: PASS (TEST), 5aba36a + 460da81, ctx 122k
- row 6: Together sample PLAY: UNVERIFIED for real clicks (no sample named Together); sample 01 two Plays restored, stills a1-play-phase1/2.png, ctx 174k
- row 7: timing: PASS (TEST, explicit), 24374cd, before 83.43 ms, after 56.12 ms, ctx 174k

Rows 1-4 were built in one go and measured once at the end (243k), close to WRAP_AT 250k.

## Handover

Done: step 0 and rows 1-4, committed (3eb087b, f931822). Nothing uncommitted from this batch.

Next: row 5 ("Save file format" setting). Where it goes:
- `Runtime/Serialization/SaveJson.cs` picks indented or compact text. `SaveFileStore.TrySerialize` is now the one place
  the store turns data into text, so the setting only needs to reach `SaveJson` (built in `SaveStartup`/`SaveSession`).
- Tests for row 5 can live in `Tests/EditMode/WritePath/` (3 scripts there, room for 5 more).

For row 7 (timing): `Tests/EditMode/WritePath/CountingStorage.cs` counts writes and reads per key; a disk run needs
`DiskStorageService(tempFolder, FileExtension.json)`. The "before" number needs the old code: check out b403885's
`Runtime/Storage` + `Runtime/Core` in a worktree, or time it on that commit first.

Open findings:
1. `SaveSystemDocsTests.GlossaryData_MatchesGlossaryMd` fails (NEW to `check_known_failures.sh`). Cause: the plan
   commit b403885 changed `GLOSSARY.md` without regenerating `assets/glossary-data.js`. Steps: run
   Tools > External Project Tools > Save System > Update Glossary Data, rerun that test, commit the js file.
2. Lint (`--since b403885 --module SaveSystem`): 3 old findings the plan leaves for A3. `SaveSystemTests.cs` is now
   418 lines (was 417; one line added to a manifest test), and the `Runtime/Core` and `Tests/EditMode/Core` folders
   have 18 scripts each.
3. PlayMode and sample tests were not run in this batch (row 6 covers Play mode).

## Batch 2 (rows 5-7)
Start size 97k. Done. No handover needed. Open finding 1 was fixed by the orchestrator (3e90eb4): docs tests pass.
