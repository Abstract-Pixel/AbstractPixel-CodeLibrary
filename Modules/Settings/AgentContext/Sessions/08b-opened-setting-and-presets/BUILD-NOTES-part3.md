# 08b builder part 3: Rally checks, stills, clip, two bug fixes — BUILT
## Built (86b4f034)
- Add Setting picker: picking a Setting added nothing in the real Editor. Unity swaps an AdvancedDropdown item's id
  for a hash of its name, so the id lookup missed. Each item now carries its Category and type (`List/Add/AddSettingItem.cs`).
  The old tests called the add code directly, so they could not see it.
- Preset table number cells: `PropertyField` kept room for a hidden label and the number box was a thin empty bar.
  Cells are now plain bound IntegerField / FloatField / Toggle / TextField (`Opened/Preset/PresetCellField.cs`).
## Checked (all in Rally's Editor, real Windows mouse/keyboard via os_input.ps1)
- LOOK card 2 top: stills/card2-top-760.png (Add Setting, purple separator, search, tabs). PASS.
- LOOK opened Setting: stills/opened-setting-760.png (FOV); opened-preset-760.png (Preset table). PASS after the cell fix.
- LOOK row 8 ⋯ menu: stills/more-menu-760.png (Apply now, Save, Set to Default, Wipe, Remove Setting…). PASS.
- PLAY row 7: typed 0.6 in Low / Render Scale (stills/preset-cell-edited-760.png), saved to the Registry, Play,
  `SettingsActions.Set<GraphicsPresetSetting>(0)` → Render Scale 0.6. Tier picked by code, not the in-game menu. Put back to 0.5 and High.
- PLAY rows 6 and 11: picker shows only missing types, search works, added Camera Shake into the folder picked
  (Display or Gameplay), Remove asks first ("Remove "Camera Shake" from this game? … Ctrl+Z brings it back"), Ctrl+Z restores it. PASS.
- OWNER row 12 clip: videos/add-remove-setting.mp4 (42 KB, 406x480, 10.5 s), remade from Unity's own grabs (no taskbar):
  All 31, picker, search "camera", All 32 with Display 8, then All 31 after Remove. Frames checked from the final file.
  The Remove dialog itself is not in it: a Windows dialog pauses Unity, so Unity cannot grab it.
- PLAY row 3 (batch 1 leftover): real-mouse drag of the FOV marker to 88.43 saved, Ctrl+Z restored (stills/rally-fov-realmouse-760.png). PASS.
- Unity 6.7: GmStrangerTest library copy moved to 86b4f034, 0 errors, 0 Settings warnings.
- TEST: Settings EditMode 113/113. Lint 0 errors. Row 9: polymorphic drawer untouched.
## Not checked
- Choosing the tier through Rally's in-game settings menu (I used the public call). OWNER can try: Play, Settings, Graphics Preset Low.
- Stills at 480 and 1200 for the new parts (rows name 760 only).
## Surprises
- On the All tab, searching the picker lists "Camera Shake Setting" five times (once per Category folder) with no
  Category shown; the first one goes to Display. Worth a Category label in search results (checker A).
- FOV is a decimal Setting, so dragging gives "Default 88.429"; no rounding to a step.
- A Preset cell's tooltip is the developer text from `SettingOverrideMapping` ("Use this if the target is a BaseSetting<float>…").
- The ⋯ menu still is a Windows screen capture (ffmpeg gdigrab): a Windows menu pauses Unity, so Unity cannot grab it.
## Decided without you
- Did not answer the Windows Firewall prompt for Rally's dev build (security setting; owner's yes not given in chat). Moved
  Rally's Project Settings window to monitor 2 instead.
- Rally's Registry diff grew: old fields `IsActive`, `isDefaultValuesPreGenerated`, `editorDebugToolbar` drop on save (no script
  has them), and Play mode wrote runtime `CurrentValue`s. My test edits (0.6, Camera Shake, FOV 88.43) are all reverted. Left uncommitted for checker A.
## Repo state
- Library main at 86b4f034 + this notes commit. Rally and GmStrangerTest library copies checked out at 86b4f034 (detached), pointers not committed.
- Open from before: FOV row Default 64 vs marker "Default 70"; All-tab numbers restart per Category (checker A).
