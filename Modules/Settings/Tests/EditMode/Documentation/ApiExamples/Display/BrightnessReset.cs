// The code example of the API page BrightnessSetting.md, copied here so it must compile (SettingsApiCoverageTests checks they match).
using AbstractPixel.Settings;

namespace AbstractPixel.Settings.Tests.ApiExamples
{
    public static class BrightnessReset
    {
        public static void Reset()
        {
            SettingsActions.Set<BrightnessSetting>(0f);
        }
    }
}
