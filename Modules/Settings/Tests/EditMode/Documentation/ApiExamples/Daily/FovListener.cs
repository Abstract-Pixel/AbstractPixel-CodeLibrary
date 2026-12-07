// The code example of the API page BaseSetting.md, copied here so it must compile (SettingsApiCoverageTests checks they match).
using AbstractPixel.Settings;
using UnityEngine;

namespace AbstractPixel.Settings.Tests.ApiExamples
{
    public class FovListener : MonoBehaviour
    {
        private void OnEnable()
        {
            SettingsActions.Get<FOVSetting>().OnValueChanged += ShowFov;
        }

        private void OnDisable()
        {
            SettingsActions.Get<FOVSetting>().OnValueChanged -= ShowFov;
        }

        private void ShowFov(float _fieldOfView)
        {
            Debug.Log("Field of view is now " + _fieldOfView);
        }
    }
}
