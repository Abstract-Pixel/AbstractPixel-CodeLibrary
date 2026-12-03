# 19 Scene setup: a toolbar button and "set up scenes on save"

Type: implement      Blocked by: 17
Tier: medium. Models: builder claude-sonnet-5-5, high; checker claude-sonnet-5-5, high; hand-off claude-haiku-5-5, high
Budgets (tokens): builder 200000 ≤ BUILDER_CAP · checker 200000 ≤ CHECKER_CAP · orchestrator 40000 · fix reserve 60000
Estimate: about 18% of a 5-hour window.

## Why
Some Settings need something in a scene (an Applier on a camera). Ticket 05 makes most Appliers find their objects by
themselves; for what is left the owner wants setup automated, with a switch the developer controls and a button next
to Play.

## What you will see
The Unity toolbar has a "Settings" dropdown right after Play / Pause / Step, in Unity's own toolbar look. It holds
"Set up scenes on save" (a tick, off by default), "Set up this scene now" and "Open the Settings Page". "Set up this
scene now" adds every missing scene part the game's Enabled Settings need (for example the FOV Applier on the main
camera) with Undo, and the Console prints one line such as "Settings added: FOV Applier on Main Camera". If nothing
is missing it prints "Settings: nothing missing in <scene>". With the tick on, saving a scene does the same before the
save. The Settings Page's card 4 shows the same tick and button, and each Setting's "Needs in a scene" column and In
scenes foldout show whether the open scene has what it needs.

## Defaults and side effects
- "Set up scenes on save" is **off** by default, so nothing changes scenes until the developer turns it on. `confirmed by owner`
- The tick is stored per project in a file under `ProjectSettings/` (shared through git with the team). `assumed`
- Adding parts records Undo and marks the scene dirty; it never removes or moves anything. `assumed`
- Zero-setup Appliers from ticket 05 stay: setup only covers what still needs a scene part. `confirmed by owner`
- On Unity versions without the main toolbar API, the toolbar button is left out (guarded) and card 4 still works. `assumed`

## Preconditions
- 17 `done`. Library `main`. No game management session running (both modules add toolbar items).

## Reuse (do not write again)
- `Modules/SceneManagement/Editor/ScenePicker/ScenePickerToolbar.cs` (`MainToolbarElement` usage and its guard).
- Game management's toolbar button next to Play (find it with Grep for `MainToolbarElement` in GameManagement).
- 05's Applier rules (which Setting needs which part). 08b's In scenes foldout.

## Read first (the builder reads only these)
- The Reuse files; `Runtime/SettingAppliers/*`; `AC/DESIGN.md` section 6; `AC/SETTINGS-PAGE-STYLE.md` card 4 and
  "Not prototyped" (toolbar).

## Rules that bite
- Owner's three priorities: beginner-readable names; easy to use; stable.
- Each Setting says what it needs in a scene in one place (data on the Setting or its Applier), read by both the
  page and the setup. No second list of rules.
- Saving hook: never fail the save; on an error, log what went wrong and how to fix it, and let the save finish.
- Version guards for the toolbar API; compile on 6.3, 6.7 and 7.

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | Toolbar dropdown right after Play / Pause / Step with the three items | LOOK | still of the toolbar (Rally) |
| 2 | "Set up this scene now" adds the missing parts with Undo and one Console line; second press adds nothing | TEST + PLAY | tests; Rally scene diff |
| 3 | Tick on: saving a scene adds missing parts first; tick off (default): saving changes nothing | TEST + PLAY | tests; two saves in a scratch scene |
| 4 | The tick lives in a `ProjectSettings/` file and the page's card 4 shows the same state | TEST | test name |
| 5 | Needs-in-a-scene column and In scenes foldout show missing/OK for the open scene | LOOK | stills |
| 6 | Code quality: beginner-readable names, zero new warnings, no file over 400 lines | REVIEW | checker table |

Angles: a scene with no camera; a scene with two cameras; a prefab-mode stage open.

## Stale if
LIB/Modules/Settings/Editor LIB/Modules/Settings/Runtime/SettingAppliers

## From ticket NN
