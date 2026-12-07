// The code example of the API page Changed.md, copied here so it must compile (SettingsApiCoverageTests checks they match).
using AbstractPixel.Settings;
using UnityEngine;

namespace AbstractPixel.Settings.Tests.ApiExamples
{
    public class ChangeLogger : MonoBehaviour
    {
        private void OnEnable()
        {
            SettingsActions.AnySettingChanged += LogChange;
        }

        private void OnDisable()
        {
            SettingsActions.AnySettingChanged -= LogChange;
        }

        private void LogChange(ISettingBackend _setting)
        {
            Debug.Log(_setting.GetType().Name + " changed");
        }
    }
}
