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
