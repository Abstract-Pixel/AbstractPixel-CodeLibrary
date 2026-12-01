# Ticket A1: write each changed file once, one address module, readable files setting

Tier: big. Models: builder batch 1 Opus medium (already running), batch 2 Sonnet medium (owner, 2026-12-01: Opus only when really needed); checker Sonnet high. Batches: rows 1-4, then rows 5-7.
Estimate: 4 weekly points. Why not the default models: the write path guards every player's saved data (feature-run "Models": saved data).

## Why
Every save today reads, re-parses and writes each changed file twice with sleep retries, and rewrites the profile file
even when nothing changed. Two modules also hold the rules for where a file lives, so a rule change must be made twice.

## What you will see
A developer sees nothing new in the Editor except one setting on the save config: "Save file format" with Auto, Always
readable and Always compact. Saving feels the same, but each changed file is written once and nothing is written when
nothing changed. In the Editor the files are still indented; in a release build they are one compact line.

## Defaults and side effects
- "Save file format" defaults to Auto: readable in the Editor and development builds, compact in release builds. confirmed by owner
- The backup of the previous file is now made by the same swap as the write (`File.Replace` with a backup path), so a
  backup exists after every successful write, as before. assumed
- The game profile manifest is written only when a file in that game profile was written. assumed
- No sleep retries on Web builds (single thread); on other platforms the retry stays but is bounded as today. assumed

## Preconditions
- Lab library on `main`, clean apart from the owner's files and `Modules/SaveSystem/AgentContext/`.
- Lab Editor open and compiled with 0 errors.

## Reuse
- `IDataStorageService`, `DiskStorageService`, `MemoryStorageService` (storage adapters, keep them).
- `LoadedSaveData` already holds the last read and checked text: the store must use it instead of reading again.
- `SavePathGenerator` (key building).
- `GameManagement/AgentContext/Tools/lint_gm.sh` (extend with `--module`, do not copy).

## Read first
- Architecture report candidates 1 (write once) and 2 (address module): `.claude/architecture-reviews/architecture-review-2026-12-01-save-system.html`
- `Runtime/Storage/SaveFileStore.cs`, `Runtime/Storage/DiskStorageService.cs` (lines 221-389), `Runtime/Core/SaveSession.cs` (FinishSave), `Runtime/Serialization/SaveJson.cs`
- `Runtime/Core/SaveFileAddresses.cs`, `Runtime/Storage/SaveFileAccess.cs` (TryGetKey, HasUsableScene)

## Rules that bite
- PIPELINE.md "Save rules" 1, 2, 4, 7. Tests first for every row below (CLAUDE.md "Tests first, for logic").
- Tests use `MemoryStorageService` or a temp folder; never `persistentDataPath`.
- `SaveActivity` recording that builds JSON only for the Editor previewer goes behind `#if UNITY_EDITOR`.
- Step 0: `lint_gm.sh --module <Name>` in at most 30 lines; then lint with `--module SaveSystem`.

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | SaveAll with one changed file: one durable write and one swap for that file, previous text ends up as its backup, no second read or parse | TEST | test name (counting storage adapter) |
| 2 | SaveAll with nothing changed writes no file at all, manifest included | TEST | test name |
| 3 | A Web build path has no `Thread.Sleep` and no retry wait; a failed swap reports one clear error instead | TEST | test name, grep of Runtime for `Thread.Sleep` |
| 4 | One address module turns save file + optional game profile + optional scene into a key; the session and `SaveStorage` both use it; every wrong combination gives the same error text from both paths | TEST | test names; `SaveFileAccess.TryGetKey` deleted or one line |
| 5 | "Save file format" setting: Auto, Always readable, Always compact give indented or compact JSON as stated | TEST | test name |
| 6 | Sample 01 "Save A Field" and sample 03 "Save Slots And Continue" save and restore in Play mode after the change (there is no "Together" sample; fixed by the orchestrator) | PLAY | stills, log lines |
| 7 | Time of one SaveAll with 10 changed files, before and after, in the Editor (Stopwatch, 5 runs, median) | TEST | numbers in BUILD-NOTES.md |

Angles for PLAY rows: enter Play twice with domain reload off.

## Stale if
`Modules/SaveSystem/Runtime/Storage/**`, `Runtime/Core/SaveSession.cs`, `Runtime/Serialization/**`
