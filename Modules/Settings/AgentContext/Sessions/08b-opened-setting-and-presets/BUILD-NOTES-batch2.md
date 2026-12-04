# 08b builder batch 2 (rows 6-12): stopped before stills, CONTINUE
## Built (88b9808c)
- Card 2: "+ Add Setting" button right under the card's hint, then a full-width separator (purple tint, accent alpha
  0.35: it matches the violet outlines of rows and the opened Setting better than grey), then search, tabs, rows.
  The old `+` in the footer is gone.
- Picker (`List/Add/AddSettingPicker`, Unity AdvancedDropdown with its own search): lists Setting classes the game
  does not have yet (`AddSettingChoices`). On a Category tab it adds into that Category; on All, each Category is a folder.
- Row ⋯ menu (`List/Row/SettingMoreMenu`): Apply now, Save to the settings file, Set current value to Default, Wipe its
  saved value, then Remove Setting… (dialog: Remove / Keep). Remove and Add go through `SettingsListEdit` with Undo.
- Graphics Preset opens a "Preset table" box after Value (`Opened/Preset/*`): rows = Settings any tier controls,
  columns = tiers, header = tier name + "Unity: <quality level>". List Settings get a dropdown of their options, others
  the matching field. `+` in an empty cell gives that tier a value; × removes the row; "+ Add a Setting to the table".
- `SettingDebugToolbarDrawer` and `SettingDebugToolbarAttribute` deleted (the deletion landed in 481b7087, another
  session's commit, because I had staged it with git rm before that session committed).
## Checked
- TEST PASS: AddSettingTests (6), PresetTableRowsTests (4). Settings EditMode 113/113. Lab compile clean. Lint 0 errors.
- Row 9: polymorphic drawer untouched, so other modules' tests were not needed.
## Not checked
- LOOK rows 6, 7, 8, 11 and OWNER row 12: no stills or clip yet (screen grab blocked, see PROGRESS.md Handover).
- PLAY rows 6, 7, 11 in Rally: not done. UNVERIFIED: 6.7 compile; batch 1 real-mouse drag.
## Surprises
- Public method names shortened for the new lint (BaseSetting / ISettingBackend): ApplySettingLogicInstantly →
  ApplyLogicInstantly, Save/Load/RemoveFromDataTransferObject → SaveToSaveData / LoadFromSaveData / RemoveFromSaveData.
  No Rally or GmStrangerTest code uses them (grep). Game code that did would need the new names.
- Touching those files pulled 4 old test files into the lint: I added access words, [Serializable] and shorter test names
  (ResolutionSaveTests, SaveKeyTests, SettingsChangePathTests, ShippedSaveTests). Same tests, same checks.
- The Preset table cell for a list Setting stores the option's place (IntValue), as the game already reads it.
- Test Setting classes (assemblies ending in ".Tests") never show in the picker.
## Decided without you
- Settings.Editor may not reference Core.Editor (asmdef allowlist), so the picker uses Unity's AdvancedDropdown and
  TypeCache directly instead of Core's SearchableDropdown / PolymorphicTypeUtility.
- Debug actions live in the row's ⋯ menu (the ⋯ button is on the row, the opened Setting sits under it).
- Removing the last Setting of a Category keeps the empty Category group.
## Open for checker A (orchestrator note in the ticket)
- FOV row Default 64 vs slider "Default 70"; All-tab numbers restart per Category.
