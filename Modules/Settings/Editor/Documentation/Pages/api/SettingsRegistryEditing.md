# SettingsRegistryEditing

<!-- layout new -->

Adds a Setting to a Registry from Editor code, with Undo, the same way the Settings Page's add button does.

<!-- type-header AbstractPixel.Settings.Editor.SettingsRegistryEditing -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Editor/SettingsPage/List/Add/SettingsRegistryEditing.cs" "Select the script" -->

## When you use it

In your own Editor tools or setup scripts. It is Editor-only, so it is not in a build.

## Main parts

- `Add<TSetting>(registry, category)`: adds the Setting to that Category. Returns false if it was not added.
- `Add(registry, type, category)`: the same, with the type as a value.

## Example

```csharp
using AbstractPixel.Settings;
using AbstractPixel.Settings.Editor;
using UnityEngine;

public static class AddFovToRegistry
{
    public static void Run(SettingsRegistry _registry)
    {
        bool added = SettingsRegistryEditing.Add<FOVSetting>(_registry, SettingCategory.Gameplay);
        Debug.Log(added ? "Added" : "Not added");
    }
}
```

## Related

- [Settings Page](SettingsPage.md)
- [SettingsRegistry](SettingsRegistry.md)

<!-- members AbstractPixel.Settings.Editor.SettingsRegistryEditing -->
