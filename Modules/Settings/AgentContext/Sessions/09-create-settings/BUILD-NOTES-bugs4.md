# 09 bug round 4 (builder B4): B1 card 5 wired

## Built
- `Editor/SettingsPage/OwnLookCard.cs` (new, card 5 moved out of `LaterCards.cs`): Settings Menu field is live
  (starts on the Game Copy menu, remembers a menu picked by hand while the Editor is open). "Fill Rows on every tab"
  opens the menu prefab, fills every tab, saves it, logs how many Rows it added. Clear errors for no menu, no Registry,
  or a prefab without Settings Menu Rows.
- `RowFiller.FillEveryTab(rows, registry)`: loops the menu's tab panels and calls the existing `Fill` (no copy).
  Panels with Category None are skipped.
- "Copy the menu" and "Copy a Row type" stay greyed: ticket 18 (copy window) owns them (its rows 2 and 3).
  Tooltip now says "Comes in the copy window ticket."

## Checked
- TEST: `RowFillerTests.FillsEveryTab` (Display + Audio panels filled, no-Category panel left empty). Settings
  EditMode tests 146/146 pass (run before the test's rename to fit the lint name limit).
- Edit mode, once (Lab, Unity 7 a16, `script eval`): copied the library's BaseSettingsMenu to a temp Assets folder,
  built card 5, set the field to it, invoked the Fill button's own click handler: 0 Rows before, after
  Display 7, Graphics 9, Audio 5, Gameplay 6. Copy buttons disabled, Fill enabled. Temp folder deleted.
- Compile clean (FRESH), lint 0 errors.

## Not checked
- UNVERIFIED: a real mouse click on the open Settings Page (Project Settings > Abstract Pixel > Settings, card 5).
- UNVERIFIED: the field's default with a real Game Copy (the Lab has none, so it showed empty). Steps: Create
  Settings in a scratch project, open the page, field should show the new menu; press Fill.
- Undo: Fill on a prefab asset is a prefab save, so Ctrl+Z does not take the Rows out (same as editing a prefab
  file). Not tried.

## Surprises
- Card 5 now lives in its own script `OwnLookCard.cs`; `LaterCards` holds cards 3 and 4 only.

## Decided without you
- Field remembers a hand-picked menu only for the Editor session (static), not saved to disk.
