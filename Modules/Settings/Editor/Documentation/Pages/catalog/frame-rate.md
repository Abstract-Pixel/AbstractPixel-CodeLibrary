# Frame Rate Limit and VSync <!-- level 1 -->

<!-- layout new -->

Two Settings for how often the game draws a frame.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/DisplaySettings/FrameRateLimitSetting.cs" "Select FrameRateLimitSetting.cs" -->
<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/DisplaySettings/VSyncSetting.cs" "Select VSyncSetting.cs" -->

## Use it when, leave it out when

- **Use them when** your game is for PC. Players with fast screens want a higher limit, and players with tearing want VSync.
- **Leave Frame Rate Limit out when** your game must always run at one fixed rate.

## Frame Rate Limit

- Options: 20, 30, 40, 60, 90, 120, 240 FPS and Unlimited. It sets `Application.targetFrameRate`.
- Default: 60 FPS.

## VSync

- Options: Off, Every V Blank, Every Second V Blank, Every Third V Blank. It sets `QualitySettings.vSyncCount` (0 to 3).
- Default: Off.

## How they work together

> [!NOTE]
> While VSync is on, Unity ignores the Frame Rate Limit on desktop platforms: the screen's refresh rate decides.

Each Unity quality level also has its own VSync Count. Picking a [Graphics Preset](graphics-preset.md) changes the quality level, so keep VSync Count the same in every quality level (Project Settings > Quality).

## Scene setup

None.

## Rules

None.

## What it needs

Nothing beyond the package.

## Steam Deck

40 FPS matches the Steam Deck's 40 Hz mode and saves battery.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<FrameRateLimitSetting>` or `SettingsRegistryEditing.Add<VSyncSetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [Settings catalog](catalog.md)
