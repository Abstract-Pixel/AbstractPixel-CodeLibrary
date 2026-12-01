# Ticket A3: smaller daily API, cut list, error pattern, old lint findings

Tier: big. Models: builder Sonnet medium; checker Sonnet high. Batches: rows 1-4 (API and cuts), then rows 5-7 (messages and lint).
Estimate: 4 weekly points.

## Why
The public surface has 27 types and many overlapping calls, so a developer has to learn more than the 90% use case
needs, and one event name says something it does not do. Dead settings and stale files ship in the package.

## What you will see
A developer finds fewer ways to do each thing: `SaveStorage` has 4 methods with an optional game profile and scene,
`SaveActions.Register` has 2 forms, and `OnSaveCompleted` fires only for files that were really written. Every save
warning and error reads the same way: what went wrong, which object or file, how to fix it, with a click to the object or
the settings page. The save module passes the lint with no old findings.

## Defaults and side effects
- Removed: `MonoSaveActions.Save(SaveFileReference)`, the two overlapping raw events (`OnLoadCompleted(Type)`, `OnSaveAllCompleted`), `SaveStorage.GameProfiles`, `SaveFileDefinition.EncryptFile`, the obsolete `FileExtension` values (files are always `.json`), `CreateAssetMenu("Utility/SaveSystemConfigSO")`, the stray `Runtime/SaveSystemConfigSO.asset`. confirmed by owner (cut list)
- Made internal: `SaveActions.Save/Reload(SaveFileReference)`, `SavableBridge.SetSaveId` (the extension stays public). assumed
- `OnSaveCompleted` now fires only for files written in that save. Listeners that relied on the old behaviour get fewer calls. assumed
- Folders over 8 scripts are split by responsibility with `git mv` (GUIDs kept). assumed

## Preconditions
- A2 closed.

## Reuse
- The only persistent UnityEvent call to `MonoSaveActions` is `SaveAll` in `Samples/02 Buttons With No Code/Buttons With No Code.unity`; keep it working.
- `Settings/Editor/SettingDebugToolbarDrawer.cs:153` builds its own `SaveJson`: give it a public "read one saved object" call and remove its `InternalsVisibleTo` entry.

## Read first
- Architecture report candidate 6, "Cut to stay lean" and "House lint today".
- `Runtime/PublicAPI/` (one file at a time), `Runtime/Core/SaveLog.cs` (the message helper).

## Rules that bite
- PIPELINE.md "Save rules" 1, 2, 4, 5. Renames and moves keep GUIDs (`git mv` with the `.meta`).
- Every sample must still compile and play; samples get no tests (LOOK or PLAY).
- Write `MESSAGES.md` in the session folder: every save warning and error string, old and new, one line each.

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | `SaveStorage` is 4 methods, `Register` 2 overloads, the removed members are gone, all samples and the Settings module compile | TEST | compile, test names |
| 2 | `OnSaveCompleted` fires only for files written in that save | TEST | test name |
| 3 | Settings module reads one saved object through the new public call; its `InternalsVisibleTo` entry is gone | TEST | test name, diff |
| 4 | Cut list done; the Lab config asset and every sample scene load with no missing-field warning | PLAY | console excerpt after opening each sample scene |
| 5 | Every message in `MESSAGES.md` follows the error pattern; a test checks the four parts for the messages built by `SaveLog` | TEST | MESSAGES.md, test name |
| 6 | `lint_gm.sh --module SaveSystem --all` returns 0 (the 442 and 417 line files split, 7 folders split, 18 `var` gone) | TEST | lint output |
| 7 | The "Buttons With No Code" sample Save All button still works | PLAY | still, log line |

## Stale if
`Modules/SaveSystem/Runtime/PublicAPI/**`, `Modules/Settings/Editor/**`, any moved folder
