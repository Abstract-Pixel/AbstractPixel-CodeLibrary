# BrightnessSetting

<!-- layout new -->

Brightness adds a Brightness Offset to each level's own exposure, through the Settings Volume. A dark level stays darker than a bright one.

<!-- type-header AbstractPixel.Settings.BrightnessSetting -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/DisplaySettings/BrightnessSetting.cs" "Select the script" -->

## When you use it

Add it to any game with 3D lighting. It needs nothing in your scenes.

## Main parts

- `CurrentValue`: the Brightness Offset, from -2 to 2. The Default is 0.

## Example

```csharp
using AbstractPixel.Settings;

public static class BrightnessReset
{
    public static void Reset()
    {
        SettingsActions.Set<BrightnessSetting>(0f);
    }
}
```

## Related

- [Settings Volume](SettingsVolume.md)
- [Picture Settings guide](../guide/picture-settings.md#brightness)

<!-- members AbstractPixel.Settings.BrightnessSetting -->
