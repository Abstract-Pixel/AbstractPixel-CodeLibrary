using AbstractPixel.Settings;
using UnityEngine;

public class HudScaleApplier : SettingApplier<HudScaleSetting>
{
    protected override void Apply(HudScaleSetting setting)
    {
        transform.localScale = Vector3.one * setting.CurrentValue;
    }
}
