# Brightness <!-- level 1 -->

<!-- layout new -->

A slider that makes every level lighter or darker, keeping each level's own look.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/DisplaySettings/BrightnessSetting.cs" "Select BrightnessSetting.cs" -->

## What the player sees and what it changes

A slider from -2 to 2. It is a [Brightness Offset](term:brightness-offset): it is added to the exposure each level was made with, in the [Settings Volume](term:settings-volume).

- Local Volumes (a dark tunnel, a cave) get the same offset added to their own exposure.
- Volumes your game fades in and out while playing are followed every frame.

## Use it when, leave it out when

- **Use it when** your game is 3D with dark areas. Players on bright rooms or dim screens need it.
- **Leave it out when** your game doesn't use post-processing, because the offset needs a Volume to work.

## Default and options

From -2 to 2 exposure steps. Default 0 (the level as designed).

## Scene setup

None.

## Rules

None.

## What it needs

URP with post-processing on for the cameras.

## Steam Deck

Nothing special.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<BrightnessSetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [Picture Settings: Brightness](../guide/picture-settings.md#brightness)
- [BrightnessSetting](../api/BrightnessSetting.md)
- [Settings catalog](catalog.md)
