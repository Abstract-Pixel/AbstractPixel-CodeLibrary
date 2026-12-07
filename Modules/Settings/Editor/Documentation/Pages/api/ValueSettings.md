# Value Setting bases

<!-- layout new -->

The value bases you inherit to make your own Setting. Each one picks the value type and the Row it gets: a toggle, a slider or a dropdown.

<!-- type-header AbstractPixel.Settings.BoolSetting -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/BackEnd/DataTypes/BoolSetting.cs" "Select the script" -->

## When you use it

When the game needs a Setting the library does not ship. Pick the base by the control you want in the menu.

## Main parts

- `BoolSetting`: on or off. Gets a toggle Row.
- `FloatSliderSetting`: a number between `MinValue` and `MaxValue`. Gets a slider Row.
- `IntSliderSetting`: a whole number between `MinValue` and `MaxValue`. Gets a slider Row.
- `OptionsSetting<TOption>`: one choice from a list. Gets a dropdown Row. Fill it with `SetOptions`, read `SelectedOption`.
- `Apply()`: override it to change something in Unity when the value changes.

## Example

```csharp
using AbstractPixel.Settings;
using UnityEngine;

public class ShowHintsSetting : BoolSetting
{
    public ShowHintsSetting()
    {
        Metadata = new SettingMetadata { DisplayName = "Hints", Description = "Show button hints." };
        DefaultValue = true;
    }

    protected override void Apply()
    {
        Debug.Log("Hints are now " + CurrentValue);
    }
}
```

## Related

- [BaseSetting](BaseSetting.md)
- [SettingApplier](SettingApplier.md)
- [Make your own Setting guide](../guide/make-your-own-setting.md)

<!-- members AbstractPixel.Settings.BoolSetting -->

<!-- members AbstractPixel.Settings.FloatSliderSetting -->

<!-- members AbstractPixel.Settings.IntSliderSetting -->

<!-- members AbstractPixel.Settings.OptionsSetting`1 -->

<!-- members AbstractPixel.Settings.IOptionsSetting -->
