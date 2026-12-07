# RenderScaleSetting

<!-- layout new -->

Render scale sets how big the 3D picture is drawn compared to the screen, as a slider. Below 1 is faster and softer.

<!-- type-header AbstractPixel.Settings.RenderScaleSetting -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GraphicsSetting/RenderScaleSetting.cs" "Select the script" -->

## When you use it

Add it when you want a simple speed slider.

## Main parts

- `CurrentValue`: the scale, for example 0.75.
- `MinValue / MaxValue`: the slider's range.

## Example

```csharp
using AbstractPixel.Settings;

public static class RenderScaleReader
{
    public static float Scale()
    {
        return SettingsActions.Get<RenderScaleSetting>().CurrentValue;
    }
}
```

## Related

- [UpscalerSetting](UpscalerSetting.md)
- [Value Setting bases](ValueSettings.md)

<!-- members AbstractPixel.Settings.RenderScaleSetting -->
