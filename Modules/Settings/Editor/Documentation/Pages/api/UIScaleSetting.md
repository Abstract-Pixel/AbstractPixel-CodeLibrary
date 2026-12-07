# UIScaleSetting

<!-- layout new -->

UI scale makes every Canvas bigger or smaller, as a slider. Put `IgnoreUIScale` on a Canvas that must keep its size.

<!-- type-header AbstractPixel.Settings.UIScaleSetting -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/DisplaySettings/UIScale/UIScaleSetting.cs" "Select the script" -->

## When you use it

Add it for players on big TVs or small handheld screens.

## Main parts

- `CurrentValue`: the scale. 1 is the size you designed.
- `IgnoreUIScale`: a component that keeps its Canvas out of UI scale.

## Example

```csharp
using AbstractPixel.Settings;

public static class UiScaleReader
{
    public static float Scale()
    {
        return SettingsActions.Get<UIScaleSetting>().CurrentValue;
    }
}
```

## Related

- [Value Setting bases](ValueSettings.md)

<!-- members AbstractPixel.Settings.UIScaleSetting -->

<!-- members AbstractPixel.Settings.IgnoreUIScale -->
