// The code example of the API page UIScaleSetting.md, copied here so it must compile (SettingsApiCoverageTests checks they match).
using AbstractPixel.Settings;

namespace AbstractPixel.Settings.Tests.ApiExamples
{
    public static class UiScaleReader
    {
        public static float Scale()
        {
            return SettingsActions.Get<UIScaleSetting>().CurrentValue;
        }
    }
}
