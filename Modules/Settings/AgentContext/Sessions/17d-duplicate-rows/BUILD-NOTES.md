# 17d duplicate Setting rows
Root cause (numbered; Rally part UNVERIFIED, I may not open the Rally Editor):
1. The library builds rows only in the Editor (Fill Rows). It skips a Setting that already has a Row, so it cannot make a doubled menu. Test RowFillerTests covers it. No Instantiate exists in Settings runtime code.
2. Rally's SettingsMenu.prefab (read only) holds each Row once per tab (Display 7, Audio 6, Graphics 9, Gameplay 2) and no Master Volume on Display.
3. But Rally has the SAME SettingsMenu prefab twice: in MainMenu.unity and inside GameManagment.prefab (SettingsState MenuHolder, with its own volume Rows). If both are on screen the Rows draw on top of each other: doubled and interleaved, a dimmer back copy, and another tab's Row (Master Volume) showing through. That matches the owner's photo.
4. UIScaleSetting and FpsCounterSetting Rows exist in Rally's menu but are not in Rally's Registry. Each Row logged an error every time it started.
Fix in the library: (a) a Row whose Setting is not in the Registry is hidden; the Registry error is logged once per Setting, not every build. (b) TabController warns once when a second Settings menu is enabled while another is open, naming both. 
Tests: MissingSettingReportTests (EditMode), OneMenuAtATimeTests (PlayMode). Settings EditMode 161/161, PlayMode 10/10 in the Lab.
Rally walk (other session): open Settings from Main Menu and from Pause; the Console should show no "Two Settings menus" warning. If it does, switch one instance off.
Still: gmstranger-display.png (GmStrangerTest Play mode, Display tab: each Setting once, Console had no menu warning from the scene). Lab sample menu has no rows by design (Fill Rows makes them in a copied menu), so the GmStrangerTest menu is the checked copy. GmStrangerTest clone synced to 3cc34382; 6.7 compile clean, Settings EditMode 161/161, PlayMode 10/10.
