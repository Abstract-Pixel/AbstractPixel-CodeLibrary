# BaseSetting

<!-- layout new -->

The base of every Setting. It holds the current value and the Default, knows if the Setting is Enabled and Available, and raises the Changed event.

<!-- type-header AbstractPixel.Settings.BaseSetting`1 -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/BackEnd/BaseSetting.cs" "Select the script" -->

## When you use it

You read it through `SettingsActions.Get<T>()`. You never inherit it directly: pick a value base such as `BoolSetting` or `FloatSliderSetting`.

## Main parts

- `CurrentValue`: the value the player chose (the Default until Loaded).
- `DefaultValue`: the value Reset to Defaults goes back to.
- `OnValueChanged`: the Changed event of this one Setting. It gives the new value.
- `IsEnabled / IsAvailable`: Enabled is your tick on the Settings Page. Available is decided by Dependency Rules while the game runs.
- `AvailabilityChanged`: raised when a Dependency Rule makes the Setting Available or not.
- `Metadata`: the name and description the Row shows.

## Example

```csharp
using AbstractPixel.Settings;
using UnityEngine;

public class FovListener : MonoBehaviour
{
    private void OnEnable()
    {
        SettingsActions.Get<FOVSetting>().OnValueChanged += ShowFov;
    }

    private void OnDisable()
    {
        SettingsActions.Get<FOVSetting>().OnValueChanged -= ShowFov;
    }

    private void ShowFov(float _fieldOfView)
    {
        Debug.Log("Field of view is now " + _fieldOfView);
    }
}
```

## Related

- [Value Setting bases](ValueSettings.md)
- [Changed event](Changed.md)
- [Dependency Rules](DependencyRules.md)

<!-- members AbstractPixel.Settings.BaseSetting`1 -->

<!-- members AbstractPixel.Settings.ISettingBackend -->

<!-- members AbstractPixel.Settings.SettingMetadata -->
