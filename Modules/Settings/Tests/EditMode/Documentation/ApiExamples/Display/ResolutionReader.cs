// The code example of the API page ResolutionSetting.md, copied here so it must compile (SettingsApiCoverageTests checks they match).
using AbstractPixel.Settings;
using UnityEngine;

namespace AbstractPixel.Settings.Tests.ApiExamples
{
    public static class ResolutionReader
    {
        public static Resolution Chosen()
        {
            return SettingsActions.Get<ResolutionSetting>().SelectedOption;
        }
    }
}
