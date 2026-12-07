// The code example of the API page GraphicsPresetSetting.md, copied here so it must compile (SettingsApiCoverageTests checks they match).
using AbstractPixel.Settings;

namespace AbstractPixel.Settings.Tests.ApiExamples
{
    public static class PresetLabel
    {
        public static string CurrentPresetName()
        {
            GraphicsPresetSetting preset = SettingsActions.Get<GraphicsPresetSetting>();
            return preset.SelectedOption.TierName;
        }
    }
}
