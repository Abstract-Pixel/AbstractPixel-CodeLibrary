# Make your own Setting <!-- level 1 -->

<!-- layout new -->

A Setting is a class with a name, a Default and a kind of value. Write the class, add it to the Registry, then fill its Row.

## Make a Setting

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Samples/01 Settings Menu/Scripts/RunTimerSetting.cs" "Select RunTimerSetting.cs" -->

```csharp
using AbstractPixel.Settings;

[System.Serializable]
public class RunTimerSetting : BoolSetting
{
    public RunTimerSetting()
    {
        Metadata = new SettingMetadata { DisplayName = "Run timer", Description = "Show the timer while you play." };
        DefaultValue = true;
    }
}
```

Keep the `[System.Serializable]` line: without it Unity cannot store the Setting, and **+ Add Setting** says so in the Console. A Setting that only your code reads needs no more. The [Default](term:default) is the value before the player changes anything.

Base classes:

- `BoolSetting`: a toggle.
- `FloatSliderSetting` and `IntSliderSetting`: a slider. Set `MinValue` and `MaxValue`.
- `OptionsSetting<TOption>`: a dropdown. Call `SetOptions` with the values and the texts.

## Change something in Unity

A Setting that changes Unity overrides `Apply()`. To [apply](term:apply) means to make the game use the value now.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Samples/01 Settings Menu/Scripts/MyVSyncSetting.cs" "Select MyVSyncSetting.cs" -->

```csharp
using AbstractPixel.Settings;
using UnityEngine;

[System.Serializable]
public class MyVSyncSetting : OptionsSetting<int>
{
    public MyVSyncSetting()
    {
        Metadata = new SettingMetadata { DisplayName = "VSync", Description = "Wait for the screen." };
        SetOptions(new int[] { 0, 1 }, new string[] { "Off", "On" });
        DefaultValue = 0;
    }

    protected override void Apply()
    {
        QualitySettings.vSyncCount = SelectedOption;
    }
}
```

Other hooks, all optional: `ApplyInstantly()` for a saved value (the same as `Apply` by default), `OnLoaded()` and `OnAvailabilityChanged(bool)`.

## Add it to the Registry

1. Open **Project Settings > Abstract Pixel > Settings**.
2. Press **Add Setting**. A plain pop-up list opens: click an entry, or use the arrow keys and Enter.
3. Pick your class and a Category, then press **Fill Rows** on that tab.

From an Editor script or a test, do the same with `SettingsRegistryEditing.Add<RunTimerSetting>(registry, SettingCategory.Gameplay);` in the namespace `AbstractPixel.Settings.Editor`. It records Undo and returns false, with a Console message, if nothing was added.

## Renaming a Setting

The [Save Key](term:save-key) is the class name. If you rename the class, add `[SettingSaveKey("OldName")]` so old saves still load.
