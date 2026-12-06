# 17 controller navigation handoff

## Result
Not closed. Builder batches 1 to 8 are in the library. The real-input checks (keys, mouse, virtual pad in Play) were never completed, because Windows Security windows blocked input in the checker's session. Checker A passed only the look parts. Ticket 13 carries the open items below.

## What you can do now
- Keyboard and virtual gamepad can walk the Settings menu: tabs, Rows, sliders, dropdowns and the Back button.
- Arrow keys and the stick start a selection. Opening a menu selects its first item.
- Left and Right on tab buttons wrap around the tab bar. Down from Back goes to the shown tab's button.
- Shoulder buttons and keys 1 and 2 switch tabs when a game sets no actions of its own.
- The scroll bar stays visible.
- Each Row has a hover and selected band.
- Gameplay tab splits mouse and controller settings under "Mouse" and "Controller" headers.
- Fix navigation on a prefab file opens it in Prefab Mode and adds the navigation part. The developer saves it.

## Surprises
- Fix navigation on a prefab file no longer saves the file. Saving through the tool renumbered prefab IDs in Unity 7, so the developer must press Save.
- Fill Rows now adds the "Mouse" and "Controller" headers and a toggler to each menu it fills. Running Fill Rows again repairs menus made earlier.
- Reset to Defaults is black at 40% now, not white. This was a readability fix.
- Camera Shake only shows where the Settings Registry lists it. The Lab Registry does not.

## Verification
- Batch 8 builder checks: Lab (Unity 7) compiles clean. Core 23/23, Settings 181/181 EditMode and PlayMode 10/10 (last count in the notes), lint 0 errors.
- Checker A (batches 1 and 2 only): row 1 UNVERIFIED (blocked), row 2 UNVERIFIED (blocked), row 3 PASS (scroll bar on short tabs), row 4 PARTIAL (look only), row 5 NOT DONE.
- Counts for batches 3 to 8: no formal checker run. Batch 8 has a builder-side Play walk with the virtual stick only.
- No checker B run.
- Rows still needing a check: UNVERIFIED 3, PARTIAL 1, NOT DONE 1 (from checker A), plus NEEDS BUILD for the Rally player build of batches 6 to 8.

## What changed
- Library code in `Modules/Settings`: tab controller, auto-select, navigation (split into AutoSpatialNavigation parts), Fill Rows, device toggler, Row prefabs, menu prefabs, tests.
- Library tests added: AutoSelectScreenTests, PrefabMode tests, DeviceRowTests, ClosestRow_ByHeight, shoulder default tests, and others.
- Settings tests assembly now allows Unity.InputSystem.
- Developer effect: Fix navigation on a prefab asks the developer to save.

## Repo and editor state
- Library repo: branch `main`, HEAD `397c69b9` at the time this was written. Batch 8 commit `0bf557f1`.
- Other uncommitted paths in the library repo belong to other tickets, not this one: `Modules/GameManagement/Samples/01 Minimal Game/Scenes/Minimal Game.unity`, `Modules/Settings/AgentContext/Sessions/06-upscaler-fps-reset/PROMPT-checker.md`, `Modules/Settings/AgentContext/Wayfinder/ORCH-STATE.md`, and several C2 SaveSystem `.meta` files. Leave them.
- Rally's library clone holds Core and Settings files copied in and not committed. The save v1 clone cannot take main until these are cleared.
- Rally MainMenu `StartSettingsState` is switched off, uncommitted.
- GmStrangerTest's Settings copy was refreshed from the library. Its old copy is in `ActiveProjects/GmStrangerTest-17-backup/`.

## Decided without you
- Fix navigation on a prefab file uses Prefab Mode, not a direct save (see Surprises).
- The hover and selected band uses white at 14% alpha. It is hard to see over bright sky, so the owner may want a stronger colour.

## Not done / not verified
- Real-input walk of rows 1, 2 and 4 (mouse, keys, virtual pad). Reason: Windows Security windows blocked input in the checker's session and Unity dropped events while not focused. Steps: close the Security windows, open `Assets/Checker17/MenuUnderCanvas.unity` in GmStrangerTest, Play, check `Application.isFocused` after a click, then walk the rows. Carried to ticket 13.
- Row 5 owner clip. Steps: re-record after the real-input walk, with a long tab (add Rows in the scene copy so the scroll bar handle moves). Carried to ticket 13.
- Pressed Row state by mouse: not seen.
- Narrow width still captures for prefab fixes: not captured.
- Player build of the batch 6 to 8 fixes: NEEDS BUILD, not done. Carried to ticket 13.
- Checker B code review: not done.
- Virtual D-pad drops presses in the test harness (about half). The virtual left stick works every time. Carried to ticket 13.
- Real OS keys never reached the game (virtual input only). Carried to ticket 13.
- Rally's MainMenu `StartSettingsState` is switched off and uncommitted. Carried to ticket 13.

## Traps found
- Saving a prefab through `SaveAsPrefabAsset` in Unity 7 renumbers IDs and breaks Row slots. Edit prefab text or use Prefab Mode.
- Unity drops all keys and clicks when the Editor is not focused, with the project's background setting. Real input needs the Game view in front.
- Test driver: use the virtual stick for up and down, not the D-pad buttons.
- GmStrangerTest's RollABall shows a placeholder Settings screen, not the Settings menu. Use the test scene.
- Rally's SettingsMenu prefab appears twice (MainMenu.unity and GameManagment.prefab). See ticket 17d.

## Next session
- Ticket 13 (per TICKETS.md). First: close the Windows Security windows (`Get-Process PickerHost`), then run the real-input walk above.
- Do not redo batch 8 code. Its tests pass.
- Half set up: GmStrangerTest is on the test scene and its Settings copy is the refreshed one.
