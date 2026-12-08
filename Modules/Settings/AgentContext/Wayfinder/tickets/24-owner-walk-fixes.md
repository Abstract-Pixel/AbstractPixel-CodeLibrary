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

## B. Shared setup-window engine (EditorModules/Onboarding; items 11, 12/30, 7/13, 14, 15/29, 16, 17, 23, 28)
Resizable windows; tidy "What this step changes" (folder on one line, files as a list with icons); one styled note box (icon, tint, fade-in) used for must-read notes, at the bottom of the page; "Step N of M" in the main page; "Do not show again" moves to the welcome screen with the tooltip from item 15; tooltips instead of notes, labels that explain themselves; All set page: animated green tick; Save System window text looks like Settings'.
Done means: stills of Settings, Save System and Game Management windows at small and large sizes, every item visibly met.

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
