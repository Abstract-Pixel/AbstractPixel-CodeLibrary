# 08 Settings Page and Preset table

Type: implement      Blocked by: 01, 07
Risk: big (editor tool over the game's saved Registry data)
Models: builder claude-sonnet-5-5, high · checker claude-sonnet-5-5, high (2 sessions: A tests and fixes, B reviews and closes) · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 300000 ≤ BUILDER_CAP · checker 300000 ≤ CHECKER_CAP · orchestrator 50000 ≤ ORCHESTRATOR_CAP · fix reserve 100000
Estimate basis: game management ticket 05 (its Project Settings page) plus a table editor.
Usage guide: about 28% of a 5-hour window.

## Read first

- Ticket 01's `LOOK.md` and stills (`AC/Sessions/01-settings-page-look/`) and the "Settings Page" section of `GMAC/UI-STYLE.md`.
- `AC/DESIGN.md` section 9, `AC/DECISIONS.md` Q10, Q14, Q15.
- Game management's page as the pattern: `LIB/Modules/GameManagement/Editor/` (its SettingsProvider) and `LIB/Core/Editor/UI/`.
- `Editor/SettingDebugToolbarDrawer.cs` (its four buttons move onto the page), `Runtime/Core/SettingsRegistry.cs`,
  `Runtime/Implementations/GraphicsSetting/GraphicsPresetSetting/`.
- Call the Skill tool with `ui-uitk` and `codebase-design`.

## Must-haves

Tests first for the non-UI parts (finding problems, adding a Setting, Preset table data).

1. Project Settings > Abstract Pixel > Settings, built in UI Toolkit, matching ticket 01's approved look.
2. The page finds the game's one Registry. None: it shows the Create Settings view (the button is wired in ticket 09).
   Two or more: it says so and lets the developer pick which one goes into Preloaded Assets (the one the Settings
   Manager uses).
3. Left: Categories with their Settings, search by name. Right: only the selected Setting's fields, with Undo and the
   asset marked dirty.
4. "Add Setting" lists only Setting types not yet in the Registry, filtered to the selected Category. Duplicates are
   impossible from the page. Remove asks first.
5. Problems are shown in place: missing type, duplicate, Registry not in Preloaded Assets (with a fix button), a Row pointing at a
   Setting not in the Registry.
6. **Preset table:** one row per Setting the Preset controls, one column per tier, a header row with Unity's quality
   level per tier; each cell edits the value with that Setting's own control. Adding a row or tier is one click.
   The old nested mapping list is no longer shown (data format may stay; tests prove values round-trip).
7. The debug toolbar's actions (apply, save, reset to default, wipe saved value) are on the page for the selected
   Setting; `SettingDebugToolbarDrawer` is deleted.
8. Files stay under about 400 lines each (split by part: list, detail, preset table, problems).

## Done and verified

- Tests pass, lint clean, Lab and Rally compile clean.
- Stills at 480, 760 and 1200 px in the Lab and in Rally (Rally's 31+ Settings), compared with ticket 01's stills.
- In Rally: find "FOV" by search, change its Default, Undo it; add and remove a Setting; edit one Preset cell, enter
  Play mode and choose that tier: the value applies.
- Rally's Registry file changes only where the walk changed it (git diff).

## Stale if

LIB/Modules/Settings/Editor LIB/Modules/Settings/Runtime/Core LIB/Core/Editor/UI

## From ticket NN
