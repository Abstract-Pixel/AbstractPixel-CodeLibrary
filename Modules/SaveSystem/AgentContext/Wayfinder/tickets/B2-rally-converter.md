# Ticket B2: Rally's v1 to v2 save converter

Tier: big. Models: builder Opus medium; checker Sonnet high.
Estimate: 4 weekly points. Why not the default models: real players' saved data (feature-run "Models": saved data).

## Why
Rally is public, so players have v1 saves. Even with no update planned, the converter proves the migration chain works
for a real game, and it is the template every later game follows when its save format changes.

## What you will see
The first time a v2 Rally build starts on a machine with v1 saves, it finds the old `GameSaves/...` and `Global` v1 files,
copies them whole to `Backups/v1-original/`, writes the v2 files, and leaves a "converted" marker so it never runs again.
The old folders stay where they are. The player sees their progress, ghosts, leaderboard, achievements, settings and
bindings as before. One log line says what was converted and where the backup is.

## Defaults and side effects
- Runs automatically once, before the first load. confirmed by owner
- Old v1 folders are kept, never deleted. confirmed by owner
- A v1 file that cannot be read: that file is skipped (v2 defaults), the others convert, the log names the file and the backup. confirmed by owner (Q2 rules)
- The converter lives in Rally (only Rally knows its old keys); it is built on the library's upgrade step chain plus, if needed, one generic library hook "import from an older layout" that any game can use. If that hook is needed it goes in the library with tests and the least code. assumed
- Test fixtures are a trimmed copy of the owner's real v1 save (only the fields the converter reads), committed under Rally's EditMode test folder. assumed

## Preconditions
- B1 closed. Owner's real save backed up with hashes (PIPELINE.md "Real save").

## Reuse
- The A2 migration chain (format and data versions, before-upgrade backups).
- v1 format facts: `SaveFileData.DataMap` is `Dictionary<string, object>` keyed like `"RallyLevelManager GameObject #<guid>" -> "Component #<guid>"`; folders `GameSaves/SaveProfiles/GameProfile<id>/{GameProfileManifest, Ghosts, Profile}.json` and `Global/{Achievements, SettingsProfile, SystemMetaData}.json`.
- B1's map of saved classes to v2 save files.

## Read first
- The v1 `JsonSerializer.cs` and `SaveFileData` on library commit `1741864` (read with `git show`, do not check it out).
- `A2` hand-off notes on the chain's public use.

## Rules that bite
- PIPELINE.md "Save rules" 1, 2, 5, 7. Tests first for every row.
- Never run against the real save folder in tests; use the fixtures and a temp folder.
- Values must be equal after conversion, not "looks right": compare field by field.

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | Each of the six data kinds converts with every value equal (progress, ghosts, leaderboard, achievements, settings, input) | TEST | test names |
| 2 | Runs once: a second start with the marker present does nothing | TEST | test name |
| 3 | Originals copied whole to `Backups/v1-original/`; old folders untouched | TEST | test name |
| 4 | One unreadable v1 file: the rest convert, that file uses defaults, the message follows the error pattern | TEST | test name, message |
| 5 | No v1 files present (a new player): the converter does nothing and logs nothing | TEST | test name |
| 6 | Rally Play mode with a copy of the real v1 save placed in the save folder: converted, everything shows; real save restored after | PLAY | stills, hash list |

## Stale if
Rally converter folder, library `Modules/SaveSystem/Runtime/Migration/**`
