# 01 Settings Menu

The plain settings menu, opened with a button and closed with Escape or gamepad B, with no game management. The scene
has a camera with a **FOV Setting Applier**. The scripts hold a Setting of your own and its Applier.

## Run it

1. Open `Scenes/Settings Menu.unity`.
2. Your project needs a Registry in Player Settings > Preloaded Assets (**Tools > External Project Tools > Settings >
   Set Up Settings**) and the Save System set up. See the [Settings README](../../README.md).
3. Press Play, click **Settings**, change the Field of view slider, then press Escape.

You should see the menu open, the camera's field of view change as you move the slider, and the menu close with Escape.
The focus returns to the **Settings** button.

## What is in it

- `Scripts/CloseSettingsOnCancel.cs`: closes the menu and puts the focus back on the button. Page:
  [Menu without game management](../../Editor/Documentation/Pages/guide/menu-without-game-management.md).
- `Scripts/RunTimerSetting.cs` and `Scripts/MyVSyncSetting.cs`: Settings of your own. Page:
  [Make your own Setting](../../Editor/Documentation/Pages/guide/make-your-own-setting.md).
- `Scripts/HudScaleSetting.cs` and `Scripts/HudScaleApplier.cs`: a Setting and its Applier. Page:
  [Appliers](../../Editor/Documentation/Pages/guide/appliers.md).
- `Scripts/DailyApiExample.cs`: the five daily calls. Page: [Daily API](../../Editor/Documentation/Pages/guide/daily-api.md).

The scripts live in an Editor-only assembly, so they never go into a build.
