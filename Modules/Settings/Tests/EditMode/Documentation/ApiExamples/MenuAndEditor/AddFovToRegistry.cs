// The code example of the API page SettingsRegistryEditing.md, copied here so it must compile (SettingsApiCoverageTests checks they match).
using AbstractPixel.Settings;
using AbstractPixel.Settings.Editor;
using UnityEngine;

namespace AbstractPixel.Settings.Tests.ApiExamples
{
    public static class AddFovToRegistry
    {
        public static void Run(SettingsRegistry _registry)
        {
            bool added = SettingsRegistryEditing.Add<FOVSetting>(_registry, SettingCategory.Gameplay);
            Debug.Log(added ? "Added" : "Not added");
        }
    }
}
