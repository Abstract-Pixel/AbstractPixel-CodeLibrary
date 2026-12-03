using System.Reflection;
using AbstractPixel.Settings;
using UnityEngine;
public static class S04AaProbe
{
    public static string Run()
    {
        SoftwareAntiAliasingSetting s = SettingsActions.Get<SoftwareAntiAliasingSetting>();
        object applied = typeof(SoftwareAntiAliasingSetting).GetField("appliedOption", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(s);
        HardwareAntiAliasingSetting h = SettingsActions.Get<HardwareAntiAliasingSetting>();
        return $"sw value={s.CurrentValue} avail={s.IsAvailable} enabled={s.IsEnabled} applied={(applied == null ? "null" : ((SoftwareAntiAliasingOptionData)applied).Mode.ToString())} | hw value={h.CurrentValue}";
    }
}
