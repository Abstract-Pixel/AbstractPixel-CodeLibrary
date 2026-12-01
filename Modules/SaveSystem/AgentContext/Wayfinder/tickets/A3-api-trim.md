# Ticket A3: smaller daily API, cut list, error pattern, old lint findings

Tier: big. Models (orchestrator judgement, 2026-12-01, after the owner's novice rule below): builder batch 1 (rows 1-4 and 8, the API shape) Opus low (owner, 2026-12-01), with the tightly scoped prompt in `Sessions/A3/PROMPT-builder-1.md` so low effort is enough; batch 2 (rows 5-7) Sonnet medium; checker Sonnet high. Batches: rows 1-4 and 8 (API, cuts, novice check), then rows 5-7 (messages and lint).

## The owner's rule for this ticket (2026-12-01)
"Make the API extremely easy to use, to the point a novice engineer can understand and use it." So, for every public
type and member that stays:
- A novice can save and load a field after reading only the README "Quick start" (`Modules/SaveSystem/README.md`; the module has no README yet, so batch 1 writes it): at most 10 lines of game code, using
  only the daily calls, no knowledge of game profiles, migration or file names needed.
- Names say what they do in plain words (`Save`, `Load`, `Delete`, `HasSave`), no abbreviations, no two calls that do
  almost the same thing.
- Every public member has a one or two line XML summary in plain words, with a tiny example on the daily calls.
- Advanced features are reached from the daily calls (an optional argument or one clearly named type), never required.
- Wrong use is impossible where the compiler can stop it; otherwise it logs one error that names the right call.
Estimate: 4 weekly points.

## Why
The public surface has 27 types and many overlapping calls, so a developer has to learn more than the 90% use case
needs, and one event name says something it does not do. Dead settings and stale files ship in the package.

## What you will see
A developer finds fewer ways to do each thing: `SaveStorage` has 5 methods with an optional game profile and scene,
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
| 1 | `SaveStorage` is 5 methods (the fifth, EditSavedObject, is the public call row 3 needs), `Register` 2 overloads, the removed members are gone, all samples and the Settings module compile | TEST | compile, test names |
| 2 | `OnSaveCompleted` fires only for files written in that save | TEST | test name |
| 3 | Settings module reads one saved object through the new public call; its `InternalsVisibleTo` entry is gone | TEST | test name, diff |
| 4 | Cut list done; the Lab config asset and every sample scene load with no missing-field warning | PLAY | console excerpt after opening each sample scene |
| 5 | Every message in `MESSAGES.md` follows the error pattern; a test checks the four parts for the messages built by `SaveLog` | TEST | MESSAGES.md, test name |
| 6 | `lint_gm.sh --module SaveSystem --all` returns 0 (the 442 and 417 line files split, 7 folders split, 18 `var` gone) | TEST | lint output |
| 7 | The "Buttons With No Code" sample Save All button still works | PLAY | still, log line |
| 8 | Novice check: the README "Quick start" saves and loads a field in at most 10 lines using only daily calls; every public member has a plain XML summary; the checker, reading only the README and the public API as a novice would, lists every confusing name or overlap and finds none left | LOOK | Quick start text, public member list with summaries, the checker's novice notes |

## Stale if
`Modules/SaveSystem/Runtime/PublicAPI/**`, `Modules/Settings/Editor/**`, any moved folder
