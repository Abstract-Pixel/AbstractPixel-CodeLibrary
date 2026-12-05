# 09 bug round 2 (builder B2, 2026-12-05)

## Built
- B2 `Runtime/Prefabs/BaseSettingsMenu.prefab`: lays out in proportions, so it fits under any parent Canvas.
  Header's layout now controls width; the 4 tab buttons share it (flexible, no 201 px preferred), text auto-size 12-24, no wrap.
  Title, Reset to Defaults, Back labels auto-size. Back is anchored x 0.04-0.17, y 0.04-0.11 (was fixed 40,40 / 240x70).
  Description Header stretches across the top; DescriptionText fills the panel (was fixed 550x415).
- B2 Row prefabs (`IndividualPrefabs/BaseUi*Setting`): label min width 120 (was 375), flexible; slider min 80 (was 191),
  dropdown min 120 (was 260); slider number has min 56 / pref 64 and no wrap (was wrapping one letter per line);
  labels auto-size 16-22. `BaseDescriptionPanel.prefab` gets the same stretch layout (was -677 right-anchored).
- B4: `All Setting Pannels` is now the scroll viewport: ScrollRect (vertical, clamped), RectMask2D, clear Image for drag
  and wheel, a vertical `Scrollbar` child (auto-hide, no navigation, Core `ScrollbarMinimumHandleSize`), and Core
  `ScrollSelectionIntoView` (selection change scrolls the Row into view). Tab panels leave 28 px on the right for the bar.
  `TabPanel.BecomeScrollContent` (already there) makes the shown tab the content.
- Test `RowFillerTests.FillsInsideScrollView`: Fill Rows still puts Rows in the tab panel under a scroll view.

## Checked
- TEST: Settings EditMode 145/145 passed. Lint: 0 errors, 0 warnings. Compile clean.
- LOOK, Play mode in Lab, temp scene (deleted), menu under a Screen Space Camera "Game Canvas", camera rendered into a
  texture of the exact size so the Canvas really lays out at that size. Graphics tab filled + 6 extra Rows (16 children,
  content 885 px). Stills in `stills/`:
  `b2r2-1280-gamecanvas-graphics`, `b2r2-1920-gamecanvas-graphics` (Scale With Screen Size 1920x1080),
  `b2r2-1280-constantpixel-graphics`, `b2r2-1920-constantpixel-graphics` (Constant Pixel Size): whole menu on screen,
  no overlap, scroll bar shown, text readable.
  `b4-1280-selected-near-bottom`, `b4-1280-constantpixel-selected-near-bottom`: selecting a low Row scrolled the list
  (position 1.00 -> 0.45 / 0.73), selected Row visible above the viewport bottom.

## Not checked
- PLAY with real keyboard/controller (Down arrow through a long tab). The selection was set through the Event System,
  which is the same path real input takes into `ScrollSelectionIntoView`. Steps: Lab, menu with Rows, Play, Graphics, hold Down.
- Screen Space Overlay game Canvas not shot (camera render was needed to force exact sizes); same layout code.
- The Game Copy in GmStrangerTest is older: it keeps the old layout until Create Settings copies again.

## Surprises
- Old Game Copies do not update: these are copies, not prefab variants.

## Decided without you
- Kept Reset to Defaults inside each tab (it scrolls with the Rows, stays last).
- Scroll bar auto-hides when a tab fits.

## Repo state
Committed by path. Uncommitted, not mine: Minimal Game.unity, 06 PROMPT-checker.md, RUN-LOG.tsv, many untracked .meta.
