# 09c checks (checker A)

| Row | Kind | Result | Commit | Evidence | Stale if |
|---|---|---|---|---|---|
| 1 Tab button after Gameplay, panel in the shared scroll view, same tab code | LOOK + PLAY | PASS | 235ff464 + fix | `stills/ca-r5-1280x800-controls-mouse.png`; Play log in CHECK-REPORT (tab switches by mouse, keys, pad) | `Runtime/Prefabs/BaseSettingsMenu.prefab`, `Runtime/UI/Navigation/Tab*.cs` |
| 2 Empty named content + placeholder, no Rows, no InputRebinding reference | TEST + LOOK | PASS | 235ff464 | `ControlsTabTests.PanelEmptyInScrollView`, `NoInputRebindingReference`; placeholder line in both row 5 stills | `BaseSettingsMenu.prefab`, Settings asmdefs |
| 3 Create Settings / Game Copy include the tab; Fill Rows leaves it empty, no warning | TEST + PLAY | PASS | 235ff464 | `GameCopyMakerTests.CopyHasEmptyControlsTab`, `RowFillerTests.ControlsTabStaysEmpty`; fresh copy in GmStrangerTest: Fill Rows added 32, no warning, Controls empty in Play | `Editor/GameCopy/*`, `Editor/Menu/RowFiller.cs` |
| 4 Keys and controller reach the tab, selection stays on the tab button, Back works | PLAY | PASS after fix | fix commit | `stills/ca-r4-pad-selection-on-controls-tab.png`, `ca-r4-back-to-main-menu.png`; test `ControlsTabTests.PadSelectionStaysOnTab` | `BaseSettingsMenu.prefab`, Core `AutoSelectUIOnEnable.cs`, `TabPanel.cs` |
| 5 Fits 1280x800 and 1920x1080 under the game's Canvas | LOOK | PASS | 235ff464 | `stills/ca-r5-1280x800-controls-mouse.png`, `ca-r5-1920x1080-controls-pad.png` | `BaseSettingsMenu.prefab` |
| 6 README + Create Settings last page line | LOOK | PASS | 235ff464 | README.md last paragraph; summary text from a real `CreateSettings.Make` run (CHECK-REPORT). Window page itself not opened | `README.md`, `Editor/GameCopy/CreateSettings.cs` |
| 7 Clip, low-res | OWNER | DONE | fix commit | `videos/09c-controls-tab-and-back.mp4` (854x480, 46 KB, 30 s), `videos/09c-clip-contact-sheet.png` | `BaseSettingsMenu.prefab` |
