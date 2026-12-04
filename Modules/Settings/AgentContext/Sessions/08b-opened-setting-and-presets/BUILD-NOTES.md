# 08b builder batch 1 (rows 1-5)
## Built
Row arrow opens one Setting at a time (remembered by Save Key) under its row: full width, joined, one violet outline.
Five boxed foldouts (StateInspector.uss loaded by path; open state in SessionState per title). Range control
`Opened/Range/RangeWithDefaultField` over tested rules `RangeWithDefault`. Value per kind (slider / list / on/off /
other = plain Default field). Saving foldout (`SavingText`). Buttons: Reset to Default, Copy… (greyed), Open the script.
## Commits
fec5e49f (code + tests), plus the notes commit after it.
## Checked
- 1 LOOK PASS: stills/fov-480.png, fov-760.png, fov-1200.png (Lab).
- 2 LOOK PASS: stills/fov-760.png (What the player sees + Value open, three closed).
- 3 TEST PASS: RangeWithDefaultTests (9). PLAY in Rally: drag 50%->75% on FOV bar: "Default 70 -> Default 100",
  Registry FOV DefaultValue 100, row Default refreshed (stills/rally-fov-drag-760.png); one Undo -> 70. Rally compile clean (6.3).
- 4 LOOK PASS: stills/fov-760.png, list-vsync-760.png, onoff-760.png.
- 5 TEST PASS: SavingTextTests (5); LOOK stills/saving-warning-760.png.
- Settings EditMode 103/103. Lab compile clean, no new warnings. Lint 0 errors.
## Not checked
- OWNER: drag the FOV marker with the real mouse (my drag was UI Toolkit pointer events, no OS mouse). Steps: Project
  Settings > Abstract Pixel > Settings > ▶ on Field Of View > drag the violet dot > Ctrl+Z.
- UNVERIFIED: Unity 6.7 compile (GmStrangerTest) not run this batch. No int slider exists in the Lab or Rally registries.
- Owner clip skipped: Add Setting and the Preset table come in batch 2.
## Surprises
- Range boxes and the marker show the STORED numbers (FOV 40..120, Default 70), while the row's Default column shows the
  menu number (FOV 64). Same Setting, two numbers on screen.
- Reset to Default replaces the Setting with a fresh copy from its script (keeps only the in-game tick). Undo works.
- The Save Key box can be typed in, but nothing is renamed: it shows the warning and the exact rename steps.
- Two folders split to meet lint: List/Row/ (row files moved with their .meta) and Opened/Range/.
- My still script once typed into the Name box by mistake (Lab FOV name); undone, but my SaveAssets made Unity rewrite
  the Lab's LabSettingsRegistry.asset in today's format (dropped old IsActive / isDefaultValuesPreGenerated fields,
  added saveId, unwrapped long lines). All values are the same. That file is the owner's uncommitted file.
- Rally's library checkout moved from 0295d36c to fec5e49f (needed to test there); its own changes kept.
## Decided without you
- No Step field: the Setting classes have none. The range has whole numbers or not; Step needs a runtime field (batch 2 or later).
- Save Key is the class name, so it is shown with a warning instead of being edited.
## Repo state
Library: committed by path; ~560 unrelated changes left as they were. Lab: LabSettingsRegistry.asset reformatted (above).
Rally: Registry dirty in memory only (value back to 70), not saved; file on disk unchanged.
