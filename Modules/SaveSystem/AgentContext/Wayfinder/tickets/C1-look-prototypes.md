# Ticket C1: look prototypes (owner gate)

Tier: medium. Models: builder Sonnet medium; checker: the owner.
Estimate: 2 weekly points.

## Why
The owner's rule is "look first, then engine": the new save pages must look like the Game Management and Scenes pages,
with a few extra touches the owner approves before any engine UI is built.

## What you will see
Throwaway Editor windows (never shipped) showing, with every invented value labelled "sample data":
1. Project Settings > Abstract Pixel > Save System page, in the same card style as the Game Management and Scene System pages.
2. The save onboarding window, five steps: create config; choose save files (including "add your own save file type"); autosave; save file format; done with a docs link. Plus its "run again" view with finished steps ticked and locked.
3. The Preferences > Abstract Pixel > Save System card with the two label switches.
4. The docs window header with the save module's accent colour and floppy disk icon.
Each still has a twin labelled "extra touches" showing the builder's proposed improvements separately, so the owner can
take the base look, the extras, or a mix.

## Defaults and side effects
- Prototypes live in a throwaway Editor folder in the Lab `Assets/` (like `Assets/GameManagementUIPrototype/`), never in the library, deleted after C3. assumed
- Nothing is wired to the real save system. assumed

## Preconditions
- Mega B closed (or B4 skipped with its reason written).

## Reuse
- `GameManagement/Editor/Settings/GameManagementSettingsProvider.cs` and its USS; `SceneManagement/Editor/Settings/SceneSystemSettingsProvider.cs`; the Game Management onboarding window and its UXML and USS.
- `GameManagement/AgentContext/UI-STYLE.md` (the house editor UI style).

## Read first
- `UI-STYLE.md` (sections on cards, pills, problems list), the two settings providers above.

## Rules that bite
- Same look as Game Management and Scenes first; extras only in the twin stills.
- Editor UI readability (owner): long names calm and readable, no letter codes, no repeats; check alignment at 480, 760 and 1200 px.
- Stills from the Unity Editor only (`T/EditorProbe.cs`), never a Windows capture, never `capture editor_window` on the Lab.

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | Settings page stills, base and extras, at 480, 760, 1200 px | LOOK | 6 stills |
| 2 | Onboarding stills, each step and the run-again view, base and extras, at 760 px; step 2 also at 480 px | LOOK | stills |
| 3 | Preferences card and docs header stills | LOOK | stills |
| 4 | `LOOK-SHEET.md`: one line per extra touch, what it is and why, for the owner to tick | OWNER | the file |
| 5 | The owner's answer recorded in `AC/DECISIONS.md` before C2 or C3 starts | OWNER | the DECISIONS line |

## Stale if
The approved look changes.
