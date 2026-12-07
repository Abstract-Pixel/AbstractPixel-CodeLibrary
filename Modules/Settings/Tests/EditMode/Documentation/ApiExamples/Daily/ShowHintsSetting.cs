// The code example of the API page ValueSettings.md, copied here so it must compile (SettingsApiCoverageTests checks they match).
using AbstractPixel.Settings;
using UnityEngine;

namespace AbstractPixel.Settings.Tests.ApiExamples
{
    public class ShowHintsSetting : BoolSetting
    {
        public ShowHintsSetting()
        {
            Metadata = new SettingMetadata { DisplayName = "Hints", Description = "Show button hints." };
            DefaultValue = true;
        }

        protected override void Apply()
        {
            Debug.Log("Hints are now " + CurrentValue);
        }
    }
}
