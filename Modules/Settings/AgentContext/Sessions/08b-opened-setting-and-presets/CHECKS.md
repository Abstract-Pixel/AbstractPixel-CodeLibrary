# 08b checks (checker A)
| Id | Kind | Result | Commit | Evidence | Stale if |
|---|---|---|---|---|---|
| lint | TEST | PASS | 86b4f034 | lint_gm 35 files, 0 errors, 1 old WARN (BaseSetting 22 public members) | LIB/Modules/Settings |
| suite | TEST | PASS | 86b4f034 | Settings EditMode 113/113 in the Lab | LIB/Modules/Settings |
| 1 | LOOK | PASS (760) | a4084146 | stills/checkA-fov-760.png; 480/1200: builder's fov-480/fov-1200 (batch 1) | LIB/Modules/Settings/Editor |
| 2 | LOOK | PASS | a4084146 | stills/checkA-fov-760.png (two open, three closed) | LIB/Modules/Settings/Editor |
| 3 | TEST + PLAY | PASS (builder) | 86b4f034 | RangeWithDefaultTests; stills/rally-fov-realmouse-760.png (real mouse, Ctrl+Z) | LIB/Modules/Settings/Editor/SettingsPage/Opened/Range |
| 4 | LOOK | FAIL | a4084146 | bug B1: list fields squashed (stills/checkA-mixer-list-squashed.png) | LIB/Modules/Settings/Editor/SettingsPage/Opened |
| 5 | TEST | PASS | 86b4f034 | SavingTextTests | LIB/Modules/Settings/Editor/SettingsPage/Opened |
| 6 | TEST + PLAY | PASS with open choice B2 | a4084146 | builder's Rally run; picker labels mine, not seen in a still | LIB/Modules/Settings/Editor/SettingsPage/List/Add |
| 7 | TEST + PLAY | PASS (builder) | 86b4f034 | stills/preset-cell-edited-760.png; tier set by code, in-game menu not used | LIB/Modules/Settings/Editor/SettingsPage/Opened/Preset |
| 8 | PLAY | PASS (builder) | 86b4f034 | stills/more-menu-760.png | LIB/Modules/Settings/Editor/SettingsPage/List/Row |
| 9 | TEST | PASS | 86b4f034 | polymorphic drawer untouched (git diff b76ea9b0 shows no Core change) | LIB/Core/Editor |
| 10 | REVIEW | checker B | - | - | - |
| 11 | LOOK + PLAY | PASS (builder) | 86b4f034 | stills/card2-top-760.png; Rally add, remove dialog, Ctrl+Z | LIB/Modules/Settings/Editor/SettingsPage/List |
| 12 | OWNER | files present | 8d062ff6 | stills/, videos/add-remove-setting.mp4 (Remove dialog not in clip: Windows dialog) | - |
| 08a-6b | PLAY | UNVERIFIED | - | not done: real-mouse tick box and ≡ drag in Rally (context limit) | LIB/Modules/Settings/Editor/SettingsPage/List/Row |
| 08a-registry | TEST | PASS | a4084146 | Rally Registry diff: drops IsActive, isDefaultValuesPreGenerated, editorDebugToolbar (31 each), FOV targetType, Brightness min/max/defaultPostExposure; none exist in code; 9 CurrentValue lines are Play-mode values | - |
| orch-fov | LOOK | FIXED | a4084146 | row Default now 70 = marker (stills/checkA-all-tab-760.png) | SettingRowText.cs |
| orch-numbers | LOOK | FIXED | a4084146 | Category titles between groups on All and in search (checkA-all-tab-760.png) | SettingsListCard.cs |
| orch-renderscale | LOOK | NOT A BUG, now same | a4084146 | Rally's display range is 0..1.5, the Lab's 10..150; row now shows the stored 1 in both | SettingRowText.cs |
| orch-card1 | LOOK | FIXED | a4084146 | hint gone with a Registry set (checkA-all-tab-760.png) | SetupCard.cs |
| orch-picker | PLAY | PARTLY, B2 | a4084146 | entries labelled with their Category | AddSettingPicker.cs |
| 6.7 | BUILD | UNVERIFIED for a4084146 | - | builder: 0 errors at 86b4f034; my changes are plain UITK/SerializedProperty calls | LIB/Modules/Settings |
