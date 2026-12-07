// The code example of the API page SettingsRegistry.md, copied here so it must compile (SettingsApiCoverageTests checks they match).
using AbstractPixel.Settings;
using UnityEngine;

namespace AbstractPixel.Settings.Tests.ApiExamples
{
    public class RegistryReport : MonoBehaviour
    {
        [SerializeField] private SettingsRegistry registry;

        private void Start()
        {
            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                Debug.Log(group.Category + ": " + group.GroupName);
            }
        }
    }
}
