# 08b Settings Page: the opened Setting, Add Setting and the Preset table

Type: implement      Blocked by: 08a
Tier: big. Models: builder claude-sonnet-5-5, high; checker claude-sonnet-5-5, high (2 sessions: A tests and stills, B code review and close); hand-off claude-haiku-5-5, high
Budgets (tokens): builder 280000 ≤ BUILDER_CAP · checker 2 × 200000 ≤ CHECKER_CAP · orchestrator 50000 · fix reserve 100000
Estimate: about 26% of a 5-hour window (a custom range control, per-kind fields, a table editor, a picker).
Batches: rows 1-5, then 6-10.

## Why
Each Setting has metadata (what the player sees, its value, its Save Key, its rules, its scene needs) that today sits
in one flat list. The owner wants each group in its own box, and one slider that holds min, max and the Default.

## What you will see
Clicking a row's arrow opens the Setting right under it, full width from the tick box to the ⋯ button and joined to the
row by one outline. Inside are boxed foldouts like game management's state inspector: What the player sees and Value
open, Saving, When it can be changed and In scenes closed. For a slider Setting, Value shows a number box for the
lowest value, a bar, and a number box for the highest value; a violet marker on the bar, labelled "Default 70", is
dragged to set the Default and cannot leave the range. A list Setting shows its options and picks its Default from
them; an on/off Setting shows a toggle. Reset to Default, Copy… (opens the copy window from ticket 18; greyed until
then) and Open the script sit under the foldouts. The `+` button lists only Setting types the game does not have yet,
with a search box. The Graphics Preset row opens a Preset table: one row per controlled Setting, one column per tier.

## Defaults and side effects
- Only one Setting is open at a time; opening another closes the first. `assumed`
- The foldout open/closed state is remembered per foldout name for the session (EditorPrefs off). `assumed`
- Changing the range moves the Default inside it if it fell outside (and says so in the hint line). `assumed`
- The debug toolbar's actions (apply, save, reset, wipe saved value) move into the opened Setting's ⋯ menu;
  `SettingDebugToolbarDrawer` is deleted. `confirmed by owner` (old plan Q14)
- The shared polymorphic drawer is changed only if a change clearly helps Settings and every other user of it
  (owner: "use it only if it helps"). Any change keeps every current user working.

## Preconditions
- 08a `done`. Library `main`, clean in `Modules/Settings` and `Core/Editor`.

## Reuse (do not write again)
- 08a's page, rows and sheet. Game management's `StateInspector.uss` (`.si-panel-foldout` look).
- `Core/Editor/CustomAttributes/PolmorphicAttribute/PolymorphicTypeUtility.cs` (finds types), `PolymorphicDrawerEditor.cs`
  (has a copy/paste clipboard), `Core/Editor/PolymorphicListDrawer.cs`, Core's search dropdown.
- `Runtime/BackEnd/DataTypes/*` (Float, Int, Bool, options Settings), `GraphicsPresetSetting/` and `SettingOverrideMapping.cs`.

## Read first (the builder reads only these)
- `AC/SETTINGS-PAGE-STYLE.md` sections "The opened Setting" and "Not prototyped"; the approved stills.
- The Reuse files. `AC/DESIGN.md` section 9. Call the Skill tool with `ui-uitk` and `codebase-design`.

## Rules that bite
- Owner's three priorities: beginner-readable names; easy to use; stable.
- The range control is one reusable editor element in its own file (for example `RangeWithDefaultField`), with a
  plain public face: lowest, highest, default, step, whole numbers or not. Tests first for its clamping rules.
- A shared Core drawer change must not break game management, the scene system or any other user: run their EditMode
  tests too.
- One type per file; about 400 lines at most; Undo and dirty on every asset change; version guards; no `var`.

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | Opened Setting: full width, no indent, joined to its row, one outline | LOOK | stills 480/760/1200 vs approved still |
| 2 | Five boxed foldouts in order, with the state-inspector header look; two open, three closed | LOOK | still |
| 3 | Range control: min box, bar, max box, Default marker on the bar; Default can't leave the range; int snaps | TEST + PLAY | tests; Rally: drag marker on FOV, value saved, Undo works |
| 4 | Value foldout changes with the kind: slider, list, on/off | LOOK | three stills |
| 5 | Saving foldout edits the Save Key with the keep-it hint; changing it warns that players lose their value | TEST | test name |
| 6 | `+` picker lists only types not already in the game, searchable, filtered to the open Category | TEST + PLAY | test; still |
| 7 | Preset table: rows = controlled Settings, columns = tiers, header = Unity quality level, each cell its own control; values round-trip | TEST + PLAY | tests; Rally: edit one cell, Play, choose tier, value applies |
| 8 | Debug actions in the ⋯ menu; `SettingDebugToolbarDrawer` deleted | PLAY | still of the menu |
| 9 | Polymorphic drawer: either untouched, or changed with every module's tests passing; the reason written in BUILD-NOTES | TEST | test run of all EditMode assemblies |
| 10 | Code quality: beginner-readable names, zero new warnings, no file over 400 lines | REVIEW | checker B's table |
| 11 | Owner request 2026-12-04: Add Setting sits ABOVE the list in card 2, right below the card's small hint text, then a full-width separator (try a grey tint and the page's purple tint; pick what fits the approved look, say which in BUILD-NOTES), then search, tabs and rows. Never buried at the bottom of a long list. Removing a Setting (⋯ menu) asks first and Undo brings it back | LOOK + PLAY | stills 760: card 2 top; Rally: add one Setting, remove it, Undo |
| 12 | Owner screenshots and clip: still of card 2 top (Add Setting + separator), still of an opened Setting, low-res clip (480p, under 2 MB, inside Unity) of adding and then removing a Setting | OWNER | files in stills/ and videos/ |

Angles: Rally's real Registry; a long description; 480 px width.

## Stale if
LIB/Modules/Settings/Editor LIB/Core/Editor LIB/Modules/Settings/Runtime/Implementations/GraphicsSetting/GraphicsPresetSetting

## From ticket NN

## From ticket 08a
- Checker A: 08a row 6b (tick box and ≡ drag handle with the real OS mouse in Rally's Editor) using PIPELINE.md "Real
  mouse and keyboard". Steps in Sessions/08a-settings-page-list/OWNER-SUMMARY.md. Record PASS/FAIL in this ticket's CHECKS.md.
- Checker A: saving Rally's Registry from the page drops 67 lines of old fields: confirm no live field or saved value is lost.

## Seen by the orchestrator in batch 1 stills (checker A: confirm and fix)
- `stills/fov-760.png`: the Field Of View row says Default 64, the opened slider says "Default 70". One of them is wrong.
- The All tab numbers restart at 1 for each Category (Graphics 1-9, then Display 1, 2...). In the All tab a
  developer reads that as a broken order; show one running number in All, or show the Category per row.
- `stills/card2-top-760.png` (part 3): Render Scale Default shows "1"; batch 1 stills showed 100. Check which is right.
- Same still: card 1 shows "No Registry yet? Create Settings copies..." while a Registry is set and green. Show that
  hint only when there is no Registry.
- `videos/add-remove-setting.mp4` (re-recorded): add and remove work (31 -> 32 -> 31, Remove asks first), but the picker
  lists "Camera Shake Setting" five times. One entry per type. Clip is still a screen capture (taskbar in frame).
