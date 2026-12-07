// The code example of the API page UpscalerSetting.md, copied here so it must compile (SettingsApiCoverageTests checks they match).
using AbstractPixel.Settings;

namespace AbstractPixel.Settings.Tests.ApiExamples
{
    public static class UpscalerCheck
    {
        public static bool IsUpscalerOff()
        {
            return !SettingsActions.Get<UpscalerSetting>().IsUpscaling;
        }
    }
}
