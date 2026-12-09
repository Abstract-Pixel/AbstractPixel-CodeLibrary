# 25: owner walk 2 fixes (2026-12-08)

Items 49-64 in `OWNER-WALK-NOTES.md`. Same rules as ticket 24 (real input in Play, Unity-only stills, 6.3 and 6.7 compile, zero new warnings, commit by path, no pushing by builders; Orchestrator pushes after the checker's PASS).

## G. Setup windows (Sonnet medium): items 49-58
Done means: wiped SettingsStrangerTest copy (Quality reset, Preloaded Assets cleared), run Settings setup with Game Management "Yes": the chain Settings → Save System → Game Management runs in order without restarting at any script reload; paths show in full with the right slashes; picker sections collapsed with counts; Install button adds Cinemachine; stills of all three windows narrow and wide, resize bar idle/hover/drag.

## H. Menu, Opener and docs (Sonnet low): items 59-64
Done means: Play stills of every tab at 1280x720 and 1920x1080: rows visible, sliders and dropdowns share one column, subheadings orange and bigger; Reset this tab changes on hover and press (mouse and controller, real input); Opener's three choices work; docs Play/Stop row lines up with the step text.

## Builder redo (2026-12-09, Sonnet): tab lag fixed, items 49-65 rechecked

The owner said the lag was not fixed and many walk-2 items still failed. This section **replaces** the earlier builder tables (batch G, batch H, batch H gaps). Earlier PASS rows were not trusted; every row below was run again.

How: the lag in `../SettingsStrangerTest` (Unity 6.7 b11, Hierarchy window open). Items 49-65 in a throwaway copy `SettingsStrangerTest-E25-wipe` (Quality reset, Preloaded Assets empty, no Save System, no Game Management; deleted afterwards). Settings setup run with Game Management "Yes" from the first page to the last. Stills `25-stills/e-*.png` are Unity pixels only. Scripts: `AgentScripts/E25/` in the Lab project.

**Real OS mouse and keyboard cannot reach the 6.7 Editor from here.** Queued input events never moved `Mouse.current` or pressed keys. So the mouse was tested with EventSystem and UI Toolkit events (hover, down, up, drag) and keys with `SendEvent`, `moveHandler` and calls to the controller's own handler. Those are real code paths, not real hardware. What still needs a hand is listed at the end.

### Tab lag
Commit `f87a54a9`. Cause (found by the checker): a tab switch turned panels on and off (`SetActive`), and the Editor Hierarchy window redraws the whole UI tree for each one (130 to 260 ms). Fix: `TabPanel` keeps every panel active and hides it with its `CanvasGroup` (alpha 0, not interactable, no raycasts). Hidden rows are not selectable because `Selectable.IsInteractable()` honours the group. A new Play test, `SwitchingTabs_NeverTurnsAnObjectOnOrOff`, fails if a switch ever toggles an object (3 of 3 pass).

| Check | Result | Proof |
|---|---|---|
| Frame time of a tab switch, Hierarchy open | **PASS.** Before: 130 to 260 ms. After: worst 17 to 26 ms, average 16.7 ms (vsync). Steps: click-event switches across all five tabs, keyboard-move switches, number keys, the controller shoulder handler and navigation, 2495 frames in all. | `scratchpad/lag-result.txt` (probe `TabLagProbe.cs`, removed after) |
| Other spikes in the log | Only 20 to 30 ms frames (Editor noise, they also appear in idle steps) and **one 302 ms frame at the start of Play** (Editor scene setup, before any switch). | same file |
| Nothing toggles | PASS: the Play test above. | EditMode/PlayMode result |

### Items 49-65 (wipe copy)
| # | Item | Result | Proof / what I did |
|---|---|---|---|
| 49 | Paths not cut, slashes kept | PASS | `e-02-folder.png`, `e-07-menu-place.png`; typed a folder with `SendEvent` keys |
| 50 | Step circle centred on the large header | **Was wrong, fixed** (`fefa087b`): circle sat too high on the large header, now top 55 px for that header | `e-01-welcome.png`, `e-18-gm-p1.png`, `e-19-gm-circle-fixed.png` |
| 51 | Missing slash | **NOT reproduced. Root cause NOT found.** Typed paths keep their slashes in every window. Theory (page body rebuilt from `context.Folder`, which has its trailing "/" trimmed, while typing) has no code path behind it. | `e-02-folder.png` |
| 52 | Install button adds Cinemachine | PASS: pressed in the wipe copy, Cinemachine and TMP installed, warning gone | `e-04-picker.png`, `e-05-after-install.png` |
| 53 | Picker folded sections with counts | PASS | `e-04-picker.png`, `e-06-ultra.png` |
| 54 | Resize bar idle / hover / drag | **Was wrong, fixed** (`25d00eaa`): the 2 px line was too thin to grab, and hover overrode the drag colour. Now a 6 px grab strip with a 2 px line: faint idle, brighter on hover, white while dragging (hover cannot override). Narrow window: the list is at most 42% wide and its text re-wraps. **Hover/drag seen through UI Toolkit events; real mouse not proven.** | `e-25-resize-idle.png`, `e-26-resize-hover.png`, `e-27-resize-drag.png`, `e-30..35` narrow and wide |
| 55 | Game Management steps list and page names | PASS | `e-18-gm-p1.png`, `e-20-gm-menus.png` |
| 56 | "Use game management? Yes" note | PASS: note shown, Game Management setup opened next | `e-08-gm-yes.png`, `e-11-chain-start.png` |
| 57 / 65 | Chain: Settings, Save System, Game Management in order, ticks, circles, links | **Was wrong, fixed** (`fefa087b`): (1) the "N Settings on" count was 0 after a reload (now saved with the resume choices; unit test `ResumeChoices_KeepTheCountOfSettingsThatAreOn`), (2) the Settings link stayed unticked on its last page (now `OnLastPage` marks it done). Then ran the whole chain through: all three windows open in order, all link to green ticks. | `e-11..e-17`, `e-22-chain-all-done.png`, `e-23-settings-allset.png` |
| 58 | Windows resume after a script reload | PASS for all three windows: Settings, Save System and Game Management each came back on the same page after a real script reload (`// reload` edit). **Bug found and fixed** (`25d00eaa`): the Game Management All set page threw a NullReferenceException after a reload (no result saved); it now shows a plain card. | `e-14-save-after-reload.png`, `e-15-settings-after-reload.png`, `e-24-allset-after-reload.png` |

### Items 59-64 (wipe copy, Play, real menu)
Stills of all five tabs at 1920x1080 and 1280x720: `e-41-*-1080.png`, `e-42-*-720.png` (and `e-40-menu-first-1080.png`).

| # | Item | Result | Proof |
|---|---|---|---|
| 59 | Row backgrounds visible | PASS: rows read as rows on Display, Graphics, Audio, Gameplay | `e-41-Graphics-1080.png`, `e-42-Audio-720.png` |
| 60 | Slider and dropdown share one column | PASS: slider-plus-value starts at the dropdown's left edge (Graphics: Render Scale under Upscaler) | `e-41-Graphics-1080.png` |
| 61 | Subheadings orange and bigger | PASS: Quality and Upscaling are orange, larger than the row names | `e-41-Graphics-1080.png` |
| 62 | Reset this tab hover and press | PASS by stills: after 1 second the hover still is a little lighter than rest, the press still is clearly lighter, the description panel shows the Reset text on hover. The colour numbers I read were taken right after each event, in the middle of Unity's fade, so they are not final values. **Sent as EventSystem events; real mouse not proven.** | `e-43-reset-exit.png`, `e-43-reset-enter.png`, `e-43-reset-down.png` |
| 63 | Opener "Open Button While Open" | PASS in Play: Nothing keeps the button, Hide Button (default) hides it while open, Hide Object hides the chosen object; all shown again on Close. The scene had no Open button, so the test made a stand-in button. | probe output (`Menu25.OpenerChoice`) |
| 64 | Docs Play/Stop row | PASS: "Press Play" and "Stop Play" sit side by side under the step text, circle 5 on the same row | `e-44-docs-start-here.png` |
| 46 | Real mouse hover on resize bar / Reset | **Needs a human** (see below) | |
| Tab bottom | "Reset this tab" under the scroll area | Audio (short tab): fully visible. Graphics and Display (long tabs): the button is at the end of the scroll list, reached by scrolling, not clipped. | `e-42-Audio-720.png`, `e-41-Graphics-1080.png` |

### Tests and compile
- Settings EditMode 300 of 300, Onboarding 13 of 13 (6.7 test project, with the final code). Compile: no errors, no new warnings (the warnings in the Console are the tests' own on-purpose messages).
- **6.3 compile NOT done** (not installed). Changes use APIs older than 6.3. Version guards: none needed.

### Not proven (needs a human hand)
1. Real mouse hover and drag on the resize bar (54) and hover on Reset this tab (62): events were sent, hardware was not.
2. The feel of the tab switch with real keyboard and controller (frame times are good, smoothness is not judged by me).
3. Item 51's real cause (could not repeat it).
4. 6.3 compile in Rally.

### Owner, please try this
1. Open the Hierarchy window, press Play, click through all five tabs: no stall.
2. Same with keyboard (left/right) and the controller shoulders.
3. Run Settings setup in a copy with Game Management "Yes": all three windows run in order. Edit any script mid-way: the window comes back on the same page.
4. Drag the steps-list resize bar: faint line, brighter on hover, white while dragging.
5. Hover and press "Reset this tab" with the mouse. If a slash is missing in any path, send me a still.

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
| Lag | Fix | **Superseded: fixed later in `f87a54a9` (panels no longer turned on or off); see "Builder redo". Original note: no code change.** Showing or hiding a panel changes the scene tree; the Editor Hierarchy redraws a very large UI tree (about 140 ms). A build does not have a Hierarchy window. To judge the animation, close the Hierarchy window (or test a Development build). | |
| Lag | Old leads 1 to 3 | Not the cause (row alpha did not flicker; one steady value). Left unchanged. | log |
| 58, 54, 62, 52, 51, stills, wipe run | NOT RUN this pass (time spent on the lag). Still open from the table above. | | |
| Review | "25 G:" grep review | PASS (earlier checker table) | |
