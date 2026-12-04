# 09 Create Settings: builder progress (batch 1)

Start commit: ae7fce32. Start size 105k (above START_MAX 80k: system prompt, tools and memory before the first read).

- [x] 3 Fill Rows: TEST pass (RowFillerTests 4/4). Inspector button on TabPanel. ctx 150k
- [x] 1 Create Settings copy step: TEST pass (GameCopyMakerTests 4/4). Button wired on card 1. ctx 205k
- [x] 2 Int slider Row: script + library prefab made. PLAY not done. ctx 205k
- [x] 2b Menu prefab shape: library menu repaired (Root > Content, AutoSpatialNavigation, keyboard first-pick, Row slots, 4 tabs). LOOK/PLAY not done. ctx 215k
- [x] 4 Hook in Core.Editor + game management uses it. GM EditMode 581/581. ctx 229k
- [~] Ultra: code done (Create Settings calls AddWhereMissing, hook does not). PLAY in GmStrangerTest NOT done.

## Handover

Stopped at WRAP_AT (229k). Everything above is committed; tests: Settings 138/138, GM 581/581; lint --module Settings clean.

Next (in order):
1. PLAY Ultra (GmStrangerTest, 6.7): restore its QualitySettings, delete "PC_RPAsset Ultra.asset" (07c CHECK-REPORT), press
   Create Settings, check Quality lists Ultra and the last dialog names it.
2. PLAY the menu in the Lab: drop the Game Copy menu under a Canvas, Fill Rows on each tab, Play, mouse + keyboard + gamepad.
   Look for: tab switching, Rows bind (no "[Settings UI] Could not bind"), int slider steps in whole numbers, description panel.
   The Game Copy menu is still 1 Canvas at root with Content stretched full screen; layout of the 4th (Gameplay) tab button untested.
3. LOOK still of the Settings Page card 1 with the Create Settings button.
4. Lab + Rally compile (Rally: runtime changed in TabPanel, TabController, AbstractSettingUI, new IntSettingUISlider, SettingsMenuRows).

Open findings:
- Card 5 "Fill Rows on every tab" button on the Settings Page not built (needs a chosen menu); Fill Rows is only on each tab's inspector.
- Asset files made by Create Settings cannot be undone by Unity's Undo; only the Preloaded Assets change records Undo.
- Game management's onboarding: the hook menu path is not added to OnboardingResult.CreatedPaths, so a failed run does not delete it.
- OnboardingBuilderTests.cs has old over-long test names (lint ERROR when the file is linted on its own; not in the Settings gate).

# Batch 2

Start commit: 9641d5bf. Start size 94k (above START_MAX 80k: system prompt, tools, memory).

- [x] Ultra PLAY (GmStrangerTest): PASS. Real click on Create Settings, real folder picker; Quality = Mobile,PC,Ultra; last page names Ultra; Registry in Preloaded. ctx 158k
- [x] Menu PLAY (in GmStrangerTest, 6.7): PASS after fix 7956daf9. Real-click Fill Rows x4 (9/11/5/7 Rows, 2nd press adds none); real-click open; keyboard Down picks Display tab then Rows; Back closes; no warnings. stills b2-02..04. Int slider not PLAYed (Template has no IntSliderSetting). ctx 220k
- [x] LOOK Settings Page card 1: PASS, stills/b2-01-settings-page-card1.png. ctx 158k
- [ ] Lab + Rally compile
- [x] Split OnboardingBuilder.MakeMenus (lint): 3b251c61, GM 581/581, GM lint 26 -> 24 errors. ctx 120k
- [~] 5 cold setup: DESIGN 10 steps 1, 5, 6, 9 done in GmStrangerTest (standalone path, SetActive On Click, no script edits). Steps 2-4, 7, 8 not done. ctx 220k
- [ ] 6 hand-over path

## Handover (batch 2)

Stopped at WRAP_AT (~225k). Committed: 3b251c61 (MakeMenus split), 1c1e92c2 (unused panel prefabs deleted), 7956daf9 (menu root fix).
Tests: Settings 138/138, GM 581/581. Lint: Settings 0 errors; GM 24 (was 26), none new.

Next (in order):
1. Rally compile (wait_compile.sh rally AbstractPixel.Settings) after moving Rally's library clone; Lab compile is clean.
2. Must-have 6 hand-over in GmStrangerTest (scene Assets/Scenes/SettingsCold.unity is ready): GM onboarding, "use my own menu" =
   Assets/GameSettings/Settings Menu.prefab; record each manual step (DESIGN 11.3).
3. Must-haves 7-9 (both onboarding orders) and DESIGN 10 steps 2-4, 7, 8.
4. Int slider PLAY: Template has no IntSliderSetting; add one with Add Setting in the scratch project, Fill Rows, drag in Play.
5. Restore GmStrangerTest after (git checkout; delete Assets/GameSettings, Assets/Scenes/SettingsCold.unity, PC_RPAsset Ultra).

Open findings:
- Menu has no background: hard to read over the scene (stills/b2-03-play-open.png). LOOK / owner call.
- Display Row for FpsCounterSetting shows the label "Screen Space Ambient Occlusion" (Template Registry name?).
- Keyboard Down from the Display tab skips the Resolution Row (goes to Screen Mode). Not looked into.
- os_input.ps1 "key" sends no scan code, so Unity's Input System ignores it; a scan-code sender worked ($TEMP/key.ps1 idea: MapVirtualKey).
- capture editor_window crashed GmStrangerTest under DX12 (Unity 6.7b4 GrabIntoRenderTexture); reopened with -force-d3d11, fine since.
