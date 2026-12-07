# ScreenModeSetting (display mode)

<!-- layout new -->

Display mode: full screen, borderless window or window, as a dropdown.

<!-- type-header AbstractPixel.Settings.ScreenModeSetting -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/DisplaySettings/ScreenModeSetting.cs" "Select the script" -->

## When you use it

Add it next to Resolution for PC games. Display modes only really change in a build, not in the Editor.

## Main parts

- `SelectedOption`: the chosen Unity `FullScreenMode`.

## Example

```csharp
using AbstractPixel.Settings;
using UnityEngine;

public static class WindowedCheck
{
    public static bool IsWindowed()
    {
        return SettingsActions.Get<ScreenModeSetting>().SelectedOption == FullScreenMode.Windowed;
    }
}
```

## Related

- [ResolutionSetting](ResolutionSetting.md)

<!-- members AbstractPixel.Settings.ScreenModeSetting -->
