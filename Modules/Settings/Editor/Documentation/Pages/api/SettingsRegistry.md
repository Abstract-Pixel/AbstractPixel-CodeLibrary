# SettingsRegistry

<!-- layout new -->

The asset that lists your game's Settings, grouped by Category. The Settings Manager reads it at startup and makes one live Setting for each entry.

<!-- type-header AbstractPixel.Settings.SettingsRegistry -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Core/SettingsRegistry.cs" "Select the script" -->

## When you use it

You edit it on the Settings Page. Game code almost never touches it: use `SettingsActions` instead.

## Main parts

- `AllSettingsList`: the Category groups, each with its Settings, in menu order.
- `SettingsCategoryGroup`: one Category: its name, its `SettingCategory` and its Settings.
- `SettingCategory`: the tab a Setting sits on: Display, Graphics, Audio, Gameplay or Controls.

## Example

```csharp
using AbstractPixel.Settings;
using UnityEngine;

public class RegistryReport : MonoBehaviour
{
    [SerializeField] private SettingsRegistry registry;

    private void Start()
    {
        foreach (SettingsCategoryGroup group in registry.AllSettingsList)
        {
            Debug.Log(group.Category + ": " + group.GroupName);
        }
    }
}
```

## Related

- [Settings Page](SettingsPage.md)
- [SettingsRegistryEditing](SettingsRegistryEditing.md)
- [Settings Page guide](../guide/settings-page.md)

<!-- members AbstractPixel.Settings.SettingsRegistry -->

<!-- members AbstractPixel.Settings.SettingsCategoryGroup -->

<!-- members AbstractPixel.Settings.SettingCategory -->
