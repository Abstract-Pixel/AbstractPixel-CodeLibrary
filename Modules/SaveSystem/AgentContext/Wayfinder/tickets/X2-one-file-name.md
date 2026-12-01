# Ticket X2 (extra): one name for a save file inside the session

Tier: medium. Models: builder Sonnet medium; checker Sonnet high. Run only if the forecast leaves room.
Estimate: 3 weekly points.

## Why
Inside one session a save file is a `Type`, a storage name and a class full name, converted on every call through a
cache (architecture report candidate 3). A missing class is only noticed on the first event.

## What you will see
Nothing changes for a game developer. A missing save file class is reported once at startup, not mid-game.

## Defaults and side effects
- `SaveFileClassFinder` is deleted; the session's Save and Reload overloads drop from 6 to 2 internally. assumed

## Reuse
- `SaveFileLookup` (resolve once at startup), `SaveFileReference` keeps its serialized `ClassFullName`.

## Rules that bite
- PIPELINE.md "Save rules" 1, 2. No serialized name changes.

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | Every file row resolves its class once at startup; a missing class gives one startup error in the error pattern | TEST | test name |
| 2 | All save tests pass; `SaveFileClassFinder` gone | TEST | summary, grep |
