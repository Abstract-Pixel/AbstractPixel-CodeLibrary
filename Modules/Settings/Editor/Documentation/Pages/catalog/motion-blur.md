# Motion Blur <!-- level 1 -->

<!-- layout new -->

A slider for how much the picture blurs when the camera moves fast. 0% turns blur off everywhere.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GraphicsSetting/MotionBlurSetting.cs" "Select MotionBlurSetting.cs" -->

## What the player sees and what it changes

A slider from 0% to 100%. It sets motion blur in the [Settings Volume](term:settings-volume), which sits above every Volume in your levels.

- 0% is an explicit "off", so it also hides blur a level has in its own Volume.
- Up to 30% uses Low blur quality, up to 60% Medium, above that High. Change these limits in the Registry.

## Use it when, leave it out when

- **Use it when** your game is 3D with a fast camera (racing, action). Some players get motion sick from blur and need to turn it off.
- **Leave it out when** your game is 2D or has a slow camera.

## Default and options

Stored from 0 to 1. Default 0 (off).

## Scene setup

None.

## Rules

None.

## What it needs

URP.

## Steam Deck

Blur costs little, but many Steam Deck players turn it off.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<MotionBlurSetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [Picture Settings](../guide/picture-settings.md)
- [SettingsVolume](../api/SettingsVolume.md)
- [Settings catalog](catalog.md)
