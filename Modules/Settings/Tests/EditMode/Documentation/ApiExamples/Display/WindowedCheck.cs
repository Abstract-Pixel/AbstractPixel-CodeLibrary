// The code example of the API page ScreenModeSetting.md, copied here so it must compile (SettingsApiCoverageTests checks they match).
using AbstractPixel.Settings;
using UnityEngine;

namespace AbstractPixel.Settings.Tests.ApiExamples
{
    public static class WindowedCheck
    {
        public static bool IsWindowed()
        {
            return SettingsActions.Get<ScreenModeSetting>().SelectedOption == FullScreenMode.Windowed;
        }
    }
}
