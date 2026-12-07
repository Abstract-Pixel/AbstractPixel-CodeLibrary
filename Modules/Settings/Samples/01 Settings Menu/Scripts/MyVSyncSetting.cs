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
