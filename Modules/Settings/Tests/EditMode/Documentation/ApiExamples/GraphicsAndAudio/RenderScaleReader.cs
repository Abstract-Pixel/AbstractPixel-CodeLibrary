// The code example of the API page RenderScaleSetting.md, copied here so it must compile (SettingsApiCoverageTests checks they match).
using AbstractPixel.Settings;

namespace AbstractPixel.Settings.Tests.ApiExamples
{
    public static class RenderScaleReader
    {
        public static float Scale()
        {
            return SettingsActions.Get<RenderScaleSetting>().CurrentValue;
        }
    }
}
