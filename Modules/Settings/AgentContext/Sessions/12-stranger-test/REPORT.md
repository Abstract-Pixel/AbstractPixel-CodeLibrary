# Stranger test report: Settings menu (library commit d8acf1da)

## 1. Outcome

The menu is built and partly tested. Rules 4 and 5 are BLOCKED because my two Settings never reached the Registry. Keyboard and gamepad input never reached the menu, so every input-based check is BLOCKED. Clicks were done by invoking each button's click handler, which is what a mouse click does.

- **Rule 1 (open and close from start and pause, Back, focus): FAIL (partly tested).** Start to Settings and Back to start work by click. Back returns the highlight to the Settings button. Escape and gamepad B (and the pause screen) were BLOCKED because no input reached the UI (D09).
- **Rule 2 (brightness, volume, resolution, preset each change something): FAIL.** Brightness: the value is stored at 0.5, but I did not capture a still to confirm a visible change. Master volume: stored at 0.2, but `AudioListener.volume` stayed at 1, so no change is confirmed (D08). Resolution: not tested (BLOCKED). Preset: stored value did not change the quality level (D07).
- **Rule 3 (values kept after leaving and re-entering Play): FAIL (partly).** Brightness 0.5 and master volume 0.2 came back after a Play restart. The preset did not stay at the value I set (read back as 0, D07).
- **Rule 4 (own "Show Timer" Setting, read by game code): BLOCKED.** The Setting is written and the game code tolerates it being missing, but it is not in the Registry (D03, D06).
- **Rule 5 (own FOV Applier from the public Applier base): BLOCKED.** The Applier compiles, but its Setting is not in the Registry, so it was never exercised (D03, D06).
- **Rule 6 (Reset to Defaults): PASS (by the library call).** `SettingsActions.ResetToDefaults()` put brightness back to 0, master volume to 1 and the preset to 4. I did not click the menu's own "Reset To Defaults" button (D09 blocks input; invoking it was not tried).

## 2. Difficulties

**D01 (resolved, slowed). Setup wizard "Start" button.** The first screenshots were stale: the window had not repainted, so they looked unchanged. Checking the window's text showed the wizard had moved on. The button press that worked was a short Editor script that walks the window's visual tree and sends a NavigationSubmitEvent to the button. A ClickEvent did not move the wizard. Cost: about 15 minutes. Would have helped: repaint the window before a capture; keyboard reachable wizard buttons.

**D02 (slowed). Screenshot command.** `capture screenshot` does not exist on this Editor. The working command is `capture editor_window --window "<title>"`. The `--name` flag I guessed does not exist.

**D02b (slowed). Create Config opens three wizards.** Save System Create Config also opened the scene-system wizard and the Game Management wizard. I did not set up Game Management and closed its window. The Save System wizard was finished in 5 steps. Play mode was blocked until I pressed "Update save file classes" on the Save System page (found under Project Settings > Abstract Pixel > Save System).

**D03 (blocked). Adding my own Settings through "+ Add Setting".** The button on the Settings Page did not open a picker. I tried four times: two clicks, a navigation submit, a window list (no picker window), and the Project Settings tree (one extra text field, not confirmed as a picker). Not tried: typing into that text field.

**D05 (blocked, crash). Selecting the Settings Registry asset.** Selecting it dropped the Editor's connection on several tries; each time I reopened the project with `unity open`. The peer session reported a fix (DirectX 11). After the switch, one selection worked and the Inspector showed; the crash came back on a later capture attempt.

**D06 (blocked). Adding my Settings through the Registry Inspector.** The Inspector shows "All Settings List" with 4 category groups, each with a "Settings" list. I tried to append my two Settings with a script, the same thing the list's "+" would do. It raised a NullReferenceException each time. I did not read library code to find the cause.

**D07 (failed rule 2/3). Graphics preset does not apply or save.** `SettingsActions.Set<GraphicsPresetSetting>(0)` stored 0 but `QualitySettings.GetQualityLevel()` stayed 0. Setting 4 afterwards also left the level at 0. After a Play restart the preset read 0, not the last value I set. Expected: the quality level changes and the value is kept.

**D08 (failed rule 2). Master volume does not reach the audio listener.** Setting master volume to 0.2 stored 0.2, but `AudioListener.volume` stayed at 1. The README says volume needs BroAudio, which is in the project; I did not find the link that routes it.

**D09 (blocked). Keyboard and gamepad input never reached the UI.** Tried in Play mode, with the Editor focused: keyboard Down arrow, Enter, a gamepad device added at runtime with the left stick, and A. None moved the highlight or pressed a button. Queued events reached the device (a DualSense was the current gamepad), but the EventSystem did not react. Pressing buttons by invoking their click handlers worked. Would have helped: a documented way to send UI input to the Game view in the Editor.

**D10 (fixed in my code). Missing Setting crashed the start screen.** `GameFlow` read `SettingsActions.Get<ShowTimerSetting>()` directly. With the Setting missing from the Registry, that returned null and threw a NullReferenceException on Play. I changed `GameFlow` to treat a missing Setting as "timer on".

**D11 (confusing). Settings Menu rows show no labels.** In the Settings screen still (`Stills/09_settings_from_start.png`), the rows show their dropdowns and sliders, but the labels next to them are not visible. Could be the label font or the row layout. Not investigated.

**D04 (confusing). Registry fields.** Opening the Registry in code shows `AllSettingsList` and `saveId`. I did not read library code to learn what the list holds.

## 3. Wrong guesses about the API

- Guessed `unity command capture screenshot --view game`. Right: `unity command capture game_view --output-path <file>` for the Game view, and `capture editor_window --window "<title>"` for an Editor window.
- Guessed `--name` for the window capture. Right: `--window`.
- Guessed `unity command editor set_auto_tick --enable true`. Right: `--enabled true`.
- Guessed `unity command editor dialog`. Right: no such command here.
- Guessed the Start button needed a ClickEvent. Right: a NavigationSubmitEvent (D01).

## 4. Messages I did not understand

- `No command named 'editor dialog' is available.` The Settings wizard is a normal window, so this did not matter, but the message gave no hint of the right name.
- `Select the save system config and press Update save file classes.` (the Save System fix window). The button is on the Save System Project Settings page, not on the config asset's Inspector.
- `capture editor_window has no parameter --name` lists the valid flags. Clear enough.

## 5. Library files I opened

- `LocalPackages/AbstractPixelLibrary/Modules/Settings/README.md`: allowed, read in full.
- `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/README.md`: allowed, read in full.
- Skill files `unity-cli` and `unity-pipeline`: loaded as the brief asked. Not library files.
- Type names for brightness, volume, resolution and preset were found by reflection (name list only). No `.cs` file was opened.
- Not on the allowed list: none.

## 6. Code I wrote by hand for the menu

Files under `Assets/Game/`:
- `GameFlow.cs`: 132 lines. Opens and closes the start, pause and Settings screens, and moves the highlight. This is the menu code. It also shows or hides the timer.
- `GameFovApplier.cs`: 22 lines. My Applier, from `SettingApplier`. Rule 5 is BLOCKED (D03).
- `GameFovSetting.cs`: 12 lines. My FOV Setting, from `FloatSliderSetting`.
- `ShowTimerSetting.cs`: 10 lines. My Show Timer Setting, from `BoolSetting`.
- `SpinCube.cs`: 10 lines. Spins the cube. Not menu code.
- `TimerText.cs`: 20 lines. Counts seconds. Not menu code.

Total menu code under `Assets/Game/`: 132 lines (`GameFlow.cs`). Total for my Setting and Applier: 44 lines (`ShowTimerSetting.cs` 10, `GameFovSetting.cs` 12, `GameFovApplier.cs` 22).

Editor-only builders, outside `Assets/` (not game code): `AgentScripts/BuildScene.cs` (118 lines, builds the objects and the Canvas), `AgentScripts/WireButtons.cs` (50 lines, wires the buttons), `AgentScripts/Probes/Pad.cs` (66 lines, test input driver).

## 7. Readability

Only the screens I captured:
- **Start screen** (`Stills/06_start_screen.png`): clear. Title "Start" and three buttons (Play, Settings, Quit) read at a glance.
- **Settings screen** (`Stills/09_settings_from_start.png`): tabs read, but the Row labels are not visible (D11). Without labels, a player cannot tell which slider or dropdown is which. This is the main readability problem.
- **Setup wizard**: the text is clear, but the screen after "Create Settings" is dense. Step 5 asks for a drag under a Canvas, which is not explained in the wizard itself.
- **README**: numbered steps are easy to follow. Section 2 step 1 says the window "opens by itself once per Editor session", but not that the Start button needs the keyboard or the mouse.

## 8. What I did not finish

- Setup wizard: all six steps done. Step 5's drag under a Canvas was replaced by building the Canvas in a script.
- README steps 2 to 9: the Registry is set up and Rows are filled. Step 2 (Settings Page tick list) and the Add Setting step were not done (D03).
- Save System: done.
- Game scripts: done.
- Start screen: done and captured (`Stills/06_start_screen.png`).
- Pause screen: built, but not reached in Play mode (Escape never reached the UI, D09).
- Settings screen from the start screen: done and captured.
- Escape and gamepad B to close Settings: BLOCKED (D09).
- Gamepad Start and Escape to pause: BLOCKED (D09).
- Rule 1 pause path (Resume, Settings, Main Menu from the pause screen): BLOCKED (D09).
- Rule 2 resolution: BLOCKED (not tested).
- Rule 2 brightness visible change: not confirmed by a still comparison.
- Rule 4 Show Timer: BLOCKED (D03, D06).
- Rule 5 FOV Applier: BLOCKED (D03, D06).
- Keyboard and gamepad navigation of the Settings rows: BLOCKED (D09).
- Stills: `Stills/01` to `Stills/10`. `Stills/inspector-registry-d3d11.png` is also in the folder, but I did not make it. No before/after pair for brightness.

## 9. Unity version, tokens and time

- Unity version: 6000.7.0b4 (the Editor reported this, not the brief's "6.7").
- Tokens: rough estimate about 250,000 for both sessions combined.
- Time: rough estimate, several hours including Editor restarts.
- Files left in place: `Assets/Game/`, `Assets/Settings/`, `Assets/Scenes/SampleScene.unity` (edited), `AgentScripts/`, `Stills/`, this report. Nothing deleted.
