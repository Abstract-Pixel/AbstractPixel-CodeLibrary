# 08b checks (checker A)
| Id | Kind | Result | Commit | Evidence | Stale if |
|---|---|---|---|---|---|
| lint | TEST | PASS | 86b4f034 | lint_gm 35 files, 0 errors, 1 old WARN (BaseSetting 22 public members) | LIB/Modules/Settings |
| suite | TEST | PASS | 86b4f034 | Settings EditMode 113/113 in the Lab | LIB/Modules/Settings |
| 1 | LOOK | PASS (760) | a4084146 | stills/checkA-fov-760.png; 480/1200: builder's fov-480/fov-1200 (batch 1) | LIB/Modules/Settings/Editor |
| 2 | LOOK | PASS | a4084146 | stills/checkA-fov-760.png (two open, three closed) | LIB/Modules/Settings/Editor |
| 3 | TEST + PLAY | PASS (builder) | 86b4f034 | RangeWithDefaultTests; stills/rally-fov-realmouse-760.png (real mouse, Ctrl+Z) | LIB/Modules/Settings/Editor/SettingsPage/Opened/Range |
| 4 | LOOK | PASS | a5de5faa | B1 fixed: stills/checkB-mixer-list-760.png, checkB-options-list-760.png (Rally) | LIB/Modules/Settings/Editor/SettingsPage/Opened |
| 5 | TEST | PASS | 86b4f034 | SavingTextTests | LIB/Modules/Settings/Editor/SettingsPage/Opened |
| 6 | TEST + PLAY | PASS | 7d6fe6e2 | AddSettingTests 7/7; Rally picker tree: each type once (All), Category tab flat; real-mouse popup blocked by Firewall prompt | LIB/Modules/Settings/Editor/SettingsPage/List/Add |
| 7 | TEST + PLAY | PASS (builder) | 86b4f034 | stills/preset-cell-edited-760.png; tier set by code, in-game menu not used | LIB/Modules/Settings/Editor/SettingsPage/Opened/Preset |
| 8 | PLAY | PASS (builder) | 86b4f034 | stills/more-menu-760.png | LIB/Modules/Settings/Editor/SettingsPage/List/Row |
| 9 | TEST | PASS | 86b4f034 | polymorphic drawer untouched (git diff b76ea9b0 shows no Core change) | LIB/Core/Editor |
| 10 | REVIEW | PASS | 7d6fe6e2 | CHECK-REPORT.md checker B review; lint 0 errors, all files under 400 lines | - |
| 11 | LOOK + PLAY | PASS (builder) | 86b4f034 | stills/card2-top-760.png; Rally add, remove dialog, Ctrl+Z | LIB/Modules/Settings/Editor/SettingsPage/List |
| 12 | OWNER | files present | 8d062ff6 | stills/, videos/add-remove-setting.mp4 (Remove dialog not in clip: Windows dialog) | - |
| 08a-6b | PLAY | OWNER | - | real click landed on a Windows Firewall prompt (Shell_SystemDim over the whole screen); not answered: system security setting. Steps: Sessions/08a-settings-page-list/OWNER-SUMMARY.md | LIB/Modules/Settings/Editor/SettingsPage/List/Row |
| 08a-registry | TEST | PASS | a4084146 | Rally Registry diff: drops IsActive, isDefaultValuesPreGenerated, editorDebugToolbar (31 each), FOV targetType, Brightness min/max/defaultPostExposure; none exist in code; 9 CurrentValue lines are Play-mode values | - |
| orch-fov | LOOK | FIXED | a4084146 | row Default now 70 = marker (stills/checkA-all-tab-760.png) | SettingRowText.cs |
| orch-numbers | LOOK | FIXED | a4084146 | Category titles between groups on All and in search (checkA-all-tab-760.png) | SettingsListCard.cs |
| orch-renderscale | LOOK | NOT A BUG, now same | a4084146 | Rally's display range is 0..1.5, the Lab's 10..150; row now shows the stored 1 in both | SettingRowText.cs |
| orch-card1 | LOOK | FIXED | a4084146 | hint gone with a Registry set (checkA-all-tab-760.png) | SetupCard.cs |
| orch-picker | PLAY | FIXED | a5de5faa | each type once on the All tab (B2) | AddSettingPicker.cs |
| 6.7 | BUILD | PASS | 7d6fe6e2 | GmStrangerTest (6000.7.0b4) library copy at 7d6fe6e2: 0 errors, no Settings CS warning | LIB/Modules/Settings |
| suite-B | TEST | PASS | 7d6fe6e2 | Lab Settings EditMode 114/114, PlayMode 6/6; Lab and Rally compile 0 errors | LIB/Modules/Settings |
| renderscale-B | LOOK | PASS | 7d6fe6e2 | Rally row shows the stored 1 (= 100 %, display range 0..1.5) and the marker agrees | SettingRowText.cs |
| rally-walks | BUILD | NEEDS BUILD | 7d6fe6e2 | runtime changes are renames only (ApplyLogicInstantly, *SaveData) plus the removed editor-only toolbar field; Rally compiles clean. Steps: PIPELINE.md "The Rally build walk" | LIB/Modules/Settings/Runtime |
