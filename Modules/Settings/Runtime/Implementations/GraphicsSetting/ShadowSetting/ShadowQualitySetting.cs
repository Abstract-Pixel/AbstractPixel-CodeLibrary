using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AbstractPixel.Settings
{
    [Serializable]
    [SettingSubheading("Quality")]
    public class ShadowQualitySetting : OptionsSetting<ShadowOptionData>
    {
        public ShadowQualitySetting()
        {
            GenerateDefaultOptions();
        }

        private void GenerateDefaultOptions()
        {
            OptionDisplayNames = new string[] { "Low", "Medium", "High", "Ultra" };
            DefaultValue = 1; // Default to "Medium"

            // Ultra is last, so option numbers saved before it still match.
            OptionValues = new ShadowOptionData[]
            {
                Option(maxDistance: 30f, cascades: 1, resolution: 512),
                Option(maxDistance: 75f, cascades: 2, resolution: 1024),
                Option(maxDistance: 150f, cascades: 4, resolution: 2048),
                Option(maxDistance: 250f, cascades: 4, resolution: 4096)
            };
        }

        private static ShadowOptionData Option(float maxDistance, int cascades, int resolution)
        {
            return new ShadowOptionData
            {
                MaxShadowDistance = maxDistance,
                ShadowCascadeCount = cascades,
                ShadowDepthBias = 1.0f,
                ShadowNormalBias = 1.0f,
                MainLightShadowResolution = resolution,
                AdditionalLightShadowAtlasResolution = resolution
            };
        }

        protected override void Apply()
        {
            if (OptionValues == null || CurrentValue < 0 || CurrentValue >= OptionValues.Length)
            {
                return;
            }

            ShadowOptionData selectedOption = OptionValues[CurrentValue];

            UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

            if (urpAsset != null)
            {
                // Direct property assignments — No Reflection!
                urpAsset.shadowDistance = selectedOption.MaxShadowDistance;
                urpAsset.shadowCascadeCount = selectedOption.ShadowCascadeCount;
                urpAsset.shadowDepthBias = selectedOption.ShadowDepthBias;
                urpAsset.shadowNormalBias = selectedOption.ShadowNormalBias;
                urpAsset.mainLightShadowmapResolution = selectedOption.MainLightShadowResolution;
                urpAsset.additionalLightsShadowmapResolution = selectedOption.AdditionalLightShadowAtlasResolution;
            }
        }

    }
}