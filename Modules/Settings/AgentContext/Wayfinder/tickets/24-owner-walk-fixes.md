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
