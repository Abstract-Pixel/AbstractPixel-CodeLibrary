# FPS Counter <!-- level 1 -->

<!-- layout new -->

A dropdown that shows how many frames per second the game runs at, in a screen corner.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/DisplaySettings/FpsCounter/FpsCounterSetting.cs" "Select FpsCounterSetting.cs" -->

## What the player sees and what it changes

Off, FPS, or FPS and frame time. The counter is drawn on its own overlay and counts real frames over the last half second.

## Use it when, leave it out when

- **Use it when** your game is for PC players who like to check performance. It also helps you while testing.
- **Leave it out when** you want the smallest menu. The Steam overlay has its own counter.

## Default and options

Default: Off. On the Setting in the Registry you choose the corner (default upper right) and the text size (default 28 pixels at 1080p).

## Scene setup

None.

## Rules

None.

## What it needs

Nothing beyond the package.

## Steam Deck

The Steam Deck's performance overlay does the same, so this is optional there.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<FpsCounterSetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [FpsCounterSetting](../api/FpsCounterSetting.md)
- [Settings catalog](catalog.md)
