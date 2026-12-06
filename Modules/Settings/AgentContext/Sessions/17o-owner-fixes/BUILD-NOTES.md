# 17o owner fixes
Built: (1) BaseSettingsMenu.prefab now saves only the Display panel on; TabController keeps the player's last tab when reopened. (2) List header: dark category bar with count, header strip with border and column tooltips. (3) Preset table: every cell sits in an equal-width slot (the "+" Button had other margins than fields, shifting the VSync row); boxed header cells with separators.
Checked: TEST PlayMode TabPanelVisibilityTests 2/2 pass (saved all-on / all-off). Compile clean Lab (Unity 7) and GmStrangerTest (6.7). Lint 0 errors.
Not checked (UNVERIFIED): editor-window stills of list header and preset table at two widths, Play-mode Game-view still. Steps: open Settings page in Lab, run CaptureEditorWindow.cs (in ../ProjectRallyShift/AgentScripts/Tools).
Surprises: Rally's and GmStrangerTest's own SettingsMenu prefabs were not changed (still saved all-on; runtime already shows one panel).
Not tested: the cell-logic regression test (fix is layout only, no testable logic).
Stills (stills/): list-wide, preset-wide, menu-play pass (one panel, headers readable, preset cells aligned). Not captured: narrow width (Project Settings window is docked, not resized). Display tab shows no rows in the Lab scene: not from this change.
Round 2 (owner 4.png/5.png): rows now one line (name, equal slots, x); purple header strips; padding; 'Unity: —' when the project has no matching Quality level (Lab has only Mobile and PC; Ultra tier is not in the Lab registry, use Add Ultra). Stills: stills/preset-wide, preset-narrow, list-wide, list-narrow (narrow = page width 760).
