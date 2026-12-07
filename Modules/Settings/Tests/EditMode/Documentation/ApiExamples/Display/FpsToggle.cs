// The code example of the API page FpsCounterSetting.md, copied here so it must compile (SettingsApiCoverageTests checks they match).
using AbstractPixel.Settings;

namespace AbstractPixel.Settings.Tests.ApiExamples
{
    public static class FpsToggle
    {
        public static void ShowFps()
        {
            SettingsActions.Set<FpsCounterSetting>((int)FpsCounterMode.FramesPerSecond);
        }
    }
}
