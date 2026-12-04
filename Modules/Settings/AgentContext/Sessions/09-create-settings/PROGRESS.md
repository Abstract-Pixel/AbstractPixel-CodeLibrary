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
