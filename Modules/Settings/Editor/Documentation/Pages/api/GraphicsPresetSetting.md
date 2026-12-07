# GraphicsPresetSetting

<!-- layout new -->

The Preset: one dropdown (for example Low, Medium, High, Ultra, Custom) that sets several graphics Settings at once and picks the Unity quality level.

<!-- type-header AbstractPixel.Settings.GraphicsPresetSetting -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GraphicsSetting/GraphicsPresetSetting/GraphicsPresetSetting.cs" "Select the script" -->

## When you use it

Add it when the game has more than one graphics Setting. You fill the Preset table on the Settings Page. Game code rarely calls it.

## Main parts

- `CurrentValue`: the position in the Preset table, not a Unity quality level.
- `SelectedOption`: the chosen `QualityPresetTier`: its name, Unity quality level and the values it sets.
- **Custom**: the last entry. It changes nothing. It shows when the player changed a graphics Setting by hand.

## Example

```csharp
using AbstractPixel.Settings;

public static class PresetLabel
{
    public static string CurrentPresetName()
    {
        GraphicsPresetSetting preset = SettingsActions.Get<GraphicsPresetSetting>();
        return preset.SelectedOption.TierName;
    }
}
```

## Related

- [Picture Settings guide](../guide/picture-settings.md#graphics-preset)
- [UpscalerSetting](UpscalerSetting.md)
- [Saving](Saving.md)

<!-- members AbstractPixel.Settings.GraphicsPresetSetting -->

<!-- members AbstractPixel.Settings.QualityPresetTier -->

<!-- members AbstractPixel.Settings.SettingOverrideMapping -->
