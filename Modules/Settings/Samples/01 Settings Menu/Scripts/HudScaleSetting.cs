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
