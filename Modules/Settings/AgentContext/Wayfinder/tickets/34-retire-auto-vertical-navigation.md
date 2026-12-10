# 34: Retire AutoVerticalNavigation (bug B32-1)

Orchestrator request 2026-12-10. Fully retire `Core/Runtime/CommonUtilities/UiUtilities/Deprecated/AutoVerticalNavigation.cs`.
Notes: `Modules/Settings/AgentContext/Sessions/34-build`.

## Rows
1. **Scroll lists in AutoSpatialNavigation.** Selectables inside a vertical-only ScrollRect's content (under the menu)
   form one ordered list, top to bottom, exits searched from the viewport. When the selection moves to a Row outside
   the viewport, the menu scrolls it into view (Up and Down, gamepad and keys). Verify by: `TEST` (nested list links,
   reveal) + `PLAY` (row 2).
2. **Settings template.** `BaseSettingsMenu.prefab`: remove the 5 AutoVerticalNavigation; TabController keeps Up from
   the top Row going to the shown tab's button. Verify by: `PLAY` in `../SettingsStrangerTest` (6000.7.0f1), gamepad and
   keyboard on a long tab: every Row reachable, list scrolls, no stuck focus.
3. **Rally (6.3).** Point Rally's library submodule at the new commit; switch `LevelSelectionScene.unity`,
   `Game Over Menu .prefab`, `Setting Panel.prefab`, `SettingsMenu.prefab` to AutoSpatialNavigation (VerticalList, same
   loop). Verify by: `PLAY` with a gamepad per menu. No Rally commit: list the changes for the owner.
4. **Delete the old script** (git rm with .meta), its tests, the `OlderOnly` menu-check state and every
   `#pragma warning disable CS0618` that existed for it. Grep library and Rally for name and GUID
   `2a3f66fc5e1347047b21189488ffa4dd`: zero. Verify by: grep + compile.
5. Compile clean on 6.7 and 6.3, zero new warnings. Readable, no var, one type per file, ~400 lines.

## Decided without you
- Only vertical-only ScrollRects become lists (all the known uses are vertical). Horizontal or two-way scroll areas
  keep the plain spatial search. ScrollRects inside a Selectable (a dropdown's open list) are left alone.
- Scroll math moves into `ScrollRectReveal` and is shared with `ScrollSelectionIntoView`, so there is one copy.
- Rally menus without a parent menu get AutoSpatialNavigation set to VerticalList with the old loop value, and
  `autoSelectOnEnable` off where the old script never selected anything.
