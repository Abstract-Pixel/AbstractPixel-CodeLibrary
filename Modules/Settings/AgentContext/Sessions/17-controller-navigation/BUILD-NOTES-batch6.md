# 17 batch 6 build notes (findings 1 and 2, duplicate rows)

Start commit eb96301e (library). Rally Editor 6.3, Steam closed. Rally not committed.

## Built
- FINDING 1 (East on an open dropdown also left Settings): new Core `OpenDropdownCheck.IsListOpen()`; `BackPressLedger.WasHandled` (used by `BackRequester` and the toggle requesters) counts a press as used while a TMP dropdown list is open. The same press closes the list.
- FINDING 2 (tab arrival selected nothing after leaving Controls): cause was `RebindAction.RestoreGlobalInputAndUi` clearing the whole selection when a Controls row switched off with its tab (0.25 s after the new tab selected its row). Now it clears only a selection inside its own row (`ClearSelectionInsideThisRow`). Not caused by the doubled menu (checked with one menu: same).
- Tests: Core `OpenDropdownCheckTests` 4/4, GM `BackWithOpenListTests` 2/2 (55/55 requester tests). Not shown failing before the fix (no time). No test for RebindAction (it needs a rebind rig): checked in Play instead.
- Rally clone: copied the 17d Settings runtime files (TabController, TabPanel, SettingsCatalog, SettingsLog, AbstractSettingUI, SettingRowBackground) plus today's three fixes. Rally compiles clean; its own Settings runtime was older, so batch 5's findings partly came from old code.

## Checked
- Row 3 / finding 1 PLAY PASS (Rally Editor, virtual pad via eval): South opens Resolution list, East closes it and selection stays on the dropdown in Settings; a second East leaves Settings.
- Finding 2 PLAY PASS: shoulders walk Display>Graphics>Audio>Gameplay>Controls>Display and back; every arrival selects its first row, wrap included.
- 17d CONFIRMED in Rally Main Menu: Console "Two Settings menus are open at once: 'BaseTabButtons' and 'BaseTabButtons'", and the still shows doubled labels and doubled Description (`stills/b6-rally-display-tab.png`). From Pause: no warning, one clean menu (`stills/b6-rally-pause-settings.png`).

## Rally fix for the owner (not applied)
Both SettingsMenu copies react to the same SettingsStateSO: `Managers/GameManagment/AllStates/SettingsState` (GameManagment.prefab, persistent) and `MainMenuContent/StartSettingsState` (MainMenu.unity), each with its own MenuHolder and BackRequester. Switch off `StartSettingsState` in MainMenu.unity (or delete it): the persistent state already serves Main Menu and Pause. Then recheck: Main Menu > Settings shows one menu, no warning, Back works, the back click sound (StartSettingsState's wentBack calls PlayClickSound) still plays.

## Not checked
- Player build of these fixes; mouse after gamepad; Lab and GmStrangerTest Editors (copy refused by the permission check for GmStrangerTest, so tests ran in Rally only). Row 6 and Lab rows 1-3 still open.

## Surprises
- Rally clone now also holds the Settings runtime files above (uncommitted). Rally Editor rewrote SettingsMenu.prefab, 2 skybox materials and a font during Play; restored from backup.
- Scenarios `pause_settings_probe.json`, `kb_probe.json` added to Rally AgentScripts (untracked). First DpadUp in the main menu now selects QUIT (not PLAY) when the Editor has focus.

## Rally fix applied (owner approved)
- `MainMenu.unity`: `MainMenuContent/StartSettingsState` switched off (m_IsActive 1 to 0, one-line text edit; a normal scene save also dropped an unused 176-line Custom Mesh block, so I edited the text instead). Not deleted.
- Click sound: the persistent SettingsState's BackRequester in `GameManagment.prefab` already calls `UIAudioFeedback.PlayClickSound` on wentBack, so nothing was hooked (config read; the sound itself not listened to: UNVERIFIED by ear).
- Play checks (Rally Editor, probes `kb_probe`, `main_settings_back_probe`, `pause_settings_probe`): Main Menu > Settings: one menu, 0 "Two Settings menus" warnings, Back (gamepad East) returns to the main menu with a selection; Pause > Settings > Back: PASS, 0 warnings. Still: `stills/b6-rally-display-one-menu.png` (labels and Description single, no ghost).
- Rally files changed by me, uncommitted: MainMenu.unity (the one line), plus the clone's `LocalPackages/AbstractPixelLibrary` copies and new probe files `AgentScripts/Probes/Scenarios/{kb_probe,pause_settings_probe,main_settings_back_probe}.json`. Fonts and materials restored from backup; GameManagment.prefab hash unchanged. `PC_RPAsset.asset` shows modified (a Play run likely rewrote it); I did not revert it because I cannot tell it from your own earlier edits: check `git diff` on it.
