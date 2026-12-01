# Ticket A2: migration chain, format and data versions

Tier: big. Models (orchestrator judgement, 2026-12-01): builder batch 1 (rows 1-4: the chain, backups, a failing step) Opus medium because a wrong design here corrupts every future game's saves; batch 2 (rows 5-7) Sonnet high; checker Sonnet high. Batches: rows 1-4, then rows 5-7.
Estimate: 6 weekly points. Why not the default models: rules many games depend on and player data that must never be lost.

## Why
`SaveFileStore.Migrate` is an empty stub, so any change to the file layout or to a game's saved class breaks old saves.
The owner wants every future update, in Rally or any later game, to upgrade old files on load without corrupting them.

## What you will see
A game developer who changes the shape of a saved class marks the class with its new data version and adds one small
upgrade step class that rewrites the old text. Old files load upgraded. Before any upgrade, the original file is copied to
`Backups/before-v<old>-to-v<new>/`. If a step fails, the old file is left untouched, that file starts from defaults, and the
Console says which file, which step, and where the backup is. A file from a newer game version is never overwritten.

## Defaults and side effects
- Format version: the library's own file layout. The library upgrades it; games never write steps for it. confirmed by owner
- Data version: per saved data class, default 1 when the class has no mark. A game adds one upgrade step per change. confirmed by owner
- Backups made before an upgrade are never deleted automatically. confirmed by owner
- A failed step: that one file uses defaults, the old file stays on disk, the rest of the save loads. confirmed by owner
- A newer file: saving that file is blocked for the session with an error; other files save normally. confirmed by owner
- Steps run on the raw JSON (text in, text out) before the text becomes typed data. assumed
- Upgrade steps are found by reflection once at startup (like the existing save file class lookup), not registered by hand. assumed

## Preconditions
- A1 closed (its address module and store changes are the base).

## Reuse
- `Runtime/Data/IVersionedSaveData.cs` and the `FormatVersion` field already written in every file.
- `[Save(Formerly=...)]` for renamed fields stays; the chain is for anything a rename cannot express.
- The `Backups/` and `Unreadable/` folders and their code in `SaveFileStore.cs:72-130`.
- `SaveFileLookup` startup reflection pattern for finding the step classes.

## Read first
- Architecture report candidate 4 and "Patterns" (chain of upgrade steps).
- `Runtime/Storage/SaveFileStore.cs` (TryReadAndParse, Migrate at 451-457), `Runtime/Data/IVersionedSaveData.cs`
- `SAVE/GLOSSARY.md` "Where data lives"; add the new terms (format version, data version, upgrade step) before naming code.

## Rules that bite
- PIPELINE.md "Save rules" all. Tests first for every row.
- The daily use for a game is exactly: one attribute on the data class, one step class per change. Nothing else public.
- Names from the glossary; the step class name says what it upgrades ("upgrade step from data version 1 to 2").

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | A file at an older format version runs every step in order and loads as the current format | TEST | test name |
| 2 | A data class at data version 3 with steps 1 to 2 and 2 to 3 loads a version 1 file correctly; a missing step gives one clear error naming the class and the missing version | TEST | test names |
| 3 | Before any upgrade the original is copied to `Backups/before-v<old>-to-v<new>/` and never deleted by the library | TEST | test name |
| 4 | A step that throws: old file unchanged on disk, that file loads defaults, error names file, step and backup path, other files load | TEST | test name, message text |
| 5 | A file newer than the game: never overwritten; Save of that file reports a blocked error; other files save | TEST | test name |
| 6 | The library's own files (`GameProfileManifest`, `SaveSystemMetaData`) go through the same chain | TEST | test name |
| 7 | In Play mode, a Lab sample data class bumped to data version 2 with one step loads a version 1 file upgraded (scratch change, reverted after) | PLAY | log lines, folder listing |

## Stale if
`Modules/SaveSystem/Runtime/Storage/**`, `Runtime/Data/**`, any new `Runtime/Migration/**`
