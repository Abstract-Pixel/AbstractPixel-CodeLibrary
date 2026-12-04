# 07b bug list

## B07b-1 Controls tab does not scroll (FIXED, not verified)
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

## B07b-2 Pad reveal stops half a row short (FIXED, not verified)
- Graphics tab, Preset row, Dpad Down x6 to Upscaler Quality: the selected row is only half on screen
  (`stills/c07b_graphics_grid.jpg`, the three "_lower" shots). Further rows (Software AA, Motion Blur) do scroll
  fully into view. Check `ScrollRectReveal` for the first row that crosses the bottom edge.

## Bug round (builder)
- B07b-1 cause: the Controls panel (`InputRebindingPannel`) has hand-placed rows and no layout group, so its Content
  Size Fitter set its height to 0 and the scroll area saw nothing to scroll. Fix (Rally prefab, uncommitted like the
  rest of 07b's Rally work): fitter vertical fit Unconstrained, height 620 (last row ends at 611).
- B07b-2 cause: the reveal showed the selected control (the dropdown box, 39 tall), but the row's label and frame
  reach below it. Fix: `ScrollSelectionIntoView` reveals the row that holds the control (direct child of the content,
  or child of a vertical list inside it). Measured: Upscaler Quality's row bottom now lands on the edge (-297 shown).
- Checked once in Rally Play (virtual pad + probe mouse), scenarios `b07b_fix.json` and `b07b_controls_clip.json`:
  Controls scrolls by wheel, bar and pad; clip `videos/rally_pause_settings_scroll.mp4` (480p, 0.35 MB).
- NEW B07b-3 (OPEN, not fixed): in Controls, pad Down from Pause wraps to Movement; Controller Vibration and
  Adaptive Triggers cannot be reached by pad (`AutoSpatialNavigation` on the panel). Steps: pause menu, Settings,
  RB to Controls, Dpad Down x7 (clip from 0:01 to 0:08).
- Test note: a probe mouse left resting over the list makes the pad selection jump between rows when the list
  scrolls under it; run pad steps before mouse steps.

## Seen, not a 07b bug (note only)
- Rally stills show menu text doubled about 12 px, like a ghost of a recent scroll position, even after preset Low
  (FXAA). Builder saw the same with TAA. Not proven which effect causes it; owner to judge in the live game.
- Gameplay tab "Reset to Defaults" drawn over Horizontal Sensitivity (older, from ticket 07, still there).
