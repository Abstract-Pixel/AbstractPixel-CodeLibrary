# ResolutionSetting

<!-- layout new -->

Resolution lists the screen sizes the monitor supports and sets the one the player picks.

<!-- type-header AbstractPixel.Settings.ResolutionSetting -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/DisplaySettings/ResolutionSetting.cs" "Select the script" -->

## When you use it

Add it for PC games. Some of what it does only shows in a build, not in the Editor.

## Main parts

- `SelectedOption`: the chosen Unity `Resolution`.
- `OptionDisplayNames`: the text each dropdown entry shows.

## Example

```csharp
using AbstractPixel.Settings;
using UnityEngine;

public static class ResolutionReader
{
    public static Resolution Chosen()
    {
        return SettingsActions.Get<ResolutionSetting>().SelectedOption;
    }
}
```

## Related

- [ScreenModeSetting](ScreenModeSetting.md)
- [Value Setting bases](ValueSettings.md)

<!-- members AbstractPixel.Settings.ResolutionSetting -->
