# SettingApplier

<!-- layout new -->

An Applier is a component that puts one Setting's value onto its own object. It waits for Loaded, applies once, then applies again on every change.

<!-- type-header AbstractPixel.Settings.SettingApplier`1 -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/SettingAppliers/SettingApplier.cs" "Select the script" -->

## When you use it

When a Setting changes something in a scene (a camera, a HUD) instead of something global. You only write `Apply`.

## Main parts

- `Apply(setting)`: your code: put the value onto this object.
- `OnEnable / OnDisable`: bind and unbind. Call the base first if you override them.

## Example

```csharp
using AbstractPixel.Settings;
using UnityEngine;

public class CameraFovApplier : SettingApplier<FOVSetting>
{
    [SerializeField] private Camera targetCamera;

    protected override void Apply(FOVSetting setting)
    {
        targetCamera.fieldOfView = setting.CurrentValue;
    }
}
```

## Related

- [Value Setting bases](ValueSettings.md)
- [Appliers guide](../guide/appliers.md)

<!-- members AbstractPixel.Settings.SettingApplier`1 -->
