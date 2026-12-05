# 17 Keyboard and controller navigation that sets itself up

Type: implement      Blocked by: 09
Tier: medium. Models: builder claude-sonnet-5-5, high; checker claude-sonnet-5-5, high; hand-off claude-haiku-5-5, high
Budgets (tokens): builder 220000 ≤ BUILDER_CAP · checker 220000 ≤ CHECKER_CAP · orchestrator 40000 · fix reserve 80000
Estimate: about 20% of a 5-hour window (Play-mode input on two projects, one Rally build walk).
Why not Haiku for the checker: real input on menus in a shipped game.

## Why
The menu uses `AutoVerticalNavigation`; `AutoSpatialNavigation` does the job better but nothing adds it, so a menu made
by hand can't be used with a controller. The owner wants it added during setup, a Fix button for older menus, and the
vertical script retired once spatial works.

## What you will see
A menu made by Create Settings or filled by Fill Rows moves with arrow keys, D-pad and stick in every direction,
including into and out of the tab bar, sliders and dropdowns, with the first Row selected when the menu opens with a
controller. On the Settings Page, card 3 lists every Settings menu in the open scenes and prefabs: working ones get a
green line; a menu without navigation gets a warning with Fix navigation (adds `AutoSpatialNavigation` with Undo) and
Show (selects it). Rally's Settings menu now uses `AutoSpatialNavigation` and behaves at least as well as before.
`AutoVerticalNavigation` lives in a `Deprecated` folder, marked obsolete with a message naming its replacement.

## Defaults and side effects
- `AutoSpatialNavigation` replaces `AutoVerticalNavigation` in the library's menu prefabs and in Rally's menu.
  `confirmed by owner` (only once spatial works; fix spatial until it does)
- `AutoVerticalNavigation` moves to `Core/Runtime/CommonUtilities/UiUtilities/Deprecated/` with its `.meta` (GUID kept),
  gets `[Obsolete("Use AutoSpatialNavigation. ...")]`. Scenes and prefabs still using it keep working. `confirmed by owner`
- Fix navigation never removes a component the developer added; it only adds. `assumed`
- Testing uses the keyboard and a **virtual gamepad** (the owner has no pad connected). `confirmed by owner`

## Preconditions
- 09 `done` (the menu copy and Fill Rows exist). Rally Editor closed or idle; Steam closed for the build walk.

## Reuse (do not write again)
- `Core/Runtime/CommonUtilities/UiUtilities/AutoSpatialNavigation.cs` (1179 lines: split it while fixing, by part),
  `SpatialUIRow.cs`, `SpatialNavigationAxis.cs`, `AutoSelectUIOnEnable.cs`, `SelectOnKeyboardNavigation.cs`.
- Settings problem finding from 08a (card 3 shell). Rally's virtual gamepad recipes in `GMAC/Wayfinder/mega-07-09/RALLY-DOGFOOD.md`.

## Read first (the builder reads only these)
- The Reuse files; `Runtime/Prefabs/BaseSettingsMenu.prefab` (uses `AutoVerticalNavigation` three times).
- `AC/SETTINGS-PAGE-STYLE.md` card 3. `AC/PIPELINE.md` "Rally settings walk" and "Rally build walk".

## Rules that bite
- Owner's three priorities: beginner-readable names; easy to use; stable.
- `AutoSpatialNavigation` is over 1000 lines: split by responsibility into files under about 400 lines each, keeping
  its GUID and serialized fields (`FormerlySerializedAs` on any rename).
- Moving a script: `git mv` with its `.meta`. Never break a saved reference in Rally.
- Test as a player: real keys and a virtual gamepad in Play mode, in the real menu flow. Invoke-only tests don't count.
- Rally: never launch a player with Steam open; never a release build.

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | Library menu: every Row, tab and the Back/Reset buttons reachable by keyboard arrows | PLAY | Lab Play-mode walk log + stills |
| 2 | Same with a virtual gamepad (D-pad and stick), first Row selected on open | PLAY | walk log + stills |
| 3 | Sliders change with left/right; dropdowns open and close with submit/cancel; focus never gets lost | PLAY | walk log |
| 4 | Rally's Settings menu on `AutoSpatialNavigation`: Rally settings walk passes with keyboard and virtual gamepad | PLAY | walk table |
| 5 | Rally build walk: the menu works with a virtual gamepad in a development build | BUILD | BUILD-WALK.md |
| 6 | Card 3 lists menus; Fix navigation adds the component with Undo; Show selects the menu | TEST + PLAY | tests; still |
| 7 | `AutoVerticalNavigation` in `Deprecated/`, GUID unchanged, obsolete message names the replacement | TEST | git diff of .meta; compile warning text |
| 8 | Code quality: beginner-readable names, the split files each under about 400 lines, zero new warnings | REVIEW | checker table |

Angles: keyboard, virtual gamepad, mouse after gamepad (switching devices mid-menu).

## Stale if
LIB/Core/Runtime/CommonUtilities/UiUtilities LIB/Modules/Settings/Runtime/Prefabs LIB/Modules/Settings/Editor

## From ticket NN

## From ticket 09 (bug round 3, B4)
- Keyboard arrows never start a selection (only a gamepad does), so a keyboard-only player cannot enter the menu's lists.
- In Play (Settings Lab, Input System keyboard events), the first Down after selecting a Row cleared the selection, and the next Down selected a Display tab Row: check `AutoSpatialNavigation`'s deselect paths with a keyboard.
- Nested lists: `AutoSpatialNavigation` now leaves the Rows of a child `AutoVerticalNavigation` to that list (Core, ticket 09 B4).

## Carried from ticket 09 checks (2026-12-05)
- B5: keyboard can't stay in any tab but Display. Core `AutoSelectUIOnEnable` clears the selection for anything but a gamepad (on enable and on device change); Core `SelectOnKeyboardNavigation` then picks the Display tab button on arrow release, switching the tab back. Repro: GmStrangerTest `Assets/CheckerB2/UnderGameCanvasRealRows.unity`, Play 1280x800, click Graphics tab, press Down. Full row in `Sessions/09-create-settings/BUG-LIST.md`.
- Keyboard arrows never start a selection (only a gamepad does), so a keyboard-only player can't enter the list.

## Carried from 09b checks (2026-12-05)
- Keyboard: Enter on the Settings Button opens Settings with nothing selected; the first arrow selects the Display tab, the next the first Row (`TabPanel.SetFirstElementSelected` selects for a controller only). 09b row 3 ("first row selected on open") is met for the pad only: decide with the owner whether keyboard selects too, then fix with B5.
- Same rule on game management's Main Menu and Pause: they open with nothing selected by keyboard; the first arrow selects. Fix together with the line above.

## Owner request (2026-12-05): scroll bar always present
The scroll bar was missing in the GmStrangerTest menus (most likely the ScrollRect hides it when a tab's Rows fit). In the library Settings menu prefab and every tab panel (Controls included), the vertical Scrollbar must be visible by default, even when the content fits, so the owner can style it. Keep it working with keyboard/controller scrolling. LOOK at 1280x800 and 1920x1080, short tab and long tab.

## Owner request (2026-12-05): a background on every Setting Row, with hover, selected and pressed feedback
Like Project Rally Shift's Settings Rows (look at how Rally's Row prefabs do it; do not copy Rally art or reference Rally assets). Every library Row type (dropdown, slider, int slider, toggle, and any other) gets a background Image behind the whole Row. It reacts to:
- hover (mouse over the Row): highlighted,
- selected (keyboard/controller selection on the Row or its control): highlighted, the same as hover or a clear variant,
- pressed/clicked: a short visible press feedback.
Use Unity's built-in Selectable transitions (Color Tint or Sprite Swap) on one clearly named background object, so a game restyles it by changing one sprite and four colours in the prefab, no code. Fill Rows and Game Copy keep it. Must work with the scroll view (selection highlight visible while scrolling). LOOK stills of all states + PLAY with mouse, keys and controller. Clip: mouse hover and click, then keys walking Rows.
