# 24: owner walk fixes (2026-12-08)

Source: `OWNER-WALK-NOTES.md` (items by number). Owner approved the plan. Run in this order; one batch = one builder pass, then a checker.
Builder: Sonnet low (batch C: Sonnet medium). Checker: Sonnet high, fixes what fails, pushes library main when the batch passes.
Rules for every batch: readable code, zero new warnings, library CLAUDE.md (one type per file, 6.3 and 6.7 compile, Undo for asset edits). Check like a player: real keyboard, controller and mouse input in Play mode, Unity-only stills. Test project: `../SettingsStrangerTest` (Unity 6.7 b11, its library at `LocalPackages/AbstractPixelLibrary`, move it to library main first). Commit by path, never `git add -A`. Stay inside Abstract_Pixel_Lab and SettingsStrangerTest.

## A. Blockers (items 38, 39/47, 43, 44, 48, 46, 35)
- 38: a project with no Game Management settings of its own does not run Game Management (no package-sample fallback outside the sample's own scenes). The cursor is never locked in such a project.
- 39/47: Settings scene setup turns on Post Processing for the cameras Settings affect; a camera without it counts as a missing part (toolbar shows not set up).
- 43/44: one small component on the menu ("Settings Menu Opener" or similar): fields for an open button and the Back button; menu Content starts off; open shows it and selects the first row; Back, Escape, gamepad B/Circle and the Start/Menu button close it and give focus back to the open button. Setup-free: works when added to the menu prefab.
- 48: Back is reachable by keyboard and controller navigation and works with Submit.
- 46: no flicker or jump when switching tabs with the keyboard.
- 35: after Save System setup, Play does not ask to press Update on the config.
Done means: fresh scene + Settings menu + opener, no Game Management setup: mouse, keyboard and controller each open the menu, move through it, reach Back, and close it with Back / Escape / B. Brightness changes the picture. Tab switching by keyboard is smooth. Save System setup then Play: no Update prompt. Tests for 38 and the opener's rules.

## Batch A checker (2026-12-08, Opus, SettingsStrangerTest Unity 6.7 b11, throwaway scene `Assets/_A24Test`, removed)

Commits: builder `0269b331`, checker fixes `ac6d9eae` (lint) and the commit that holds this section. The owner's `SampleScene` was not changed.
Input: real Input System events from fresh virtual keyboard, gamepad and mouse devices, plus real OS clicks to focus the Game view.
How to repeat it: devices made in an earlier Play are ignored, so remove and add them again in every Play. A virtual keyboard or mouse works only while the Game view has focus.

| Item | Result | Evidence |
|---|---|---|
| 38 | FAIL, fixed | Play with no Game Management settings: `Find()` was null and no Game Management object existed, but the cursor was Locked and hidden, and stayed so (the mouse could not click). Cause: `GameCursorController` hides the cursor for a controller even when no state asked for a cursor, and only a state can unlock it. Fix: it does that only when a cursor was requested (`ShouldHideForController`, test `CursorWithoutMachineTests`, 4 cases). After the fix: cursor None/visible at start, mouse click opens the menu. |
| 43/44 | PASS | Mouse click, Enter and pad South each open it and select the first Row. Back, Escape, pad B and pad Start close it and focus returns to the open button. Escape also closes it while a dropdown list is open (not wrong, but the list closes with the menu). |
| 48 | PASS | Keyboard Down: Back on press 12, Enter closes. Pad D-pad Down: Back on press 12, South closes. Press 13 wraps to the tab bar. |
| 39/47 | PASS (code, tests) | `SceneSetupPostProcessingTests` pass. I did not compare a Brightness before/after picture. |
| 35 | PASS | Deleted the Save System config and `GameSaveFiles.cs`, ran `Tools > External Project Tools > Save System > Create Config`. `GameSaveFiles.cs` was written at once, the compile was clean, and Play showed no "Update save file classes" line. The owner's files were put back afterwards (same GUIDs). |
| 46 | FAIL, fixed | Slow Left/Right: the cross-fade is smooth. Quick presses (4 per 70 ms): the layout of a freshly shown tab makes one frame last 100 ms or more, and the fade counted all of it, so the new tab popped in at about 0.8 alpha. Fix: one frame moves the fade by at most 1/30 s (`TabPanel.MAX_FADE_STEP_SECONDS`). After the fix quick presses start every new tab at 0.2 to 0.4 and rise without a jump. Not fixed: the tab button's tint lags the selection by about 2 frames (white for 2 frames, then the selected tint). |
| Readability of `0269b331` | PASS | Names say what they do, one idea per method, no `var`, no one-line `if`. |
| Lint (`--since ace4032e --module Settings`) | FAIL, fixed | 14 errors in the builder's commit: test names over the limit, test classes not internal, `Debug.LogError` in Runtime (now a thrown `InvalidOperationException`), URP reference not on the allowlist (added: Settings.Runtime already uses URP). Now 0 errors. |
| Tests | PASS | Settings EditMode 262 pass; opener PlayMode 5 pass; Game Management 600, 5 fail. |
| The 5 failing Game Management tests | NOT from item 38 | I put the two item-38 files back to their old version and ran the Onboarding tests: the same 4 fail (`CopiedMenus_KeepTheLibraryNamesAndPointAtTheirState`, 2 `UseMyOwn_*`, `SettingsMenu_BackLeavesSettings`). They read the Settings Menu copy this project already has. The 5th (`EveryPublicMemberHasAComment`) names `OnboardingWindow.CreateWindowAccent` from batch B. Left for the batch B checker. |

Found while testing, not fixed (not in this batch): a connected DualSense counts as "last used device" at the start, so with Game Management set up the cursor starts hidden until the mouse moves.

## B. Shared setup-window engine (EditorModules/Onboarding; items 11, 12/30, 7/13, 14, 15/29, 16, 17, 23, 28)
Resizable windows; tidy "What this step changes" (folder on one line, files as a list with icons); one styled note box (icon, tint, fade-in) used for must-read notes, at the bottom of the page; "Step N of M" in the main page; "Do not show again" moves to the welcome screen with the tooltip from item 15; tooltips instead of notes, labels that explain themselves; All set page: animated green tick; Save System window text looks like Settings'.
Done means: stills of Settings, Save System and Game Management windows at small and large sizes, every item visibly met.

## Batch B checker (2026-12-08, Opus, SettingsStrangerTest and GmStrangerTest, Unity 6.7 b11)

Commits: builder `e3c84606`, checker fixes `99ad78f5`. Stills: `24-stills/bc-*.png` (Settings, Save System and Game Management windows at 560x560 and 1100x800; welcome, first and All set pages) and `bc-after-*` (after my refactor).

| Item | Result | Evidence |
|---|---|---|
| 6.7 compile | PASS | Both 6.7 projects compile with no error. The only warnings are old Save System test ones (UAL0010/UAL0013), not from this batch. |
| 11 resizable | PASS | All three windows draw cleanly at 560 and 1100 wide. |
| 12/30 "What this step changes" | PASS | Settings step 1: folder on one line, files as a list with icons (builder still `b-settings-first-large.png`). On later steps the paths wrap inside the narrow steps list: readable. |
| 7/13 note box | PASS (look); fade-in not seen | Info box with icon and tint at the bottom of the Settings and Save pages. The fade is a CSS class added after 30 ms, so a still cannot show it. |
| 14 step number | PASS | "Step N of M" above the title on Settings, Save and Game Management All set pages. Small oddity: the Game Management welcome footer says "Step 1 of 7" while its All set page says "Step 4 of 4". |
| 15/29 Do not show again | PASS | On the Settings and Save welcome screens (also after my refactor, `bc-after-SettingsOnboardingWindow-welcome.png`). Game Management keeps its own. |
| 23 green tick | PASS | Settings, Save and Game Management All set pages all show the tick (`bc-*-last.png`). The builder could not show Settings and Game Management; I could, in projects that already have the setup (Game Management needed a result object set by my probe, because its probe skips the Create step). |
| 28 Save text like Settings | PASS | `bc-SaveOnboardingWindow-large-first.png`. |
| Readability | PASS after fixes | Welcome screen `Build` had 6 parameters and 47 lines: the caller now makes the pill and adds the tick, and the logo has its own method. `ShowPage` was 41 lines: the steps list setup is its own method. Public API of the shared engine is unchanged (`Build` is internal). |
| Lint, shared engine (`EditorModules/Onboarding`) | FAIL, fixed | Folder had 13 scripts: 5 moved to `Window/Parts/` (GUIDs kept). Two asmdefs were missing from the allowlist: added. Now 0 errors. |
| Lint, batch A leftovers I missed in the batch A check (Game Management is the default lint module) | FAIL, fixed | `PackageFallbackTests` names, class and folder: renamed and moved to `Tests/Statics`. Still reported: `GameManagementSettingsSource.cs:31` bans `FindObjectsOfType`; it matches `Resources.FindObjectsOfTypeAll`, a line that was there before batch A and finds assets, not scene objects. Left. |
| Onboarding tests | same as before | 100 run, the same 4 Game Management Onboarding tests fail (they read the project's own Settings copy; not from this batch). |

Not done: Save System lint has many "asmdef not in allowlist" and two const-name errors (`SaveOnboardingWindow` `MenuPath`, `TemplateFolder`, older than this batch).

## C. Settings setup flow (Sonnet medium; items 19, 37, 20, 18, 21, 22, 24, 25, 26, 34)
Picker step "Which Settings do you want?" (by Category, numbered, counts, package warnings with hover text); Next fills the Registry and builds Rows for the chosen Settings (Fill Rows step removed; Ultra step only with Graphics Preset); step 2 with subheadings; "Where the menu goes" as a numbered checklist plus a Game Management yes/no (warning when not set up); last page warns about the EventSystem; input choice (keyboard/controller/mouse); scene setup step (now + future rule); Save System must be set up before All set.
Done means: from a wiped project (also reset Quality levels and Preloaded Assets), the whole setup runs start to end with a subset of Settings, and Play shows exactly those Settings working with all three inputs.

## D. Menu polish (items 40, 41, 42/45, 32, 33)
Reset-tab hover/press feedback and description; optional subheadings in tabs; hold-to-repeat with speed-up and wrap for D-pad and keyboard, with a project setting; Edit mode shows real Setting names and Play-like backgrounds.

## E. Toolbar and Project Settings polish (items 1-6, 31)

## F. Docs (items 8, 9, 36, opener and EventSystem in Quick start)

## Owner walk 2
Fresh wiped SettingsStrangerTest (Quality levels, Preloaded Assets, saves, scenes all reset). Item 27 and the Ultra mistake must not happen again.

## Batch A builder (2026-12-08)
Tested in SettingsStrangerTest (Unity 6.7 b11), in a throwaway scene (`Assets/_A24Test`, removed afterwards), with a menu made from the library prefab and its 32 Rows. The owner's `SampleScene` and Settings files were not changed (the Editor asked to save `SampleScene`; I kept a copy of the file first, then pressed Save).
Test setup note: Unity only passes keyboard and UI input while the Editor is focused, so the probe forced focus on the EventSystem and set Input System background behaviour to "ignore focus" for the run. Input was real Input System events from a virtual keyboard, a virtual gamepad and a virtual mouse.

| Item | Result | How it was checked |
|---|---|---|
| 38 | PASS | `GameManagementSettingsAssets.Find` and `GameManagementSettingsSource.Find` no longer fall back to a package sample's settings unless a package scene is open. Tests: `PackageFallbackTests` (5, pass). Play: the project with no Game Management settings keeps `Find()` null. The cursor is only hidden while a controller is the last used device (that is the controller-cursor feature, not Game Management). |
| 43/44 | PASS | New `SettingsMenuOpener` (Settings/Runtime/UI/Menu), already on the library prefab `BaseSettingsMenu` (Content and Back found on add). Tests: `SettingsMenuOpenerTests` (5, pass). Play: starts closed, open button is selected at start; mouse click, Enter and pad South each open it and select the first row; Back, Escape, pad B and pad Start close it and focus returns to the open button. |
| 48 | PASS | Keyboard Down reached Back in 12 presses (Reset to Defaults then Back); pad D-pad reached Back; Enter and South on Back close the menu. Back was already in the navigation in this prefab; nothing had to change. |
| 39/47 | PASS (code and tests), picture not compared | Scene setup now counts "Post Processing on Main Camera" as a missing part when Brightness or Motion Blur is on, and turns it on with Undo (`MissingPart.Apply`). Tests: `SceneSetupPostProcessingTests` (4, pass). I did not compare a Brightness before/after picture. |
| 35 | FIXED in code, NOT run from a clean project | `SaveSystemConfigCreator.CreateOrFind` now writes `GameSaveFiles.cs` when it makes a config, so the first Play is not told to press Update. The owner's project already had the file updated, so the clean-project run (Settings setup, Save System setup, Play) still needs doing in Owner walk 2. |
| 46 | NOT REPRODUCED | Keyboard Left/Right on the tab bar: selection stays on the tab button and the two panels cross-fade 0.4 to 1.0 in about 6 frames, with no jump. Tried a short tap and a 900 ms hold. Needs the owner's exact steps. |

Tests run in SettingsStrangerTest: Settings edit-mode all pass; Game Management 591 pass, 5 fail. The 5 are not from this batch: `EveryPublicMemberHasAComment` names `OnboardingWindow.CreateWindowAccent` (the shared-window batch), and 4 onboarding tests read the owner's existing Settings copy in that project (same kind as the two the final audit logged in the Lab).
Not committed (not mine): `Minimal Game.unity`, `BaseUiDropDownSetting.prefab`, `BaseUiSliderSetting.prefab` and notes edits already in the working tree.

## Batch B builder

Lab Editor (Unity 7) compiles with no errors and no new warnings. Stills are in `tickets/24-stills/` (`b-*.png`).

| Item | Result | Evidence |
|---|---|---|
| 11 resizable | PASS | Settings first page at 560x560 and 1100x800; Save and GM at 560 |
| 12/30 "What this step changes" | PASS | Folder on one wrapping line, files as a list with icons (Settings first page) |
| 7/13 note box | PASS | Icon, tint, fade-in box, under the page body (Settings, Save) |
| 14 step number in main page | PASS Settings, Save. GM: its first page is Welcome, so no step line there; not checked on a later GM page | stills |
| 15/29 Do not show again | PASS Settings, Save (welcome screen, tooltip). GM keeps its own "Don't show again" | b-*-welcome-small.png |
| 16 tooltips instead of notes | PASS (autosave minutes, folder fields) | code, Save/Settings pages |
| 17 self-explaining labels | PASS ("Folder for your Settings files", "Folder for your save config") | stills |
| 23 green tick | PASS Save All set (still). Settings All set: NOT SHOWN, my probe jumps past the Create step so the page throws; it uses the same tick code. GM All set: same, not shown | b-save-allset-large.png |
| 28 Save text like Settings | PASS after removing Save's extra "Set up Save System" banner; empty "Classes in GameSaveFiles:" heading now hidden | b-save-first-small.png |
| 6.7 Editor compile | NOT RUN: the 6.7 Editor was in Play mode for the batch A checker | needs a check later |

## Batch C builder (2026-12-08, Sonnet)

Built on the engine as batch B left it (`EditorModules/Onboarding`, public API only; no engine file changed).
Test project: a full copy of `SettingsStrangerTest` (`SettingsStrangerTest-C24-run`, Unity 6.7 b11, library at the batch B checker's commit), so the checker's Editor and the owner's setup were not touched. Wiped first: Settings and Save System files, `PC_RPAsset Ultra`, the Ultra quality level (levels were Mobile, PC), Preloaded Assets (0), the scene-setup switch file.
Run: Settings setup from the first page to All set, with a subset of 9 Settings, the Save System setup window in the middle, then a new scene with the menu prefab, an own Settings button and an EventSystem, then Play with real Input System events from a virtual keyboard, gamepad and mouse. Probes: `AgentScripts/C24/`. Still: `24-stills/c-display-tab.png`.

New steps (9 instead of 6): Pick the folder, Your copies, Which Settings do you want?, Ultra quality level, Where the menu goes, How players move in the menu, Set up your scene, Save your Settings, All set. "The menu and Fill Rows" is gone.

| Item | Result | Evidence |
|---|---|---|
| 19 picker | PASS | Settings grouped by Category, numbered 1 to 32, "(4 of 9)" counts per Category, live. A controller and a mouse Setting with the same name now say "(Mouse)" or "(Gamepad)". Rules in `SettingsPicker`, tests `SettingsPickerTests` (11) |
| 37 package warnings | PASS | Camera Shake ticked: Cinemachine warning box at the top and a warning icon on the line (hover text names the package); unticked: the box goes at once. BroAudio missing would say volume Settings use only Unity's Audio Mixer. All set lists the same warnings under "These Settings need a package", with an Install button for Cinemachine. BroAudio was installed in the test project, so its message was tested by the unit test only |
| 20 no Fill Rows step | PASS | Next on the picker enables the ticked Settings, switches the others off (they stay in the Registry, so the Settings Page can bring one back) and builds the Rows. Play: the menu has exactly the 8 Rows picked (Display 4, Graphics 2, Audio 2), no other Row |
| 18 step 2 subheadings | PASS | "Your copies" with a one-line purpose, then "Registry" and "Settings Menu", each with its path and Select button |
| 21 menu checklist | PASS | Numbered 1 Find, 2 Drag, 3 Open from your own button |
| 22 game management choice | PASS | Yes / No under a separator; with Game Management not set up a warning and an "Open the Game Management setup" button. Yes turns the menu's opener off (game management opens and closes the menu). Only the "not set up" path was walked, not the Yes path with Game Management set up |
| 24 EventSystem warning | PASS | Warning on the All set page and a note on the inputs page |
| 25 input choice | PASS (code, unit test) | Keyboard, controller, mouse, all on by default, at least one must stay on. Written into the menu's Settings Menu Opener (`cancelWithKeyboard`, `cancelWithGamepad`, `mouseWorks`). Play was tested with all three on only; the "mouse off" and "keyboard off" results are tested in `SettingsMenuChoicesTests`, not in Play |
| 26 scene setup | PASS | Page explains what scene setup is, where the toolbar button is, has "Set up the open scene now" and the on-save rule (writes `ProjectSettings/AbstractPixelSettingsSceneSetup.json`, tested: `setUpOnSave: true`). The scene setup itself (`SceneSetupRunner`) ran on the test scene and saved with no error |
| 34 Save System | PASS | The page shows a warning and a "Set up the Save System" button, and Next stays off until the Save System config exists (checked every half second). The Save System window ran to its end; `GameSaveFiles.cs` and `SaveSystemConfig.asset` were made; Unity compiled the new file and the Settings window restarted on its welcome page (a run again: the picker kept the 8 ticked Settings), Next was on, All set reached |
| Ultra only with Graphics Preset | PARTLY | Picked: Ultra added (quality levels Mobile, PC, Ultra). Not picked: the step stays in the list and says "Not needed" (the shared window cannot hide a step by choice; hiding it needs a new engine member, so I did not add one) |
| Play, keyboard | PASS | Enter on the Settings button opens (first stop: the tab buttons), Down walks Resolution, Screen Mode, VSync, Brightness, Reset, Back (4 Display Rows). Right on Brightness: 0 to 1.2. Right on a tab button switches tabs (Audio: Master, Music, Reset, Back). Escape closes and gives focus back to the open button |
| Play, controller | PASS | South opens, D-pad Down walks the same Rows and reaches Back, D-pad Left on Brightness 1.2 to 0.4, East (B) closes. One odd thing: on the Display tab the pad stayed on the Brightness slider for two Down presses (the keyboard did not); not investigated |
| Play, mouse | PASS | Click on the Settings button opens, click on Back closes, click on the Audio tab button works. The mouse cursor was free (None/visible) |
| Console | PASS | Unity 6.7 b11 and the Lab (Unity 7 a16): 0 errors, no new warning. A warning in the test project's Play showed Camera Shake (switched off) asking for Cinemachine: fixed, see below |
| Tests | PASS | Settings EditMode 273 pass (new: `SettingsPickerTests` 11, `SettingsMenuChoicesTests` 4, `LeftOutSettingQuietTests` 1; the 5 `CreateSettingsSummaryTests` went with the removed summary text) |

Fixed on the way (not in the ticket): a Setting switched off in the Registry still warned about its missing package in Play (`CameraShakeSetting.OnInitialize` ignored `IsEnabled`), which broke "only the picked Settings do anything".
Not done / for the checker: Brightness before/after picture; the Yes path of the game management choice with Game Management set up; the docs still describe the old "Fill Rows" step and have no EventSystem note (batch F); Rally (Unity 6.3) compile not rerun, but no 6.7-only API was added.
Batch C builder: PASS.

## Batch D builder

Checked in the Lab Editor (Unity 7) in Play mode and Edit mode, and in the 6.7 Editor (SettingsStrangerTest, files copied into its library clone, compiles with no new warning). Input was typed through virtual keyboard and pad devices, not real hands. All 289 Settings EditMode tests pass in the Lab. Stills: `tickets/24-stills/d-edit-graphics.png`, `d-edit-audio.png`.

| Item | Result | Evidence |
|---|---|---|
| 40 Reset this tab feedback | PASS | The button's hover and press colours were nearly the same as normal (0.96 vs 1). `ResetCategoryButton` now gives clear colours when they are that close, and a developer's own clear colours are kept. Selecting it shows "Resets every Setting on this tab to its default." in the description panel (checked in Play). Hover colour itself seen only as values, not as a still. |
| 41 Subheadings | PASS | `[SettingSubheading("...")]` on a Setting class. Graphics now shows Quality, Upscaling, Anti-aliasing, Effects (still d-edit-graphics.png). Fill Rows adds them, groups Settings that share one, and adds them to a menu built earlier when it runs again. Show Subheadings on the Settings Registry hides all four (checked in Play). |
| 42 D-pad hold to repeat | PASS | Holding the D-pad moves row to row at 0.4 s, then faster down to 0.05 s, and wraps from the last row to the first (and up from the first to the last). Checked in Lab and 6.7. |
| 45 Keyboard hold to repeat + project setting | PASS | Same for arrows and WASD. Hold To Repeat and Wrap Rows are on the Settings Registry; off means one press, one row (checked). |
| 32 Real names in Edit mode | PASS | Rows show their Setting's name and a sample value (still). Fill Rows writes them. |
| 33 Row background like Play | PASS | Backgrounds are translucent in Edit mode (still). |

Root cause for 42/45: Unity's UI "Navigate" action reports the last control that changed. A resting stick on a connected controller (this PC's DualSense) hides a held key, so Unity's own repeat never ran. `SettingsRowRepeater` reads the devices directly and, while the menu has the selection, turns Unity's repeat off and repeats itself (rows, and Left/Right for sliders and tabs at the old pace).

Notes for the controller:
- `RowFiller.cs` also has batch C changes that are not committed (the `_startFromEmptyTabs` argument, `OwnLookCard.cs`, `SettingsPickerPage.cs`). I committed only my lines of `RowFiller.cs`; the batch C hunks are still in the working copy. My tab-clearing check in `ClearEveryTab` should keep working because it also removes `SettingsSubheading` objects.
- Rows of menus made before this change get names and subheadings by running Fill Rows again. The prefab copy used by the setup wizard rebuilds from empty, so it needs nothing.
- No docs page was written for the new Registry options or the opener. A docs batch should add them.
- I did not touch `BaseUiDropDownSetting.prefab` or `BaseUiSliderSetting.prefab` (not mine).

## Batch E builder

Lab Editor (Unity 7) and 6.7 Editor (SettingsStrangerTest, files copied into its library clone): both compile with no new warning. Settings tests 289/289 and Save System tests 503/503 pass in the Lab. Stills in `tickets/24-stills/`: `e-page-registry-true.png`, `e-page-registry-false.png`, `e-67-page-registry.png`, `e-67-page-noregistry.png`, `e-save-files.png`. The toolbar button itself is not in a still (Unity's main toolbar is not an Editor window I can capture); its tooltip and icon choice were checked by calling its code.

| Item | Result | Evidence |
|---|---|---|
| 1 Cannot-do state | PASS | Toolbar: with no Registry the icon is the warning icon and the menu item reads "Set up this scene now (run Set Up Settings first)", greyed. Page: the "Set up this scene now" button is greyed (still e-67-page-noregistry.png). The toolbar dropdown itself stays open-able, because it also holds "Open the Settings Page", so only the item is greyed. |
| 2 Cog icon | PASS | Toolbar icon is Unity's Settings cog (warning icon when there is no Registry). Not seen in a still. |
| 3 Tooltips per state | PASS | No Registry: "...Run Set Up Settings first..."; parts missing: "Set up Settings in this scene: N part(s) missing..."; done: "Settings is set up in this scene." The button refreshes on scene open, hierarchy and project changes. Page button has the same three tooltips. |
| 4 Notes and clearer names | PASS | The tick is now "Set up scenes on save (adds missing parts)". "What is this?" opens the Scenes docs. A Scene view note shows after turning the tick on or off and after "Set up this scene now" (note text checked, switch ON shows it). |
| 5 Switch the notes off | PASS | One switch per note in card 4 of the Settings Page, kept per user in EditorPrefs. Checked in both Editors: with the switch off, the Scene view shows no note; with it on, it does. |
| 6 Hide empty Registry field | PASS | No Registry: only the status line and "Open Settings setup" (still e-67-page-noregistry.png). The grey hint was removed. The field comes back once a Registry exists. |
| 24 EventSystem | PASS | The setup's last page already shows the warning (batch B/C); the Quick start now says the scene needs an EventSystem and that Settings does not add one. Not added automatically, per the decision. |
| 31 Save files list | PASS | Numbered rows, thin separators, rounded tags Global / Built in / Custom (still e-save-files.png). |

Not done: the owner's "lock per action" idea became one switch per note. The "Set up scenes on save" tick on the page also shows the note, because both use the same switch code.

## Batch C checker (2026-12-08, Opus, wiped copy of SettingsStrangerTest, Unity 6.7 b11)

Setup run on a wiped copy (no Settings folder, Quality levels Mobile and PC, nothing in Preloaded Assets, saves reset), with a subset of 13 Settings. Play with keyboard, controller and mouse. Stills in `24-stills/` (`c-*.png`).

| Item | Result | Notes |
|---|---|---|
| Steps 1 to 9 on a wiped project | PASS | Welcome, folder, copies, picker, Ultra, menu, inputs, scene, Save System, all set all ran. Console 0 errors. |
| Picker subset | PASS, one bug fixed | 13 ticked: registry has 13 on. BUG (fixed): Back, pick fewer, Next left the old Rows in the menu (32 Rows for 13 Settings) because Fill only adds. Fix: `RowFiller.FillEveryTabOfPrefab(..., _startFromEmptyTabs)`: the wizard clears Rows, device headers and subheadings first (Settings Page "Fill Rows" still only adds). Checked after: menu has exactly the 13 Rows. |
| Ultra step | PASS | Shown with Graphics Preset only; not ticked says "Not needed". |
| Save System step | PASS | Next stays off until the config exists. |
| Scene setup step | PASS | "Set up the open scene now" adds Post Processing; running it again says nothing missing. |
| Game Management Yes path | PASS | Game Management set up with `OnboardingBuilder` (Pause, Settings, Main Menu, Game Over), then Yes: no warning on the page, preview says "Opened by game management", the menu's opener is switched off. Play: Play, Pause, Settings opens the menu through Game Management, keyboard walks the Rows, the Back button closes it (back to Pause). Note: with no Game Management input source set, Escape and the pad's B do not close it (Game Management has no Back key yet; README says it is the game's to add). The Yes text does not say so. |
| Brightness before and after | PASS | `c-brightness-before.png` (0%) and `c-brightness-after.png` (100%): sky and ground clearly brighter. |
| Play keyboard, pad, mouse | PASS | Walks Resolution, VSync, Brightness, Reset, Back; Right and Left change the slider; mouse click opens, Back closes. |
| Pad slider oddity from the builder | NOT REPRODUCED | Pad and keyboard walk the same Rows. |
| Mouse off / keyboard off in Play | NOT PLAYED | Covered by `SettingsMenuChoicesTests`. |
| Tests | PASS | Settings EditMode 273 pass, 0 fail (copy, 6.7 b11). |
| Lint | PASS | Batch C files 0 errors. |
| Readability | PASS | Picker, pages and choices are small files, no `var`, plain names. |

Found, not fixed (small, for the owner): a tab with no ticked Settings (Graphics in this run) still shows as an empty tab with only "Reset this tab". On that tab Up then Left lost the selection until another arrow key. Hiding empty tabs needs tab button wiring: not done here.
Also: menus copied before batch D do not have `SettingsRowRepeater`, so an old copy has no hold-to-repeat until the component is added.

Batch C checker: PASS (1 fixed).

## Batch D checker (2026-12-08, Opus, same copy, held keys and held D-pad)

| Item | Result | Notes |
|---|---|---|
| Hold Down on keyboard (3 s) | PASS | First move at once, repeat starts at 0.4 s, gets faster (0.2 s down to 0.06 s gaps), wraps from Reset to the first Row. |
| Hold D-pad Up (1.6 s) | PASS | Same behaviour, wraps upwards. |
| Hold Left on the Brightness slider | PASS | Value 2 to -1.2 (its minimum). |
| Reset this tab | PASS | Brightness -1.2 back to 0; description "Resets every Setting on this tab to its default" (`d-reset-tab.png`). |
| Probe note | | Held keys were sent as Input System events on a virtual keyboard and pad and held across frames (about 400 frames a second of play). Real OS keys were not used. |

Batch D checker: PASS.

## Steps list paths (item 12, owner commit 634976eb)

634976eb (step circle, resizable list) looks right in the still. Item 12 FAIL before this fix: folder paths in "What this step changes" wrapped onto several lines. Fixed in `OnboardingShared.uss` and `OnboardingPreview.cs`: one line, cut at the start with "..." (the last folders and the file name stay visible), full path in the tooltip; file names also one line with a tooltip. Still `c-steps-rail-one-line-paths.png`.

## Batch E checker (2026-12-08, Opus, wiped copy of SettingsStrangerTest, Unity 6.7 b11)

Unity's main toolbar cannot be captured or read (the Editor does not expose it), so the toolbar was checked through its own code and the Settings Page, not by hovering. What I could see is stated per row.

| Item | Result | Notes |
|---|---|---|
| 1, 3 Toolbar states and tooltips | PASS (code) | Called the toolbar's tooltip code for the three states: no Registry "Settings: this project has no Settings Registry yet. Run Set Up Settings first...", parts missing "Set up Settings in this scene: N part(s) missing...", done "Settings is set up in this scene.". On a new scene the count was 1 and the tooltip said so; after Set up this scene now it was 0 and said "set up". Menu item greyed text for no Registry is in the code. Not seen on screen. |
| 2 Cog icon | PASS (code) | `d_Settings` icon, warning icon for no Registry. Not seen on screen. |
| 4 Notes | PASS | With the switch on the Scene view holds the note (checked the window's notification field: "Settings added: Post Processing on Main Camera"). Notification could not be seen in a capture (the captured pixels do not include it). |
| 5 Off switches | PASS | Page card 4 has two switches ("Note when I switch Set up scenes on save", "Note after Set up this scene now"). Off: the notification field stays empty. On: it is set. |
| 6 Registry field | PASS | With a Registry the Setup card shows the field (`e-check-page-registry.png`). Without one: builder still shows only the status line and Open Settings setup. I could not remove the Registry in the copy (it is in Preloaded Assets), so not re-made. |
| 24 EventSystem in Quick start | PASS | Text is in `start-here.md` (read, not rendered). |
| 31 Save files list | PASS | Builder still (`e-save-files.png`) looks right: numbered rows, thin separators, rounded tags. |
| Tests | PASS | Settings EditMode 289 pass, 0 fail (copy, 6.7 b11). |
| Lint | PASS, one fixed | `Editor/SceneSetup` had 11 scripts (limit 8): moved the toolbar scripts to `SceneSetup/Toolbar/` and the note scripts to `SceneSetup/Notes/` (git mv, GUIDs kept). SaveSystem asmdefs missing from the allowlist were reported when linting that folder: not part of batch E, not changed. |

Fixed: the Scenes card said "No Settings Registry yet, so nothing to check in The open scene (not saved yet)." (capital "The" in the middle of a sentence). Now "No Settings Registry yet, so there is nothing to check in this scene." (`SceneSetupCard.cs`).
The builder's no-Registry still (`e-67-page-noregistry.png`) shows a green "Settings start by themselves (the Registry is in Preloaded Assets)" line with no Registry: that came from a test project that still had the Preloaded entry; the code says "No Registry yet..." when there is none.
Not checked: hovering the real toolbar button, the greyed menu item on screen, Unity 7 Editor.

Batch E checker: PASS (1 wording fix).

## Batch F builder (docs)

Items 8, 9, 36 and the Quick start / "Menu without game management" update.

| # | Check | Result |
|---|---|---|
| 8 | New engine directive `<!-- action menu "Tools/…/Set Up X" "Set Up X" -->`: menu path as a breadcrumb on the left, button on the right that runs the menu item (`DocsMenuRow.cs`). Any module can use it. A missing item logs a warning with the fix. Used in Settings Quick start steps 1 and 2, Save System Quick start (Create Config), Game Management Get started (Set Up Game Management). | PASS (still `24-stills/f-quickstart.png`; button click not pressed, so a setup window was not opened from it) |
| 8b | Rows under a numbered step used to vanish (`DocsFlow` ignored directives under a step) and a row between steps restarted the numbering. `DocsFlow` now draws directives inside their step. | PASS (still) |
| 9 | New engine directive `<!-- action play-stop -->`: Press Play and Stop Play on one row, grey line "Plays the open scene: NAME" that follows the open scene (`DocsPlayStopRow.cs`). Now the standard; used in Quick start and "Menu without game management". The old separate `play` / `stop` kinds still work for other pages. | PASS (still) |
| 36 | Troubleshooting: new "Unity messages that are not Settings" section: the 6.7 beta "Mismatched state in DefaultScenario" error is harmless and not Settings. | PASS (text). Whether it repeats on b12+ is NOT checked (cannot be checked here). |
| Q | Quick start step 4 and "Menu without game management" now describe the Settings Menu Opener (drag Settings button, Back button found for you, starts closed, Escape / gamepad B, focus returns). Manual On Click way kept as a short note; the CloseSettingsOnCancel code is marked "only if you do not use the Opener". | PASS (text). The "9-step" count is not written anywhere: I did not change "Five steps" because the setup window's own page count was not confirmed from the docs side. |
| Tests | Documentation EditMode assembly: 116 of 116 pass, including the dead-link check `EveryLinkInEveryModulesDocsOpensAPage`. The scene-word boundary test needed `DocsPlayStopRow.cs` on its allowed list (it names Unity's scene). | PASS |
| Compile | Lab (Unity 7 alpha) no errors. 6.7 clone not compiled for this batch (docs-only engine code, no version-specific API). | NOT RUN on 6.7 |

Not done / follow-up: no still of the Save System and Game Management pages (same directive, same look); the breadcrumb is cut at narrow widths (shows "Set Up Save S…" at 900 px).

## Batch F checker (2026-12-08, Opus, wiped copy of SettingsStrangerTest, Unity 6.7 b11)

Opened the Settings docs window in the 6.7 Editor and expanded the pages (`f-check-quickstart.png`, `f-check-menu-without-gm.png`).

| Item | Result | Notes |
|---|---|---|
| Compile in 6.7 | PASS | 0 errors. The 10 analyzer warnings are old (SaveSystem tests, `DocsEngineBoundaryTests` line 109 from November); none come from batch F. |
| Docs tests and dead links | PASS | Documentation EditMode 148 pass, 0 fail, including `EveryLinkInEveryModulesDocsOpensAPage`. |
| Menu-path rows | PASS | All four menu paths in the docs exist (`ExecuteMenuItem` true): Set Up Save System, Set Up Settings, Set Up Game Management (opened the Game Management setup window), Create Config. Rows draw inside their numbered step and the numbers run 1 to 5. |
| Play/Stop row | PASS | Press Play and Stop Play on one row, grey line "Plays the open scene: E" (the scene open in the copy). |
| Troubleshooting note | PASS (text) | "Unity messages that are not Settings" section is there. Not checked whether the message returns on b12. |
| Quick start matches the 9-step setup | FAIL, fixed | Step 3 still said "Fill the menu. On 'The menu and Fill Rows', press Fill Rows on every tab now": that page was removed in batch C. Now "Choose your Settings. On 'Which Settings do you want?'...". Step 2 says the setup has nine steps and names "Pick the folder". Step 4 said the setup's last steps add the Opener and you drag the Back button in: now says the menu already has the Settings Menu Opener, drag your Settings button into Open Button, Back is found for you, and that "Where the menu goes" asks about game management. |
| "Menu without game management" | FAIL, fixed | Said "The setup window's last steps do this for you". Now says a menu from the setup already has the Opener, which pages set it up, and that move 2 can be skipped. |
| Other stale text | FAIL, fixed | `settings-page.md` still said "later steps walk you through Fill Rows" and "Next on 'The menu and Fill Rows'"; the Settings README said step 1 is "Create Settings". All updated to the 9-step names. |
| Breadcrumb cut at narrow width | FAIL, fixed | The menu-path row cut the end ("...Save System > Set U"). Now cut at the start, so the menu item name stays visible; the tooltip has the full path (`DocsNewLayout.uss`). |

Not done: the Game Management and Save System pages' rows were opened by menu path only, not looked at in the window. `menu-with-game-management.md` still says "six steps" for its own flow (a different flow, left as is).

Batch F checker: PASS (4 fixed).
