// The code example of the API page AudioVolumeSetting.md, copied here so it must compile (SettingsApiCoverageTests checks they match).
using AbstractPixel.Settings;

namespace AbstractPixel.Settings.Tests.ApiExamples
{
    public static class MusicFader
    {
        public static void HalfMusic()
        {
            SettingsActions.Set<MusicVolumeSetting>(0.5f);
        }
    }
}
