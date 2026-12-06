# Batch 8 notes (ticket 17 fix batch)

Done, each with its check:
- B1 AutoSelectUIOnEnable keeps a selection only inside its own screen (root canvas); else first item. 4 tests (AutoSelectScreenTests). Also: a panel that opens behind a tab button the player just moved to no longer clears or steals the selection (found in the Lab Play walk: Right on Audio/Display/Gameplay tab buttons left nothing selected).
- B2 Fix navigation on a prefab file uses LoadPrefabContents / SaveAsPrefabAsset / UnloadPrefabContents. Log says Undo does not cover prefab files. 2 tests. NOT clicked by hand on a real prefab (only the tests).
- B3 card 3 skips destroyed prefab entries.
- A2-1 menu makes default Previous/Next tab actions (gamepad shoulders + keys 1/2) when none set; a game's own actions win. 3 tests. Lab Play: RightShoulder switched Display to Graphics with nothing wired.
- A2-2 Down from Back goes to the shown tab's button on every tab, never switches tab (Lab Play: Graphics, Display, Controls).
- A2-3 Left/Right on tab buttons stays on the tab bar and wraps tab buttons only (Lab Play: Display>Graphics>Audio>Gameplay>Controls>Display, Left back to Controls).
- A2-5 card 3 names the menu by its root. B4 README line added.
- Settings tests allowlist: Unity.InputSystem added for the Settings tests assembly (needed for the shoulder-default test).

Checks: Lab (Unity 7) compile clean, Core 23/23, Settings 173/173, lint 0 errors.
Not done: clip not re-recorded; Rally unchanged.

## Owner addendum (Gameplay tab)
- Rows: On/off row now 30 high like the slider rows, with a 24 px square checkbox; all four Row prefabs have 14 px left/right inner padding and centre their content vertically. Done by editing the prefab text, NOT by resaving through Unity: SaveAsPrefabAsset on these prefabs renumbered every internal ID and broke the Row slots in BaseSettingsMenu (found and reverted in this session).
- Two sensitivity pairs: real data (Mouse X/Y and Gamepad X/Y Settings in the Registry). The cause of "both show, no headers": DeviceFamilyVisibilityToggler exists only in Rally's hand-made menu prefab; Fill Rows never added it. Fixed in Fill Rows: IDeviceSpecificSetting (ForGamepad, DeviceHeader) on the camera sensitivity Settings; Fill Rows adds a "Mouse" / "Controller" header and a toggler per Row on the tab panel (it stays active, so it can bring a hidden Row back). Running Fill Rows again repairs menus made before. Live switch uses the existing OnDeviceFamilyChanged event.
- Tests: DeviceRowTests (7). Settings 180/180, lint 0.
- Stills: stills/gameplay-before.png, gameplay-after-mouse.png, gameplay-after-gamepad.png (virtual keyboard / virtual gamepad in Play).
- RISK for the controller: Fix navigation on a prefab FILE (B2) uses SaveAsPrefabAsset, which on Unity 7 alpha renumbered IDs of an existing prefab. A menu prefab fixed that way could lose references held by other assets. Needs a decision (text edit instead?).

## B2 changed (controller decision)
Fix navigation on a prefab file no longer saves the file. It opens the prefab in Prefab Mode, adds AutoSpatialNavigation to the menu with Undo and selects it; the log says "Opened in Prefab Mode: save the prefab to keep the fix." The developer saves the normal way.
Real click in the Lab (Look in prefabs, then Fix navigation on a temp menu prefab), then the stage saved: IDs did not change; the diff is the new component (3 lines in the component list plus its block) and a few RectTransform/scroll values the Prefab Mode layout recalculated. Temp prefab deleted. Tests: PrefabMode_AddsInStage, PrefabMode_WrongPath. Settings 180/180, lint 0.

## Gameplay tab follow-up
- Camera Shake: not in the Lab Registry (never was; CameraShakeSetting is only in GmStrangerTest's Settings Registry, where the owner's screenshot came from). So it is data, not a bug: Fill Rows adds a Row for every enabled Setting of the Registry it is given.
- Reset to Defaults: its Image was white at 15% alpha, unreadable over bright sky once the tab got shorter. Now black at 40% on the four Reset buttons of BaseSettingsMenu.prefab (text edit, IDs kept).
- Header indent: "Mouse"/"Controller" now has the same 14 px inset as the Row labels.
- If the selected Row is hidden by a device switch, the toggler selects the closest Row by height next frame (partner in the other pair). Test: ClosestRow_ByHeight. Settings 181/181, lint 0.
- Dropped presses in the filled menu were NOT the toggler: with the togglers switched off they continued. Cause is my driver: a virtual pad D-pad press (GamepadState with a DpadDown button) is dropped about half the time; the virtual left stick (stick:0,1) registers every time (Vertical>Horizontal>tab button>...>Back>tab button all moved). Walks and the clip use the stick for up/down.
