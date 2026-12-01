# Ticket X1 (extra): public storage seam and web saving

Tier: medium. Models: builder Sonnet medium; checker Sonnet high. Run only if the forecast leaves room (BRIEF.md "Extras").
Estimate: 4 weekly points.

## Why
The owner wants saving and loading to work on web, and the architecture ready for a console storage adapter later,
without writing console code now (architecture report candidate 5).

## What you will see
The storage seam is public and small: write text by key, read it, delete it, list keys. The config has an optional
storage adapter field; empty means disk. A web build saves and loads, and each save is pushed to the browser's storage.

## Defaults and side effects
- No console code. confirmed by owner
- Web: after each completed save, the web adapter calls Unity's `JS_FileSystem_Sync()` through a tiny `.jslib`, because the auto-sync option is not reliable per write (research 2026-12-01). assumed
- `DeleteAll` moves into shared code (list keys, then delete); `GetFilePath` returns nothing when an adapter has no file path. assumed

## Preconditions
- Mega C closed, or the forecast after mega B shows 4 points to spare beyond mega C.

## Reuse
- `IDataStorageService`, `DiskStorageService`, `MemoryStorageService`; `SaveStartup.cs:37` and `SaveFileAccess.cs:50, :551` (the hard-coded disk and the cast).

## Rules that bite
- PIPELINE.md "Save rules" 1, 4. About 30 lines plus the web adapter.

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | One place picks the adapter; no other code creates or casts to the disk adapter | TEST | grep, test name |
| 2 | The memory adapter passes the same contract tests as disk | TEST | `StorageServiceContractTests` |
| 3 | A Lab web development build saves, reloads the page, and restores | BUILD | stills, browser console |
