# 09 Create Settings: check report (checker A, part 1)

Library main at start d3c2c277. Checker commit: 4f089ba9 (lint fixes). No verdict (part A).

## Passes

| Row | Kind | Result | Evidence |
|---|---|---|---|
| State: Lab compile | - | PASS | wait_compile FRESH, 0 errors |
| Settings EditMode | TEST | PASS 143/143 | run after 4f089ba9 |
| GM EditMode | TEST | PASS 583/583 | includes renamed ReadyLines_SettingsCopy / ReadyLines_ExistingMenu |
| Lint Settings (--since 8b6aff25) | - | 0 errors | |
| Lint fixes (orchestrator list) | - | FIXED 4f089ba9 | MakeCard body split (WatchPrefabField); two test names shortened. MakeCard still has 6 parameters: older than this ticket (the method was not changed by 09), left |
| 6.7 compile (GmStrangerTest, library d3c2c277) | - | PASS | console 0 errors after open |
| 8 Order: GM onboarding first, then Create Settings | PLAY | PASS | stills/c-o8-01..08. Real clicks through all 7 GM steps (Settings ticked on Main Menu and Pause). Ready line 4: "Settings menu, copied from the Settings module, opening over Main Menu and Pause. Create Settings will find it and not copy it again". Result: Settings Menu + Registry + Rows/5 in Assets/GameManagement/Menus, label MadeByGameManagementOnboarding, Registry in Preloaded Assets, Quality still Mobile,PC (GM did NOT add Ultra: correct). Then Settings Page real click Create Settings -> dialog "Settings is already set up, by game management onboarding: Assets/GameManagement/Menus/Settings Menu.prefab / Nothing new was copied. / Added Ultra to the project's quality levels and to the Graphics Preset." [Select, Close]; real Enter = Select -> the menu prefab selected; Quality = Mobile,PC,Ultra; still 1 menu, 1 Registry |
| Ultra (GM must not add it) | PLAY | PASS | as row 8 |

## Found (not fixed yet)

- F1 (must-have 9, partial): GM's last page ("All set") says "Every menu you picked is copied from the library, so no menu needs work" while the copied Settings menu's tabs are empty until Fill Rows is pressed on each tab. It also does not say what Settings onboarding will still do (Fill Rows, Ultra). The Ready page (step 6) does carry the one plain line. Likely small: one "Still yours to do" item when the Settings module made the menu. File: GM Onboarding Window, the "All set" page / OnboardingPlan.StillYoursSteps.
- F2: Create Settings' "already set up" dialog does not name the next step (Fill Rows on each tab), unlike its own last page.
- F3 (6.7 warnings, probably older than 09): on Registry import 6.7 logs "MouseXSensitivitySetting / HorizontalCameraInversionSetting / UpscalerSetting is being serialized by [SerializeReference], but its parent type BaseSetting`1 is missing [Serializable]" (x2, also from the import worker). Check against GmStrangerTest WARNINGS.md before calling it new.
- F4 (pipeline): the Settings Page still from `capture editor_window` crops the window's tab strip (about 17-26 px), so click points read from the still miss by that much. Use the button's worldBound + window position instead.
- F5: a "Set up the scene system" onboarding window opens by itself in GmStrangerTest after the GM onboarding run (not this ticket's code; noted).

## Stopped: Windows Security window (checker A, part 1)

During order 7 (Create Settings first), after a real click on Create Settings the Editor blocked on the folder picker. The
picker never showed up in UI Automation. A **Windows Security** window (process PickerHost) was open on the desktop.
My next real Enter key was sent WITHOUT a focus call first, so it may have gone to that window. Owner rule: never touch
Windows Security. I stopped all real input at once, force-closed the GmStrangerTest Editor (`unity close --force`),
and restored the project (git checkout of Assets/GameManagement and both ProjectSettings files; nothing new was left).
The owner should look at that Windows Security window.

## Handover for the next checker A

Repo state: library main 4f089ba9 + this report commit. GmStrangerTest: Editor CLOSED, project at its commit (plus the
old untracked BroAudio, manifest and MultiplayerManager changes from before). Its library clone is detached at d3c2c277
(move it to library main first: `git fetch <Lab library> main; git checkout --detach FETCH_HEAD`).
Reopen: `unity projects open . --args "-force-d3d11" --until-ready` from GmStrangerTest. On open, two setup windows
(game management, scene system) open by themselves: close them by eval before starting.

Still to do (in order):
1. Order 7 PLAY: Create Settings first. The folder picker is a native window the CLI cannot read; the Editor CLI hangs
   while it is open. Always `focus` GmStrangerTest right before any key. Check first that no Windows Security / other
   non-Unity window is in front. Then GM onboarding (reopen its window AFTER Create Settings: it reads the existing menu
   when it opens): step 4 Settings card should offer "Use your existing Settings menu" with the question; Ready line names
   the path; after Set up still 1 menu.
2. Must-have 6 hand-over path (GM onboarding "Use my own" = the menu copy; record each manual step).
3. Int slider Row PLAY (Add Setting an IntSliderSetting, Fill Rows, drag in Play: whole numbers).
4. Owner clip (both orders, ends with the menu open and its scroll bar working; 480p, under 2 MB, inside Unity).
5. F1 and F2 above (small fixes, then recheck the two pages).
6. "From ticket 08b": missing-script row with Remove on the Settings Page (`SettingsListCard.AddRowsOfGroup` skips null).

Click tips: window positions from eval (`EditorWindow.position`); move a floating window to x 2000, y 120 (the 6.7
Editor is on the second screen). For a button, use its `worldBound` (eval) plus the window position: the
`capture editor_window` still crops the tab strip. The GM setup window's still matched its position exactly.
`unity command editor status` prints the text of an open DisplayDialog (useful), but hangs on a native folder picker.

---

# Checker A, session 2 (2026-12-05)

GmStrangerTest had crashed (Unity Bug Reporter from 1:26 AM still open, left alone); reopened with the unity CLI. Its
library clone was moved to library main 427671a1, plus the fix below copied in. Real input went only through two
scratchpad helpers that refuse unless the window in front / under the mouse belongs to the GmStrangerTest Unity process.
The Windows Security window (PickerHost) was never focused, clicked or typed into.

## Passes

| Row | Kind | Result | Evidence |
|---|---|---|---|
| 7 Order: Create Settings first, then GM onboarding | PLAY | PASS | stills c2-o7-01..11. Real click Create Settings -> native folder picker (real clicks: Up, New folder, typed "gamesettings", Select Folder) -> last page: "Made your Settings ... in Assets/gamesettings. / The Registry is in Preloaded Assets ... / Added Ultra ... / Next: put the Settings Menu under your Canvas and press Fill Rows on each tab panel. / Game management's setup can use this menu ...". Quality Mobile,PC,Ultra. Menu's 4 Row slots point at the copied Rows. Then (Assets/GameManagement removed first, as the first checker did, so GM onboarding runs fresh) GM onboarding by real clicks: Settings card = "Use your existing Settings menu" with "Use your existing Settings menu as the Settings sub-state? Assets/gamesettings/Settings Menu.prefab. Nothing new is copied."; Ready line 4 names the path. After Set up: 1 Settings menu, 1 Registry, no copy in Assets/GameManagement/Menus; StateMenuReactor (Settings state, content = Content) and BackRequester on the menu, Back Button -> BackRequester.Back. Real click Create Settings again: "Settings is already set up, by Create Settings: Assets/gamesettings/Settings Menu.prefab / Nothing new was copied. / Ultra was already a quality level." [Select, Close]; real Enter = Select works. Console 0 errors (6 warnings = F3) |
| Int slider Row | PLAY | PARTIAL, CONTINUE | A game script `DifficultySetting : IntSliderSetting` (1..10) added through the Settings Page by real input (+ Add Setting, typed "difficulty", Down x3, Enter = "Difficulty Setting into Gameplay"). Fill Rows made an Int Slider Row for it (after fix F7). In Play: slider wholeNumbers=True, min 1, max 10. NOT done: changing it with real input. Real Right arrow x3 (Game view focused by eval, Editor in front) did not move it: unknown if the keys reached the Game view. Still c2-int-02 |
| Hand-over path (must-have 6) | PLAY | NOT STARTED | out of context |
| Create Settings clip | - | NOT STARTED | out of context |

## Found and fixed

- F7 (fixed, library main, see commit): **Fill Rows throws a NullReferenceException** on any tab panel that has
  `AutoVerticalNavigation` (all four tabs of the Game Copy menu) outside Play mode: `RowFiller.RebuildNavigation` ->
  `AutoVerticalNavigation.BuildNavigation` loops `allSelectables`, which only `OnEnable` fills. The Rows were added,
  then the throw skipped `MarkChanged` and the log line. Fix: `BuildNavigation` reads the children first when the list
  is null (3 lines, `Core/Runtime/CommonUtilities/UiUtilities/AutoVerticalNavigation.cs`). Rechecked: Fill Rows on all
  4 tabs, no error (Display +9, Graphics +11, Audio +5, Gameplay +8). No EditMode test added yet: checker B, please add
  one (AutoVerticalNavigation with two Buttons, BuildNavigation in Edit mode, no throw, Up/Down linked).

## Found, not fixed

- F6 (must-have from planning, BUG-LIST B1): card 5's "Fill Rows on every tab" (and its Settings Menu field, Copy the
  menu, Copy a Row type) are still disabled placeholders (`SettingsPage/LaterCards.cs`). The ticket says "Fill Rows on
  every tab is also a button on card 5. Wire both".
- F8: Add Setting gives the new int Setting Default 0 while its Min is 1, and an empty display name. In Play the Row's
  label shows "0" while the slider sits at 1. Partly my test class (no default), but the page could clamp the Default
  into the range. Also the Add picker offers "into Controls", a Category with no tab in the menu.
- F1 confirmed in order 7 too: GM's "All set" page says "Every menu you picked is copied from the library, so no menu
  needs work" although the Settings menu was the existing one and its tabs are empty until Fill Rows.
- NOT SURE: in my bare test scene (new Canvas, default Canvas Scaler) at 1280x720 the menu sits off the left edge and
  Back overlaps Reset to Defaults (still c2-int-02). May be my Canvas, not the menu; check in a game Canvas.

## Handover for the next checker A

GmStrangerTest Editor is OPEN (pid 70432), state = after order 7: Assets/gamesettings (Game Copy, Difficulty added,
Registry saved), Assets/GameManagement made by GM onboarding (the tracked one was deleted first: restore with
`git checkout -- Assets/GameManagement ProjectSettings` + delete the new untracked files), Assets/CheckerScripts
(DifficultySetting.cs, IntCheck.unity: Canvas + menu instance with Content on, StateMenuReactor and BackRequester
switched off). Its library clone has the F7 fix copied in (uncommitted there; same as library main after my commit).
Still to do:
1. Int slider with real input: open IntCheck.unity, Play, menu Content on, Gameplay tab; drag the Difficulty slider's
   handle with the real mouse (Game view: map slider rect from RectTransform corners, Screen 1280x800) or real arrow
   keys with the Game view truly focused (click into the Game view first). Expect whole numbers 1..10 and the label to
   match.
2. Hand-over path (must-have 6): fresh project state, Create Settings, then GM onboarding with "Use my own" + the menu
   copy; record each manual step (DESIGN 11.3).
3. Create Settings clip (480p, under 2 MB, from inside Unity, videos/ here), finished UI only.
4. Then restore GmStrangerTest (git checkout + remove gamesettings, CheckerScripts, the clone's change).
Helpers used (scratchpad, not kept): a key sender and a clicker that first check the window's process id; folder picker
controls read with UI Automation (read-only).

VERDICT: pending (checker A, CONTINUE: int slider real input, hand-over path and clip still open; bug list B1 open)

---

# Checker A, session 3 (2026-12-05)

GmStrangerTest Editor open (pid 70432), library clone as left by session 2. Real OS input only through scratchpad
helpers that refuse unless the GmStrangerTest Unity process owns the window in front / under the point. Windows
Security (PickerHost, still open on the desktop) never touched.

## Passes

| Row | Kind | Result | Evidence |
|---|---|---|---|
| Int slider Row (must-have 2) | PLAY | PASS (Input System device events) | stills c3-int-01..04. IntCheck.unity, Play, Gameplay tab, Difficulty (`IntSliderSetting` 1..10). Drag of the handle: values 6, 5, 10 (past the end), back to 1; whole numbers only, the label matched each time, the Setting's `CurrentValue` followed (1 at the end). See "Input note". |
| Hand-over path (must-have 6) | PLAY | PASS, manual steps below | stills c3-hand-01..06. Real clicks through game management's setup: Main Menu and Pause with "Include a Settings screen", Settings card "Use my own", prefab picked with the real object picker (typed "settings menu", Enter). Ready line 4: "Settings menu: your prefab gets a menu reactor on its root. It opens over Main Menu and Pause". Result: `StateMenuReactor` on the menu root, State = Settings, Content = `Content` (the right part); no copy made (one Settings Menu in Assets); Main Menu's Settings Button → `StateButtonRequester.Enter`. Play (HandOver.unity): Main Menu shows, Settings Button opens Settings (Main Menu hides), Back Button returns, a Down key selects the first control (Display tab, the tabs have no Rows yet). Console: no game errors. |
| Create Settings clip | - | NOT RECORDED | the menu is not finished UI yet: B2 (off screen at 1280x800) and empty tabs until Fill Rows. Owner rule: clips of finished, working UI only. Record after B2. |
| 08b missing-script row | - | BUG LIST B3 | needs a new row kind + Remove with Undo + a check with a deleted class; did not fit before my context limit |

## Manual steps the hand-over needed (DESIGN 11.3; game management's own-menu path NOT changed)

1. Menu prefab already in Assets (the Game Copy is): nothing.
2. Setup window step 4, Settings: "Use my own" + pick the prefab (the object field is empty by default even though the
   window already knows the Game Copy's path).
3. Remove the game's own open/close (none in my scene).
4. Opening button: already wired, because Main Menu was a library copy with "Include a Settings screen".
5. Add a **Back Requester** (State = Settings) to the menu root and point the Back Button's On Click at
   `BackRequester.Back` (gap 1, as DESIGN says; "All set" page names it only as "wire your buttons").
6. **Escape does nothing** until the Back Requester's **Back Action** is set by hand: onboarding never sets it (not even
   on its own copies). DESIGN 11.3 step 6 expects Escape to leave: add this to the steps or to the gaps list.

## Found

- H1 (small, game management window): with "Use my own" chosen on the Settings card, the line "Use your existing
  Settings menu as the Settings sub-state? ... Nothing new is copied." still shows under the radio buttons
  (still c3-hand-01/03). It should show only for the first choice. `OnboardingPathsPage.cs` near line 98.
- B2, B3: bug list.
- Input note (pipeline): in this 6.7 Editor, OS-injected input does not reach the Input System in Play mode: keyboard
  never updates, mouse buttons arrive but the position never moves (also with `AllDeviceInputAlwaysGoesToGameView`).
  Real clicks and keys work on Editor windows (setup window, object picker). Play-mode rows were driven with
  `InputSystem.QueueStateEvent` (mouse and keyboard states), which runs the real EventSystem, input module, slider
  drag and button code. OWNER (1 minute, optional): in IntCheck.unity drag the Difficulty slider with your own mouse.
- F1, F2, F6 (B1), F8 from sessions 1-2 still open.

## Handover for checker B

GmStrangerTest Editor OPEN (pid 70432), Play stopped, scene HandOver.unity. Project state: Assets/gamesettings (Game
Copy, now with StateMenuReactor + BackRequester from the hand-over), Assets/GameManagement made by my setup run,
Assets/CheckerScripts (DifficultySetting.cs, IntCheck.unity, HandOver.unity). Restore when done:
`git checkout -- Assets/GameManagement ProjectSettings`, delete the untracked Assets/gamesettings, Assets/CheckerScripts
and new Assets/GameManagement files, and reset the library clone's F7 copy. Open: B1, B2, B3, H1, F1, F2, F8, the clip
(after B2), F7's EditMode test.

VERDICT: pending (checker A done with its rows; open bug list B1-B3 blocks a PASS)

---

# Checker B (2026-12-05)

State: library main 1b0bd50c (bug round). GmStrangerTest's library clone moved from 427671a1 to 1b0bd50c (its local
AutoVerticalNavigation change was the same code as main, line endings only). 6.7 compile clean (0 errors). Lint since
51786cbf: 2 files, 0 errors, 0 warnings. Test suite not rerun (bug round's 144/144 stands; nothing changed since).
GmStrangerTest restored first (checker A's copy was older than the B2 fix), then a fresh Game Copy made from 1b0bd50c
(`GameCopyMaker.Make` + `UltraQualityLevel.AddWhereMissing` by eval: Create Settings' own button flow already PASSED in
order 7), Fill Rows on all four tabs (+9, +11, +5, +7). Game view set to fixed 1280x800 / 1920x1080; Editor kept ticking.

## Rows

| Row | Kind | Result | Evidence |
|---|---|---|---|
| B2 re-check | PLAY | FAIL under the game's Canvas, PASS as its own Canvas | Menu under a new default Canvas (DESIGN 11.2 step 2): at 1280x800 the menu's own Canvas Scaler is ignored (nested Canvas), Display panel runs to y 69 over Back, dropdowns overlap the description title, slider numbers wrap (`cb-b2-1280-under-game-canvas.png`). Same menu moved to the scene root: Display and Graphics (11 Rows, longest) fit at 1280x800 and 1920x1080, no overlap (`cb-b2-1280-owncanvas*.png`, `cb-b2-1920-owncanvas-graphics.png`). Tabs switched by invoking the tab button (layout check only). |
| B3 re-check | LOOK + real input | PASS | Temp `IntSliderSetting` class added to Gameplay, class deleted, page reopened: "Missing script" + Remove at the end of Gameplay (`cb-b3-1`). Real mouse click on Remove (guarded clicker, Unity reported the button hovered first): Gameplay 8 to 7, row gone (`cb-b3-2`). Real Ctrl+Z: back to 8 with the null entry, row back (`cb-b3-3`). |
| Create Settings clip | - | NOT RECORDED | prompt: only after B2 passes. Also no scroll bar exists to show (B4). |

## Review (part B, bug-round code only)

- `SettingsListCard.MissingScriptRow`: clear names, tooltips say what to do. Nit: in the all-Categories view, a null
  entry first in its group shows before that group's title is added, so it sits under the previous group's title.
- Test `RemoveMissingScriptUndoes` would pass without the new code: it checks the old `SettingsListEdit.Remove` with a
  null entry. The new part (the row) is a LOOK item and is now covered by the real-input check above.
- `BaseSettingsMenu.prefab`: anchors stretch as described; root Canvas Scaler Scale With Screen Size, 1920x1080, match
  0.5. Works only when the prefab root is a root Canvas (see B2).

## Bugs

- B1 OPEN (not in my rows). B2 REOPENED. B3 CLOSED. B4 OPEN (new: no scroll view). H1, F1, F2, F8 still open from
  checker A.
- My own slip: a `unity command editor quit` ran from inside the library folder and closed the **Lab** Editor (7000.0.0a16;
  nothing unsaved; it crashed at quit as TRAPS says). Bug reporter closed without sending, Lab reopened, ready.

## Repo state

GmStrangerTest: Editor CLOSED, project restored (Assets/GameSettings, Assets/CheckerB, PC_RPAsset Ultra deleted;
ProjectSettings.asset and QualitySettings checked out). Left as before: BroAudio, manifest, MultiplayerManager,
SAMPLES-CHECKS.md. Its library clone is at 1b0bd50c. Two custom Game view sizes ("checker 1280x800/1920x1080") were added
to its Game view size list (Editor prefs only). Reopen: `unity projects open . --args "-force-d3d11" --until-ready`.

VERDICT: FAIL (B1, B2, B4 open)

---

## Checker B2 (re-check after bug round 2, 2026-12-05)

State: library main d11564e0. GmStrangerTest (6.7.0b4) library clone moved 1b0bd50c -> d11564e0, compile clean. Lint since
a5367c54: 0 errors, 0 warnings. Tests not rerun (builder's 145/145, no code change since). Fresh Game Copy in
`Assets/CheckerB2` (`GameCopyMaker.Make` + Ultra added), Fill Rows on all tabs (+9, +11, +5, +7). Scenes:
`UnderGameCanvas.unity` (menu prefab dragged onto a default Canvas: Screen Space Overlay, Constant Pixel Size) and
`OwnCanvas.unity` (menu at the scene root). Both scenes have 6 extra copied Graphics Rows (17 Rows) to force scrolling.

| Row | Result | Evidence |
|---|---|---|
| 1. B2 fit | PASS | Play, Game view truly 1280x800 and 1920x1080 (both Game view tabs set), Display + Graphics, both setups: every part on screen, no overlap, no one-letter wrapping ("Screen Space Ambient Occlusion" wraps by word at 1280 under the game Canvas). Stills `cb2-b2-{1280,1920}-{game,own}-canvas-{Display,Graphics}.png` |
| 2. B4 scroll + real keys | FAIL (scroll follows: yes; keyboard walk: no) | See BUG-LIST B4. Real OS keys reach nothing: the 6.7 Editor's Input System never updates in Play (Keyboard.lastUpdateTime stays at 0.17 s), and a dev player built from the scene (`Builds/CheckerB2`) logged no key either while it was in front. A Windows Security (PickerHost) window is open and covers the left of the screen, likely holding the keyboard; not touched (owner rule). Rows driven by `InputSystem.QueueStateEvent` keyboard states (same Event System path) |
| 3. Create Settings clip | NOT RECORDED | needs rows 1 and 2 to pass |

Found:
- B4 keyboard walk (above). Plus: keyboard arrows never start a selection in the menu; only a gamepad does (Core
  `AutoSpatialNavigation`, by design today). A keyboard-only player can't enter the list. Ticket 17 area.
- Trap, not a bug: dropping the menu prefab at the scene root and then moving it under a Canvas gives it zero size
  (it keeps the root Canvas's anchors). Dragging it straight onto the Canvas works. Worth one line in DESIGN 11.2 / README.
- Look: the plain menu has no backdrop; light labels are hard to read over a bright sky (Field Of View, VSync rows).

OWNER (2 minutes, once the Windows Security window is closed): GmStrangerTest, open `Assets/CheckerB2/UnderGameCanvas.unity` (it still has the 6 copied Graphics Rows),
Play at 1280x800, click Graphics, click the first dropdown's frame (not the arrow) then press Down repeatedly. Expect
each Row in turn, the list scrolling with it, never the tab buttons.

## Handover for the next checker
GmStrangerTest Editor OPEN, Play stopped. Left in place for the B4 re-check: `Assets/CheckerB2` (Game Copy, scenes,
`B2Probe.cs`), `Builds/CheckerB2`, Ultra quality level and Preloaded Assets entry from the Game Copy. Restore when done:
delete `Assets/CheckerB2` and `Builds/CheckerB2`, `git checkout -- ProjectSettings`. Next: after a B4 fix, rerun row 2
with real Graphics Settings only (no copied Rows), then the clip.

VERDICT: FAIL (B4 reopened; B1 and older open items unchanged)


## Checker B3 (re-check after bug round 3, 2026-12-05)

State: library main ff3144a9 (B4 fix). GmStrangerTest (6.7.0b4) library clone moved d11564e0 -> ff3144a9, then 93e78bc3;
compile clean. Lint and tests not rerun (builder B3: Core 11/11, Settings 145/145; my only change is asset data).
Scene `Assets/CheckerB2/UnderGameCanvasRealRows.unity` (menu under a default game Canvas; Graphics has 11 real Rows plus
6 copied Rows, the only way to make it longer than the view at 1280x800). Game view 1280x800 (Unity shows it at 0.55 scale).

Real input: scratchpad helper that refuses unless the front window (and the window under a click) is the GmStrangerTest
Editor. Keys now reach the Input System in Play: the earlier tool sent arrows without their scan code and extended flag.
A floating Project Settings window covered the Game view; I closed it (Editor UI only). Windows Security windows untouched.

| Row | Result | Evidence |
|---|---|---|
| 1. B4 walk with real keys | PASS (walk); entry by script, see B5 | Graphics: script selected the first Row (keyboard can't get in: B5), then real Down x19: Rows 0,1,2,3,5,6,7,8,9,11,12,13,14,16 (4, 10, 15 are greyed: Render Scale, Upscaler Quality), Reset to Defaults, Back; scroll 1.00 -> 0.89 -> 0.47 -> 0.00, every Row inside the view. Real Up from Reset: same Rows back, scroll 0.00 -> 1.00, first Row Up -> GraphicsTabButton. Display tab (real Rows only, scrolls) fully by real keys from the tab button: Down to Back, Up back, first Row Up -> DisplayTabButton. Stills `cb3-b4-*`, log `stills/cb3-b4-walk-log.txt` |
| 2. Create Settings clip | DONE | `videos/create_settings_menu_display_tab_keyboard_and_wheel.mp4` (44 s, 640x400, 10 fps, 117 KB): menu from Create Settings + Fill Rows, Display tab walked by real arrow keys to Back and up again, then the real mouse wheel; scroll bar moves. Display tab only, so the copied Graphics Rows stay out of the clip. Frames checked (2, 14, 25, 30, 40 s) |
| 3. B4 state | CLOSED | BUG-LIST B4 |

Found and fixed:
- F1 (fixed, 93e78bc3): the registry template had no name or description for Upscaler and FPS Counter, so those two Rows
  showed the Row prefab's placeholder text "Screen Space Ambient Occlusion" (in every game made with Create Settings since
  ticket 06) and an empty description. Template now says "Upscaler" and "FPS Counter" with one-line descriptions. Checked:
  Unity reads the new names from the package template; Play shows "FPS Counter" (still `cb3-fps-counter-label-fixed.png`).
  A Game Copy made before the fix keeps the empty names (Make reuses an existing copy); I patched the CheckerB2 copy by
  hand for the clip. Worth a later EditMode test: every enabled template setting has a name.

Found, not fixed:
- B5 (bug list): keyboard can't stay on any tab but Display (Core `AutoSelectUIOnEnable` clears the selection for anything
  but a gamepad; `SelectOnKeyboardNavigation` then picks the Display tab button). Ticket 17 owns it.
- Small: Down from Back goes to the Display tab button (switching tabs) even from the Graphics tab. Spatial wrap; ticket 17.

## Handover for checker B
GmStrangerTest Editor open, Play stopped, library clone at 93e78bc3. My temporary logger and folder are removed. Still in
place from checker B2 (not mine, its restore steps above still apply once nobody needs them): `Assets/CheckerB2`,
`Builds/CheckerB2`, Ultra level and Preloaded Assets entry, ProjectSettings changes. Next: code review and close as the
ticket says; decide whether B5 (ticket 17) blocks 09. B1 is still OPEN.

VERDICT: FAIL (B4 closed; B1 open; B5 new, owned by ticket 17)


## Checker B4 (re-check of B1 after bug round 4, 2026-12-05)

State: library main 001848b8 (B1 fix). GmStrangerTest (6.7.0b4, Editor pid 19188) library clone moved 93e78bc3 -> 001848b8;
compile clean, 0 console errors. Lint and tests not rerun (builder B4: Settings 146/146, lint 0).
Real input: one real mouse click through the scratchpad helper that refuses unless the window under the point belongs to
the GmStrangerTest Unity process. Nothing else on screen touched.

| Row | Result | Evidence |
|---|---|---|
| 1. Card 5 field shows the Game Copy menu | PASS | Project Settings > Abstract Pixel > Settings, card 5: field = `Assets/CheckerB2/Settings Menu.prefab` |
| 2. Another menu in the field | PASS (set by script, not a real drag) | Copied the library BaseSettingsMenu to `Assets/CheckerB4/Other Menu.prefab` and set the field to it (same change event a drag sends); field kept it. Still `stills/cb4-b1-01-card5-other-menu.png` |
| 3. Fill Rows on every tab, real click | PASS | Real click on the button: Console "added 32 Row(s) to 'Assets/CheckerB4/Other Menu.prefab'". Prefab now Display 9, Graphics 11, Audio 5, Gameplay 7 (library base: 0 each). Game Copy menu not changed (file time unchanged) |
| 4. Field after the picked menu is deleted | PASS | Deleted `Assets/CheckerB4`; page rebuilt, field back on the Game Copy menu |
| 5. Copy the menu / Copy a Row type | greyed, as planned | Ticket 18 owns them |

Not checked: a real drag from the Project window into the field (set by script instead); Undo after Fill (a prefab save,
builder notes say Ctrl+Z does not take Rows out, same as editing a prefab file).

## Handover
GmStrangerTest Editor open, Play stopped, library clone at 001848b8. `Assets/CheckerB4` removed. Still in place from
checker B2 (restore steps above): `Assets/CheckerB2`, `Builds/CheckerB2`, Ultra level, Preloaded Assets entry,
ProjectSettings changes. B1 CLOSED. B5 is open but belongs to ticket 17 and does not block 09.

VERDICT: PASS (B1 closed; B2, B3, B4 closed; B5 open, owned by ticket 17, does not block)
