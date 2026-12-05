# 09 bug round 3 (builder B3, 2026-12-05): B4 keyboard walk

## Built
- Cause: `Content`'s `AutoSpatialNavigation` rebuilt Up/Down for every Selectable by screen position, over the tab
  panel's own `AutoVerticalNavigation`. Rows hidden by the scroll mask still have screen positions, so Down skipped Rows
  and jumped to tab buttons.
- Core `AutoSpatialNavigation.NestedLists.cs` (new partial file): Rows of a child `AutoVerticalNavigation` keep the
  list's order. Other buttons entering the list land on its first Row (Up into it: last Row). The list's exits are
  searched from its visible area (the scroll mask), not from scrolled-away Rows.
- Core `AutoVerticalNavigation`: `SetUpExit` (chosen exit), exits found by the parent, both win over looping.
  `BuildNavigation` now returns the Rows in order.
- Settings `TabController`: on showing a tab, Up from its first Row goes to that tab's button.
- Test `Core/Tests/Editor/NestedListNavigationTests.cs` (3 tests, 12 Rows in an 8-Row view).

## Checked
- TEST: Core EditMode 11/11, Settings EditMode 145/145. Compile clean (Lab). Not seen failing first (written with the fix).
- Lint `--module Settings`: 0 errors. On the Core files: my new names fixed; the rest is old code (1187-line file,
  16-script folder, Core.Tests asmdef not in allowlist), plus one false hit: the partial file "has no base class".
- PLAY (Settings Lab scene, Rows filled with Fill Rows, not saved; Game view 1280x800): Graphics tab live links:
  Up of first Row = GraphicsTabButton; Down chain Preset > Lighting > Shadow > Texture > Slider > AA > Terrain >
  Slider > Reset To Defaults > Back. Lighting is no longer skipped.

## Not checked
- UNVERIFIED real OS keys: the Unity access card timed out (owner away). Steps: Settings Lab, Fill Rows on each tab,
  Play at 1280x800, click a Graphics Row, press Down to the end and Up to the top.
- Lab Graphics tab has 8 Rows (fits, no scroll). The long-list case is covered by the test only.
- Simulated Input System Down after a selected Row cleared the selection once (see ticket 17 note).

## Surprises
- The fix is in Core: any menu with `AutoSpatialNavigation` holding an `AutoVerticalNavigation` now uses the list order.

## Decided without you
- Reset to Defaults stays the last Row of the list; Back is the exit below.

## Repo state
Committed by path. Uncommitted, not mine: Minimal Game.unity, 06 PROMPT-checker.md, RUN-LOG.tsv.
