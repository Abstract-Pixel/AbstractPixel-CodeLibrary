# SettingsVolume

<!-- layout new -->

The Settings Volume: one hidden global post-processing Volume the Settings Manager makes at startup. Picture Settings write only into it, so your Volume assets never change.

> [!NOTE]
> Internal: read this to understand how Settings work. Game code does not call it.

<!-- type-header AbstractPixel.Settings.SettingsVolume -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/PictureVolume/SettingsVolume.cs" "Select the script" -->

## When you use it

Read this to understand how Brightness and motion blur reach every scene.

## Main parts

- **Brightness Offset**: added on top of each level's own exposure, also inside local Volumes.

## Related

- [BrightnessSetting](BrightnessSetting.md)
- [Picture Settings guide](../guide/picture-settings.md#settings-volume)

<!-- members AbstractPixel.Settings.SettingsVolume -->
