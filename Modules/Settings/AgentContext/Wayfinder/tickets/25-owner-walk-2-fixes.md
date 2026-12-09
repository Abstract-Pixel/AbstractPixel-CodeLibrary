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

## Batch G + lag builder report (setup windows, chain look, tab switching)

Tested in `../SettingsStrangerTest` (Unity 6.7 b11, library clone on the commits "25 G: ..."). The project already had Save System and the Game Copy set up, so it was **not a wiped copy**. Stills in `25-stills/g-*.png` (Unity window pixels only, 820x640; narrow and wide sizes were not captured).

| # | Item | Result | Proof |
|---|---|---|---|
| 49 | Paths never cut: each part keeps its "/", wraps between parts, folders dim, file name bright | PASS | `g-made-chips.png`, rail "What this step changes" |
| 50 | Step circle centred on the logo and pill header (top 14 to 27 px) | PASS (looks centred in both Settings and Game Management) | `g-made-chips.png`, `g-gm-rail.png` |
| 51 | Missing slash: no code path joins folders without "/". The `Assets/ProjectServicesSettings` folder in the test project is a real folder made from a typed folder name, so the page showed what was typed. Paths on the Made page are now dark chips with a Select button. | Chips PASS. **Root cause of the missing slash NOT proven** (could not repeat it). | `g-made-chips.png` |
| 52 | Install button under package warnings (Cinemachine adds the package; BroAudio opens the Asset Store search) | PASS for the button showing. **Clicking Install NOT run** (would change the test project). | `g-picker-collapsed.png` |
| 53 | Picker: one folded section per Category, "N of M picked", All/None buttons | PASS | `g-picker-collapsed.png` (4 sections, collapsed) |
| 54 | Resize bar 2 px, lighter on hover, white while dragging | Code done. **Not seen** idle/hover/drag (no real mouse in Unity here). | none |
| 55 | Game Management window has the steps list; page names fixed (they showed class names) | PASS | `g-gm-rail.png` |
| 56 | "Use game management? Yes" note says Game Management setup runs next | Code done, unit tested chain order. **Not seen in a still.** | `SettingsSetupChainTests` |
| 57 / 65 | Chain: steps list "SETUPS" with numbers, ticks, joined by a line; page chain with circle, line and button (muted yellow / highlighted next / green with tick, button greyed). Next opens each missing setup in order. The steps list and its preview now refresh when a setup finishes. | PASS look for Settings + Save System done/missing. **Game Management link, the circle animation to green and a full Next-opens-each run NOT seen.** | `g-chain-save-done.png`, `g-chain-save-missing.png` |
| 58 | Windows keep their place through a script reload | PASS for Settings (page 8 of 9 kept over two real script reloads, `codeLoadCount` 6 to 7; saved place read from SessionState) and Save System (page 3 of 5 kept over a reload). **Game Management reload NOT run; the real Save System "save files" write was NOT run** (project already set up); wiped-project chain NOT run. | eval output in this session |

### Tab switching lag (mouse and keyboard, not controller)
Not reproduced, and **no fix made on purpose**. In Play I recorded, per frame, the selection, both panels' fade and the first row's alpha, for three paths: a pointer click on the tab, keyboard-style selection of the tab button, and the controller shoulder call. All three give the same smooth fade (alpha 0.25 to 1.0 over 13 frames, old panel 0.75 to 0, selection stays on the tab button, row alpha constant, rows laid out on the first fade frame). So the layout, fade and row-colour code do not differ by device. What I could not do: real OS mouse and real keyboard reached Unity only through code (queued mouse events never changed `Mouse.current.position`, same as the earlier note). Things found by reading that differ by device and could cause a selection jump: `AutoSpatialNavigation` clears the selection on any mouse movement and re-selects the button closest to the last pointer position after a keyboard press; the controller path alone selects the new tab's first Row in `TabPanel.SetFirstElementSelected`. Also seen: the DualSense on this machine reported its left stick at (-0.98, 0.17) while idle, which made `SettingsRowRepeater` walk the selection on its own (Reset button, then a Slider, then a Dropdown within 1.5 s). Check the stick before judging any selection test.

### Batch H gaps
| Gap | Result |
|---|---|
| 6.3 compile | **NOT done**: only Unity 6.7 b11 and 7.0a16 are installed here (Rally's 6000.3.15f1 is not). Changes use APIs older than 6.3 (UI Toolkit Foldout, SessionState, EnableInClassList). 6.7 compile has no errors. |
| Settings EditMode tests | Settings assembly 299 of 299 passed, Onboarding assembly 13 of 13 passed (6.7). |
| Reset this tab, controller-style focus | PASS: selected by the EventSystem (what a controller does), drawn colour (0.16, 0.16, 0.16, 0.60) against resting (0, 0, 0, 0.40). Real mouse hover still not run. |

## Checker (2026-12-09): BLOCKED on real OS input

The computer-use access request for Unity timed out (owner not at the screen to approve), so no real mouse or keyboard test could run. Nothing below is marked PASS that was not seen. Nothing was changed in code.

| # | Check | Result | Proof |
|---|---|---|---|
| Lag | Reproduce with real mouse/keyboard, fix, re-verify | **NOT RUN (no real input)**. No fix made: a guess without a repro could make it worse. | none |
| 58 | Wiped-project chain over script reloads | NOT RUN | none |
| 54 | Resize bar idle/hover/drag | NOT RUN | none |
| 62 | Reset this tab, real-mouse hover | NOT RUN | none |
| 52 | Install Cinemachine click | NOT RUN | none |
| 51 | Missing slash root cause | NOT RUN | none |
| Stills | Narrow and wide stills of the three setup windows | NOT RUN | none |
| Review | "25 G:" diff: no `var`, no one-line `if`, no file over 400 lines | PASS (grep of the added lines) | diff 14e2ff14~1..242658fb |

### Lag: leads found by reading (for the next run with real input)
1. `SettingRowBackground` sets `isPointerOver` only from pointer enter/exit events. With a real mouse resting over the panel, the new tab's rows appear under the cursor, so the row under it fades 14% to 24% (hover) while the panel fades in. Synthetic events never moved the pointer, so the builder could not see this. Likely cause of "row alpha flickers" for mouse. Candidate fix: ignore hover until the pointer moved since the switch, or until the fade ends. Not applied (unproven).
2. `AutoSpatialNavigation.DetectMouseMovementAndDeselect` clears the selection on any mouse movement above a threshold, and sets "waiting for controller". A real mouse jitter during a keyboard switch clears the selection, then the next key press re-selects the row nearest the last pointer position (`SelectClosestButtonToLastPointerPosition`). This looks like a "selection jump" on keyboard after mouse use.
3. `TabPanel.SetFirstElementSelected` runs `Canvas.ForceUpdateCanvases()` in the switch frame (a layout of the whole menu); this is a possible single-frame hitch for keyboard/controller only (mouse returns early).
Next step: with real input, record selection and the hovered row's alpha per frame while clicking tabs and pressing keys; test lead 1 first (move the cursor off the panel and compare).

Checker update (2026-12-09, later): access was granted, but only for the Unity 7000.0.0a16 Editor. The app list has one name, "Unity", and it always resolves to the 7000 program; the 6.7 b11 Editor (SettingsStrangerTest) cannot be named or picked, so real input into it is still impossible. All "NOT RUN" rows above stay NOT RUN. Fix for the next attempt: owner grants the 6.7 Unity program in the approval card by hand, or runs the lag test on a 7000-based project.

## Checker 2 (2026-12-09): tab lag cause found, owner-assisted real input

Owner clicked tabs, used keyboard and controller in Play (6.7 b11, SettingsStrangerTest) while a per-frame probe wrote a CSV (`AgentScripts/Check25/lag-log.csv`, probe `LagRecorder.cs`). Owner said the lag also happens with the controller, and is an animation stutter.

| # | Check | Result | Proof |
|---|---|---|---|
| Lag | Cause | **Editor Hierarchy window, not game code.** Every tab switch showed exactly one frozen frame of 130 to 185 ms inside the 13-frame fade (71 frames over 50 ms in 35 s). Fade alpha, row alpha (steady 0.04), selection and hover are all smooth. Main-thread time of those frames is about 16 ms, so the stall is outside the game loop. Panel `SetActive` plus layout measured 2 to 8 ms. | log CSV; synthetic switches by code (no input) gave the same ~140 ms |
| Lag | Confirm | **PASS**: with the Hierarchy window closed, the same four code-driven tab switches ran at a steady 16 to 17 ms, no spike. With it open: 130 to 160 ms on every switch. | eval output this session |
| Lag | Fix | **No code change.** Showing or hiding a panel changes the scene tree; the Editor Hierarchy redraws a very large UI tree (about 140 ms). A build does not have a Hierarchy window. To judge the animation, close the Hierarchy window (or test a Development build). | |
| Lag | Old leads 1 to 3 | Not the cause (row alpha did not flicker; one steady value). Left unchanged. | log |
| 58, 54, 62, 52, 51, stills, wipe run | NOT RUN this pass (time spent on the lag). Still open from the table above. | | |
| Review | "25 G:" grep review | PASS (earlier checker table) | |
