using AbstractPixel.Settings;

public class RunTimerSetting : BoolSetting
{
    public RunTimerSetting()
    {
        Metadata = new SettingMetadata { DisplayName = "Run timer", Description = "Show the timer while you play." };
        DefaultValue = true;
    }
}
