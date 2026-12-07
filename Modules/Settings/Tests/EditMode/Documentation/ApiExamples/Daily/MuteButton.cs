// The code example of the API page SettingsActions.md, copied here so it must compile (SettingsApiCoverageTests checks they match).
using AbstractPixel.Settings;
using UnityEngine;

namespace AbstractPixel.Settings.Tests.ApiExamples
{
    public class MuteButton : MonoBehaviour
    {
        public void Mute()
        {
            SettingsActions.Set<MasterVolumeSetting>(0f);
        }

        public void LogVolumeWhenReady()
        {
            SettingsActions.WhenLoaded(() => Debug.Log(SettingsActions.Get<MasterVolumeSetting>().CurrentValue));
        }
    }
}
