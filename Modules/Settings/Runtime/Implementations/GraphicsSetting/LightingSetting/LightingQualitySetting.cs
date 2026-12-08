using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AbstractPixel.Settings
{
    [Serializable]
    [SettingSubheading("Quality")]
    public class LightingQualitySetting : OptionsSetting<LightingOptionData>
    {
        public LightingQualitySetting()
        {
            GenerateDefaultOptions();
        }

        private void GenerateDefaultOptions()
        {
            OptionDisplayNames = new string[] { "Low", "Medium", "High", "Ultra" };
            DefaultValue = 1; // Default to "Medium"

            OptionValues = new LightingOptionData[]
            {
                new LightingOptionData { MaxAdditionalLightsPerObject = 2 }, // Low
                new LightingOptionData { MaxAdditionalLightsPerObject = 4 }, // Medium
                new LightingOptionData { MaxAdditionalLightsPerObject = 6 }, // High
                new LightingOptionData { MaxAdditionalLightsPerObject = 8 }  // Ultra: 8 is URP's most per object
            };
        }

        protected override void Apply()
        {
            if (OptionValues == null || CurrentValue < 0 || CurrentValue >= OptionValues.Length)
            {
                return;
            }

            LightingOptionData selectedOption = OptionValues[CurrentValue];

            UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

            if (urpAsset != null)
            {
                urpAsset.maxAdditionalLightsCount = selectedOption.MaxAdditionalLightsPerObject;

            }
        }

    }
}