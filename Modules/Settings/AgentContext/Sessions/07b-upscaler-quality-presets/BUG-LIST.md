# 07b bug list

## B07b-1 Controls tab does not scroll (OPEN)
- What: in Rally's Settings menu the Controls tab has more rows than fit (Movement ... Pause, then the Controller
  Feedback heading and more below the edge), but it does not scroll. Mouse wheel, the scroll bar and the virtual pad
  leave it at the top; pressing Up from the first row moves the selection to an off-screen row that never comes into view.
- Where: Rally `Assets/[1]Project/ProjectServices/Settings/SettingsMenu.prefab`, Controls tab (the rebinding panel).
  Probably not made a `TabPanel` content of the shared ScrollRect like the other tabs; check how `TabPanel` picks
  the tab's content and whether the rebinding panel uses it.
- Steps: Rally Play from the main menu with the virtual pad, Settings, Right Shoulder to Controls; wheel down over the
  list; Dpad Up from the first row. Scenario `scenarios/c07b_check.json` (Controls steps at the end).
- Expected: the list scrolls by wheel, bar and pad like Display and Graphics. Actual: no movement, rows cut off.
- Evidence: `stills/c07b_scroll_grid.jpg` row 5.
- Rerun: must-have 8 (Rally), every tab by wheel, bar, pad.

## B07b-2 Pad reveal stops half a row short (OPEN, small)
- Graphics tab, Preset row, Dpad Down x6 to Upscaler Quality: the selected row is only half on screen
  (`stills/c07b_graphics_grid.jpg`, the three "_lower" shots). Further rows (Software AA, Motion Blur) do scroll
  fully into view. Check `ScrollRectReveal` for the first row that crosses the bottom edge.

## Seen, not a 07b bug (note only)
- Rally stills show menu text doubled about 12 px, like a ghost of a recent scroll position, even after preset Low
  (FXAA). Builder saw the same with TAA. Not proven which effect causes it; owner to judge in the live game.
- Gameplay tab "Reset to Defaults" drawn over Horizontal Sensitivity (older, from ticket 07, still there).
