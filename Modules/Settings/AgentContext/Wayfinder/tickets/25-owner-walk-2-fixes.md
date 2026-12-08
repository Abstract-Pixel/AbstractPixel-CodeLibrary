# 25: owner walk 2 fixes (2026-12-08)

Items 49-64 in `OWNER-WALK-NOTES.md`. Same rules as ticket 24 (real input in Play, Unity-only stills, 6.3 and 6.7 compile, zero new warnings, commit by path, no pushing by builders; Orchestrator pushes after the checker's PASS).

## G. Setup windows (Sonnet medium): items 49-58
Done means: wiped SettingsStrangerTest copy (Quality reset, Preloaded Assets cleared), run Settings setup with Game Management "Yes": the chain Settings → Save System → Game Management runs in order without restarting at any script reload; paths show in full with the right slashes; picker sections collapsed with counts; Install button adds Cinemachine; stills of all three windows narrow and wide, resize bar idle/hover/drag.

## H. Menu, Opener and docs (Sonnet low): items 59-64
Done means: Play stills of every tab at 1280x720 and 1920x1080: rows visible, sliders and dropdowns share one column, subheadings orange and bigger; Reset this tab changes on hover and press (mouse and controller, real input); Opener's three choices work; docs Play/Stop row lines up with the step text.

## Batch H builder (menu, Opener, docs): items 59-64

Tested in a new scene (own folder `Assets/_H25Test`, removed afterwards) of `../SettingsStrangerTest` (Unity 6.7 b11) in Play; owner's scenes untouched. Stills in `25-stills/h-*.png` (every tab at 1920x1080 and 1280x720, Reset button hover and press, docs).

| # | Item | Result |
|---|---|---|
| 59 | Row backgrounds: resting opacity 4% to 14% (hover and selected 24%, pressed 38%) in `SettingRowBackground` defaults and the four row prefabs. Rows read as rows in all five tabs. | PASS (stills) |
| 60 | Sliders: the slider holder asked for no width while the dropdown asked for 260, so the label got more room on slider rows. Both now ask for 260 (`BaseUiSliderSetting`, `BaseUiIntSliderSetting`). Slider plus value now start at the dropdown's left edge. The value text sits a few pixels inside the dropdown's right edge. | PASS (stills, Audio and Graphics) |
| 61 | Subheadings: accent orange (same colour as DESCRIPTION) and 15% bigger than the Row label, set by Fill Rows (`SubheadingSetup`); a Fill Rows run also restyles subheadings made earlier, sized from the Row label so it never compounds. | PASS (Graphics still: Quality, Upscaling, Anti-aliasing) |
| 62 | "Reset this tab": cause found. The button's image is black at 40%. Unity's Color Tint multiplies the image colour, so black times any tint stays black: no hover or press change, ever. The batch D fix gave white-based tint colours, which still multiplied black. `ResetCategoryButton` now keeps the image's look as the resting colour, sets the image to white and puts absolute colours in the tint block. Measured drawn colour in Play: rest (0,0,0,0.40), hover (0.22,0.22,0.22,0.65), press (0.42,0.42,0.42,0.85), back to rest after exit. Pressed still shows a clearly lighter button. | PASS for hover and press colours. **Real mouse NOT proven:** OS mouse moves (SetCursorPos and mouse_event) never reached Unity's Input System here (`Mouse.current.position` stayed fixed, even for events queued into the Input System), so pointer enter, down, up and exit were fired through the EventSystem on the real button and the drawn colour was read. Controller focus (selected colour) not re-tested. Owner should hover it once with the mouse. |
| 63 | Opener option `Open Button While Open`: Nothing, Hide Button (default), Hide Object (pick an object, e.g. the button's Canvas). Hidden things are shown again on Close and focus returns to the button. Also applies when Start Closed is off. | PASS in Play (Nothing: button stays; Hide Button: hidden while open; Hide Object: Canvas hidden while open; all shown and button selected after close). Docs note added. |
| 64 | Play/Stop row: the directive now sits under its step, so it lines up with the step text (Quick start step 5, "Menu without game management" step 4). | PASS (still `h-docs-quickstart.png`) |
| Tests | Documentation EditMode 116 of 116. Lab compiles with no errors. 6.7 test project compiles with the changed files. | PASS |

Not done: 6.3 compile; Settings EditMode assembly result is in the background and is not recorded here. Existing menus in games keep the old row prefabs until Fill Rows runs again.
