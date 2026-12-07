# Appliers <!-- level 1 -->

<!-- layout new -->

An [Applier](term:applier) puts a Setting onto a scene object that the Setting cannot reach by itself. It follows exactly one kind of Setting.

## The ones that come with the library

- **FOV Setting Applier:** on the camera. It sets the field of view.
- **Terrain Setting Applier:** on each terrain. It sets the terrain quality.
- Camera sensitivity Appliers: on Cinemachine cameras that look around.

You can add them by hand, or let the Editor do it: see [Settings Page and Settings setup](settings-page.md#scenes-what-the-settings-need).

## Make your own Applier

You write only `Apply`. The Applier waits for Loaded, applies once, and applies again on every change.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Samples/01 Settings Menu/Scripts/HudScaleApplier.cs" "Select HudScaleApplier.cs" -->

```csharp
using AbstractPixel.Settings;
using UnityEngine;

public class HudScaleApplier : SettingApplier<HudScaleSetting>
{
    protected override void Apply(HudScaleSetting setting)
    {
        transform.localScale = Vector3.one * setting.CurrentValue;
    }
}
```

The Setting it follows is a normal slider Setting.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Samples/01 Settings Menu/Scripts/HudScaleSetting.cs" "Select HudScaleSetting.cs" -->

```csharp
using AbstractPixel.Settings;

public class HudScaleSetting : FloatSliderSetting
{
    public HudScaleSetting()
    {
        Metadata = new SettingMetadata { DisplayName = "HUD size", Description = "Size of the HUD." };
        MinValue = 0.5f;
        MaxValue = 1.5f;
        DefaultValue = 1f;
    }
}
```

Add the Applier to the object. Add `HudScaleSetting` to the Registry first, as in [Make your own Setting](make-your-own-setting.md#add-it-to-the-registry).
