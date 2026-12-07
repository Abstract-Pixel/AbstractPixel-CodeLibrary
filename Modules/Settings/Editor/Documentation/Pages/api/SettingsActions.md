# SettingsActions

<!-- layout new -->

The one door game code uses to read, write, reset and listen to Settings. Every call finds the Setting by its class in the Registry.

<!-- type-header AbstractPixel.Settings.SettingsActions -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Public API/SettingsActions.cs" "Select the script" -->

## When you use it

Any time game code needs a Setting's value, wants to change it, or wants to know when Settings are Loaded.

## Main parts

- `Get<TSetting>()`: gives the Setting, so you can read `CurrentValue` or listen to it.
- `Set<TSetting>(value)`: changes the value: it applies, updates Rows and saves about a second later.
- `ResetToDefaults()`: puts every Setting, or one Category, back to its Default.
- `WhenLoaded(callback)`: runs the callback once the saved values are back (at once if they already are).
- `AnySettingChanged`: the Changed event for every Setting. It gives you the Setting that changed.
- `HasLoaded / OnSettingsLoaded`: tell you whether, and when, Settings are Loaded.

## Example

```csharp
using AbstractPixel.Settings;
using UnityEngine;

public class MuteButton : MonoBehaviour
{
    public void Mute()
    {
        SettingsActions.Set<MasterVolumeSetting>(0f);
    }

    public void LogVolumeWhenReady()
    {
        SettingsActions.WhenLoaded(() => Debug.Log(SettingsActions.Get<MasterVolumeSetting>().CurrentValue));
    }
}
```

## Related

- [Changed event](Changed.md)
- [BaseSetting](BaseSetting.md)
- [Daily API guide](../guide/daily-api.md)

<!-- members AbstractPixel.Settings.SettingsActions -->
