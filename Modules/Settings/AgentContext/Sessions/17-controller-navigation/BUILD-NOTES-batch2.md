# 17 batch 2: build notes

## Built
- Right from Back (09c): new marker `StayInLineOnLeftRight` (Core UiUtilities). `AutoSpatialNavigation` drops a Left/Right target that is not on the marked button's own line. Added to the Back Button in `BaseSettingsMenu.prefab`. Right from Back now goes nowhere unless a button shares its line, on every tab.
- Scroll bar: the one shared ScrollRect (`All Setting Pannels`, used by all five tab panels, Controls included) changed from AutoHide to Permanent.
- Row background: new `SettingRowBackground` (Settings `Runtime/UI/RowBackground/`) plus a child `Row Background` Image (first child, stretched, ignores layout) on the dropdown, slider, int slider and toggle Row prefabs. Colours: normal, highlighted (hover), selected (keyboard/pad selection anywhere inside the Row), pressed (hover + pointer held). Restyle = the Image's sprite + four colours.

## Checked
- Compile clean in GmStrangerTest (Unity 6.7). Settings EditMode 160/160.
- Self-check (Play, GmStrangerTest): spawned slider Row; background alpha 0.04 normal, 0.14 when its slider is selected, 0.04 after deselect.
- Lint `--module Settings` 0 errors, `--module GameManagement` 0 errors.

## Not checked (for the checker)
- PLAY real input: Right from Back on Controls and Display (keys + virtual pad). Hover/press with the mouse; keys walking Rows; selection visible while scrolling.
- LOOK: scroll bar on short and long tab at 1280x800 and 1920x1080; Row states stills; clip.
- Game copies made before this batch do not get the background or Permanent scroll bar if their Rows/menu are unpacked copies.

## Surprises
- On Display, Right from Back used to jump diagonally into the first Row. Now it stays (no button on Back's line). Up still reaches the Rows.
- Pressed shows only for mouse/touch press; keyboard/pad Submit has no press flash.
- `BaseTabButtons.prefab` tab buttons each have a missing script (found while listing, not touched).

## Decided without you
- Row background is not a Selectable: a second Selectable per Row would become its own arrow/D-pad stop. It uses Unity's `ColorBlock` fields so it styles like a Button.
- Back's fix is an opt-in marker, not a global rule, so Rally's spatial menus keep their behaviour.

## Repo state
- Committed by path. Left uncommitted (not mine): Minimal Game.unity, 06 PROMPT-checker.md, RUN-LOG.tsv, ticket 17 md, WORKFLOW-INBOX.md, older stray .meta files.
- GmStrangerTest clone has these files copied in (uncommitted, for testing), plus an unsaved temp scene open.
