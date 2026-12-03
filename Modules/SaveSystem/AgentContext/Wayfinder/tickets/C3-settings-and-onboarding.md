# Ticket C3: save settings page and save onboarding

Tier: big. Models: builder Sonnet medium; checker Sonnet high. Batches: settings page rows 1-3, then onboarding rows 4-6.
Estimate: 4 weekly points.

## Why
The owner wants one place to set up and configure saving, like Game Management and Scenes, and as few steps as possible
from a fresh import to a working save.

## What you will see
Project Settings > Abstract Pixel > Save System shows the approved C1 look: the config, its save files, autosave, the save
file format, a Problems list with fix buttons, a "Move config out of Resources" button when needed, and "Run setup again".
On first import the save onboarding opens once and walks the five approved steps; step 2 lets the developer add their own
save file type, which creates the save file class through the existing code generation.

## Defaults and side effects
- Onboarding opens once on first import, never again by itself; re-run from the settings page. confirmed by owner
- Finishing onboarding creates the config in the folder the developer picks (default `Assets/Settings/SaveSystem/`) and adds it to Preloaded Assets. confirmed by owner (Q4, Q18)
- Adding your own save file type writes one class file through `GameSaveFiles.cs` code generation and triggers a compile. assumed
- The old Tools menu items that the page replaces (Create Config) are gone (A4); Save All, Load All, Open folders and Delete All Save Files move under the page's tools or stay in the Tools menu, whichever the approved look shows. assumed

## Preconditions
- C2 closed. C1 look approved.

## Reuse
- `EditorModules/Onboarding` (C2), the A4 move call and Preloaded helper, `Editor/Setup/SetupProblemsWindow.cs` and its problem checks (show them in the page, delete the separate window if the page covers it).
- The save file code generation that writes `GameSaveFiles.cs`.

## Read first
- `C1` LOOK-SHEET.md and the approved stills; `UI-STYLE.md` card and problems sections.

## Rules that bite
- PIPELINE.md "Save rules" all. Match the approved stills; a difference is a bug.
- Editor UI readability: long names readable, alignment checked under live resize at 480, 760, 1200 px.
- Every problem in the page follows the error pattern and has a fix button where a fix is possible.

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | Settings page matches the approved stills at 480, 760, 1200 px | LOOK | stills |
| 2 | Problems list shows each A4 and setup problem with a working fix button (no config, config in Resources, two configs, missing from Preloaded) | LOOK | still per problem, before and after fix |
| 3 | Edits on the page record Undo and save the asset | PLAY | still after Undo |
| 4 | Onboarding in the Lab with no config: five steps end in a working config in Preloaded Assets; run-again view ticks them | LOOK | stills per step |
| 5 | Step 2 adds a custom save file type that compiles and appears in the config | PLAY | stills, compile log |
| 6 | Floppy disk icon and accent colour on the page header, onboarding header and docs header | LOOK | stills |

## Stale if
`Modules/SaveSystem/Editor/**`

## Added 2026-12-02 (owner-approved look, see DECISIONS.md)

| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 7 | Save onboarding: steps rail on the left with ticks and a live preview of what the step changes, on every page; Game Management onboarding unchanged | LOOK | stills per step, Game Management before and after |
| 8 | (orchestrator, from C4) The Save docs "Config fields" section now points at the Project Settings page: retake its guide image as the settings page at 2x (`<name>@2x.png`, C4 import rule), page text updated to the new place | LOOK | still of the docs section at 760 px |
