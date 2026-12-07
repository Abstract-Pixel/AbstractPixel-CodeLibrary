# Sample 01: Settings Menu <!-- level 1 -->

<!-- layout new -->

The plain settings menu, opened with a button and closed with Escape or gamepad B, with no game management. The scene has a camera with a **FOV Setting Applier**. The scripts hold a [Setting](term:setting) of your own and its [Applier](term:applier).

## Find it in <!-- level 1 -->

Open the scene, then use Select to find the camera in the Hierarchy.

<!-- locate "Packages/com.abstractpixel.library/Modules/Settings/Samples/01 Settings Menu/Scenes/Settings Menu.unity" "Main Camera" "FOVSettingApplier" -->

## Try it in Play mode <!-- level 1 -->

Your project needs a Registry in Player Settings > Preloaded Assets (**Tools > External Project Tools > Settings > Set Up Settings**) and the Save System set up.

1. Open `01 Settings Menu/Scenes/Settings Menu.unity` and press Play.
2. Click **Settings**, change the Field of view slider, then press Escape.

You should see: the menu opens, the camera's field of view changes as you move the slider, and the menu closes with Escape. The focus goes back to the **Settings** button.

## What is in it <!-- level 1 -->

- `Scripts/CloseSettingsOnCancel.cs`: closes the menu and puts the focus back on the button. Page: [Menu without game management](../guide/menu-without-game-management.md).
- `Scripts/RunTimerSetting.cs` and `Scripts/MyVSyncSetting.cs`: Settings of your own. Page: [Make your own Setting](../guide/make-your-own-setting.md).
- `Scripts/HudScaleSetting.cs` and `Scripts/HudScaleApplier.cs`: a Setting and its Applier. Page: [Appliers](../guide/appliers.md).
- `Scripts/DailyApiExample.cs`: the five daily calls. Page: [Daily API](../guide/daily-api.md).

The scripts live in an Editor-only assembly, so they never go into a build.
