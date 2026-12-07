# Resolution, Display Mode and Monitor <!-- level 1 -->

<!-- layout new -->

Three Settings for the game's window: its size, fullscreen or windowed, and which monitor it is on.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/DisplaySettings/ResolutionSetting.cs" "Select ResolutionSetting.cs" -->
<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/DisplaySettings/ScreenModeSetting.cs" "Select ScreenModeSetting.cs" -->
<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/DisplaySettings/DisplayOutputSetting.cs" "Select DisplayOutputSetting.cs" -->

## Use it when, leave it out when

- **Use it when** your game is for PC. Keep Resolution and Display Mode in almost every PC game.
- **Leave Monitor out when** you want a simpler menu: most players have one screen.

## Resolution

- Options: every size the monitor offers (`Screen.resolutions`), each size once, largest first, shown as `1920 x 1080`.
- Default: 1920 x 1080 when the monitor offers it, else the largest.
- It calls `Screen.SetResolution` and keeps the current display mode.
- The save holds the size as text, so it still reads back right on another monitor. A size the monitor doesn't offer falls back to the Default.

## Display Mode

- Options: Exclusive Fullscreen, Borderless Window, Windowed. It sets `Screen.fullScreenMode`.
- Default: Exclusive Fullscreen.

## Monitor

- Options: Display 1, Display 2… one per monitor. It moves the window with `Screen.MoveMainWindowTo`.
- Monitors are read on desktop platforms only.

## First launch

With no save yet, none of the three applies its Default. The game starts in the size, mode and monitor Unity chose, so it doesn't flash or jump. The first change the player makes is saved.

## Scene setup

None.

## Rules

None.

## What it needs

A desktop platform. These change nothing in the Editor's Game view.

## Steam Deck

The Steam Deck's screen is 1280 x 800. Test your menu there with Resolution at that size.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<ResolutionSetting>` or `SettingsRegistryEditing.Add<ScreenModeSetting>` or `SettingsRegistryEditing.Add<DisplayOutputSetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [ResolutionSetting](../api/ResolutionSetting.md)
- [ScreenModeSetting](../api/ScreenModeSetting.md)
- [Settings catalog](catalog.md)
