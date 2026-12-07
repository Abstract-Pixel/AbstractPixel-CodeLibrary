# UpscalerSetting

<!-- layout new -->

The Upscaler Setting picks the URP upscaler: Off, or for example STP or FSR, by Unity version. The Upscaler Quality Setting picks how much the picture is scaled.

<!-- type-header AbstractPixel.Settings.UpscalerSetting -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GraphicsSetting/Upscaler/UpscalerSetting.cs" "Select the script" -->

## When you use it

Add both when the game wants a speed-for-sharpness choice. Upscaler Quality is only Available while an upscaler is on.

## Main parts

- `IsUpscaling`: true when any upscaler is chosen.
- `IsTemporalSelected`: true when the chosen upscaler uses earlier frames.
- `UseBestForCard()`: picks the best upscaler for the player's graphics card.
- `UpscalerQualitySetting`: how much the chosen upscaler scales.

## Example

```csharp
using AbstractPixel.Settings;

public static class UpscalerCheck
{
    public static bool IsUpscalerOff()
    {
        return !SettingsActions.Get<UpscalerSetting>().IsUpscaling;
    }
}
```

## Related

- [Upscaler guide](../guide/upscaler.md)
- [RenderScaleSetting](RenderScaleSetting.md)
- [Dependency Rules](DependencyRules.md)

<!-- members AbstractPixel.Settings.UpscalerSetting -->

<!-- members AbstractPixel.Settings.UpscalerQualitySetting -->
