# Changed event

<!-- layout new -->

<!-- type-header AbstractPixel.Settings.SettingsActions -->

Lives on `SettingsActions.AnySettingChanged` (any Setting) and `BaseSetting<T>.OnValueChanged` (one Setting).

The Changed event tells you a Setting got a new value. There are two: one for each Setting, and one for any Setting.

## When you use it

Use the event of one Setting when you care about one value. Use the any-Setting event for things like a "not saved yet" mark.

## Main parts

- `BaseSetting.OnValueChanged`: one Setting. It gives the new value.
- `SettingsActions.AnySettingChanged`: every Setting. It gives the Setting that changed.
- `SettingsActions.OnSettingsLoaded`: once, when all saved values are back. Prefer `WhenLoaded`, which also works if you subscribe late.

## Example

```csharp
using AbstractPixel.Settings;
using UnityEngine;

public class ChangeLogger : MonoBehaviour
{
    private void OnEnable()
    {
        SettingsActions.AnySettingChanged += LogChange;
    }

    private void OnDisable()
    {
        SettingsActions.AnySettingChanged -= LogChange;
    }

    private void LogChange(ISettingBackend _setting)
    {
        Debug.Log(_setting.GetType().Name + " changed");
    }
}
```

## Related

- [SettingsActions](SettingsActions.md)
- [BaseSetting](BaseSetting.md)
