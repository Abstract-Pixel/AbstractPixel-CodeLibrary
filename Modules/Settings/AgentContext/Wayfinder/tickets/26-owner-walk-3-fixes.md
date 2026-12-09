# 26: owner walk 3 fixes (2026-12-09)

Items 66-72 in `OWNER-WALK-NOTES.md` ("Owner walk 3"). Owner stills: `26-stills/`.
Rules as ticket 25: Unity-only stills, 6.3 and 6.7 compile, zero new warnings, commit by path, no push.
Keep the tab-switch fix: panels are hidden with a CanvasGroup, never SetActive.

## PASS / FAIL table (updated after each item)

| # | Item | Result | Proof |
|---|---|---|---|
| 66 | Settings menu responsive | **PASS** for the menu layout; stray box not reproduced (see log) | `26-stills/66-after-<size>-<tab>.png`: 5 tabs at 1280x800, 1920x1080, 1280x720, 2560x1080, 1587x440 (Game view, Play mode, wipe copy). Before: `66-before-1587x440-graphics.png` |
| 67 | Setup picker table look | **PASS**, rechecked in SettingsStrangerTest (its clone on the new commit): `67-recheck-picker-stranger.png` shows header + table per Category. Earlier: **PASS** (look checked in the Editor; click through events, not a real mouse) | `67-picker-folded.png`, `67-picker-graphics-open.png`, `67-picker-gameplay-open.png` (warning icons + Package column), `67-picker-none-narrow.png` (None pressed: counts 0 of 9 / 0 of 7, Cinemachine box gone, preview updated) |
| 68 | All set page boxes | **PASS** for the Settings page; Game Management's page uses the same numbered block, its look is checked together with item 71 | `68-settings-allset-tall.png` (boxes, path chips + Select, numbered 1 Cinemachine, separator, 2 EventSystem), `68-settings-allset-before-install.png` (narrow) |
| 69 | Missing slash | **NOT REPRODUCED, hardened** (root cause not found) | 313 Settings EditMode tests pass, incl. new `SettingsFolderCheckTests` and `FolderWithTrailingSlash_StillMakesTheFilesInsideIt` |
| 70 | GM undo recheck | **PASS** (driven with a real Undo in the Editor on a test asset; not the whole setup window) | `70-1-added.png` (row says added), `70-2-after-undo.png` (warning and button are back after Ctrl+Z). No automatic test: the row needs a live window and an Editor tick |
| 71 | GM "What this step changes" | **PASS** (look checked in the Editor; pages walked by jumping with a script, not a real mouse) | `71-gm-rail-sheet.png` (Welcome, Folder, Menus, Input, Ready), `71-gm-page4.png` (Set up each menu), `71-gm-page7.png` (All set, also shows the shared numbered boxes from item 68). 604 of 606 Game Management tests pass, the other 2 are explained in the log |
| 72 | Setup footer keeps full height | **PASS** (measured on every step, 3 setup windows, 2 sizes) | `72-settings-picker-open-small-before.png` (Back/Next 4 px high) and `-after.png` (19 px); `72-settings-picker-open-large-after.png`, `72-save-page3-small.png`, `72-gm-page4-small.png`, `72-gm-page6-small.png` |

## Log

### 66 Settings menu responsive
- Cause: header, scroll list, description and Back were placed with percent anchors of the screen height. The header (title 50 + tab row 82 = 133 canvas units) got 15% of the height, so in a short window the tab row grew down over the list (the "Quality" overlap) and the list ended right on Back.
- Fix in `BaseSettingsMenu.prefab` (YAML edited by `AgentScripts/E26/yaml_rect.py`, so no 6.7 re-serialisation churn): the header hangs from the top (40 units margin, fixed 133 high); Back sits on the bottom edge (40 units margin, 250x70); the scroll list and the description panel stretch between them (16 units gap each side). Left and right stay at 4% / 46% / 52% / 96% of the width. Canvas Scaler stays 1920x1080 match 0.5. `Back Button` is still a direct child of `Content` (`SettingsMenuOpener` needs that).
- New copies made by the setup get the fix. Copies made earlier (for example `SettingsStrangerTest/Assets/ProjectServicesSettings/Settings Menu.prefab`) keep the old anchors: delete the copy and run the setup again.
- Stray box: the owner's still comes from `Settings Lab.unity`, which has gray 3D props (Chest, Lamp, EmptyPrefab from the Save System lab) around the camera. The box sits on the ground, not in the menu, and nothing in the menu prefab draws a 35 px box. Not reproduced in the wipe copy (no props there). NOT proven in the Lab scene itself (the Lab Editor is off limits for this ticket).
- Not proven: the Lab's own `Settings Lab.unity` instance (it has 141 property overrides on rows).

### 67 Setup picker table
- New `Picker/SettingsPickerSection.cs`: one Category = header bar (arrow, name, "N of M picked", All, None) + table (#, Setting, Package, Picked) with zebra rows. Click the arrow, name or count to fold. Starts folded, so 80+ Settings stay short. A Setting that needs a missing package shows the package name, a yellow warning icon and a tooltip with what still works.
- `SettingsPickerPage` now only places the sections; the old foldout code (BulkButton, ChoiceRow) is gone. New USS classes `pick-*` at the end of `SettingsOnboarding.uss`. `SettingsPackages.ShortName` gives the short package name.
- Not a real mouse: folding and All/None were driven through the same click handlers (`AgentScripts/E26/Pick26.cs`).

### 68 All set page
- New shared engine parts in `EditorModules/Onboarding/Window/Parts/`: `OnboardingBox` (card with heading, plus `Separator`), `OnboardingNumberedBlock` (round number, bold title, content column) and `OnboardingPathRow` (label, path chip that wraps at "/", Select button). Styles at the end of `OnboardingShared.uss`.
- `SettingsAllSetPage`: "What was set up" in its own box with two path rows; "These Settings need a package" is a numbered list (1 Cinemachine with warning + Install button inside, separator, 2 EventSystem). With no missing package the box is called "Before you press Play" and holds only the EventSystem block.
- Game Management's "Still yours to do" list now builds its numbered steps with `OnboardingNumberedBlock` (the old `gm-hand-step` styles are removed), so both All set pages share one part.

### 69 Missing slash
- Checked in a wipe copy with the default folder untouched, and with a folder typed by hand (`Assets/ProjectServicesSettings` and `Assets/ProjectServices/Settings/`). In both cases the files were made at the right path. The slash was not lost anywhere I could make it happen. Root cause not found.
- The old plain "Registry:" line (where the owner saw the path) is gone: the page now shows path chips that keep every slash.
- Hardening: `SettingsFolderCheck.Normalize` and `Join` are now the only place that joins a folder and a file name. `GameCopyMaker`, the folder page and the setup chain all use them. The folder page re-reads the text field when you press Next, so a typed path is never half-read. The dead `JoinPath` in `SettingsSetupChain` was removed.
- Tests: `SettingsFolderCheckTests` (Normalize, Join, WhatIsWrong) and `GameCopyMakerTests.FolderWithTrailingSlash_StillMakesTheFilesInsideIt`. All 313 Settings tests pass in Unity 6.7.

### 70 Game Management: Undo after "added Pause action"
- Cause: `OnboardingPauseButton` wrote "Added a Pause action ... Undo (Ctrl+Z) removes it" once and never looked at the input asset again. Undo did remove the action (and the file), but the row kept saying "added".
- Fix: the row now listens to `Undo.undoRedoPerformed` while it is on screen. After one Editor tick (the asset file is saved and re-imported first by `OnboardingPauseAction`) it reads the real asset again and rebuilds itself: warning and button come back after Undo, and the row is empty after Redo (the action is there again). The listener is removed when the row leaves the window. It is the same row on the Input page and on the last page.
- Checked in the Editor with `AgentScripts/E26/Undo26.cs`: made a test input asset without Pause, put the row in a window, clicked the button (text said added, button hidden), ran a real `Undo.PerformUndo()` (warning and button back), then Redo (row empty). The window in the stills has no Game Management stylesheet, so only the text is the proof, not the look.
- Not proven: Ctrl+Z pressed with a real keyboard in the full setup window.

### 71 Game Management: "What this step changes"
- Cause: none of the 7 Game Management pages overrode `BuildPreview`, so the box in the steps rail was empty.
- Fix: new `OnboardingStepPreview` (one method per page) fills the box from the choices alone: Welcome says nothing changes yet; Settings folder shows the folder and the files it gets; Which menus shows the new states; Set up each menu shows copied, own and Settings-screen lines; Input says what the states do with input; Ready lists everything Set up will make; All set lists what was made (first 6, then "and N more") and how many things are left by hand. `OnboardingPlan.ReadyLines` was split into `SettingsLine`, `StatesLine` and `MenuLines` (plus `InputLine`) so the pages and the Ready page say the same words; 4 new tests.
- The Menus and Set up each menu pages never told the window that a choice changed, so their box would not refresh on a tick or a radio click. They now call `context.Changed`.
- Also fixed in passing: `OnboardingWindow.CreateWindowAccent` had no `///` summary, which failed `GameManagementApiCoverageTests.EveryPublicMemberHasAComment`.
- Tests in the test copy (Unity 6.7): 604 of 606 Game Management tests pass. The 2 not counted: the comment test (fixed after that run, passes now) and `OnboardingInputDefaultsTests.TheSetupPagesSayWhichAssetEveryStateUses`, which reads the library through the path `LocalPackages/AbstractPixelLibrary/`. That path does not exist in the test copy (the library is a `file:` package there), so it fails there for that reason and not because of this change. Not run in the Lab itself.
- The All set still was taken before the small final tweak that shows only file names (not full paths) in the box, so that last look is not seen.

### 67 recheck and 72 (builder 2, 2026-12-09)
- The owner saw the old plain picker because `SettingsStrangerTest/LocalPackages/AbstractPixelLibrary` (its own git clone) was on an old commit. It is now on `ce404f8c`.
- 72 cause: the footer (Back, step text, Next) had the default `flex-shrink: 1`. The long picker table made the scroll area huge, so the layout shrank the footer too and the buttons became thin bars. Fix: footer and its buttons `flex-shrink: 0`; the scroll area `flex-shrink: 1; min-height: 0`. Same rule in `SettingsOnboarding.uss`, `SaveOnboarding.uss` and Game Management's `Onboarding.uss`.
- Proof for 72: probe `AgentScripts/E26/Foot26.cs` puts a window on each page at 460x360 (smallest) and 1100x1000 and prints the real height of the Back and Next buttons. Before the fix, Settings page 3 with all four Categories open: 4 px. After: 19 px (Settings and Save System), 26 px (Game Management, its own height), on every page of all three windows at both sizes (Settings 9 pages, Save System 5, Game Management 7).
- The Editor only sees an edited USS after a refresh when it is not in front; the probe has `Refresh` for that (a first "before" still looked fine because of a stale style sheet).
- Not fixed here (seen in `72-gm-page4-small.png`): at the smallest width with the steps list, the Game Management page title is cut at the left ("How to set up each menu").
