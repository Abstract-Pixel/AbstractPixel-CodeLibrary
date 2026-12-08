using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AbstractPixel.Settings
{
    [Serializable]
    [SettingSubheading("Anti-aliasing")]
    public class HardwareAntiAliasingSetting : OptionsSetting<int>
    {
        private const int DISABLED_OPTION_VALUE = 1;
        public HardwareAntiAliasingSetting()
        {
            GenerateOptions();
        }

        private void GenerateOptions()
        {
            OptionValues = new int[] { 1, 2, 4, 8 };
            OptionDisplayNames = new string[] { "Disabled", "2x", "4x", "8x" };
            DefaultValue = 0;
        }

        protected override void Apply()
        {
            if (OptionValues == null || CurrentValue < 0 || CurrentValue >= OptionValues.Length)
            {
                return;
            }

            UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

            if (urpAsset != null)
            {
                urpAsset.msaaSampleCount = OptionValues[CurrentValue];
            }
        }

        // Unavailable (for example while a temporal upscaler runs): MSAA goes off, but the player's choice stays,
        // so it comes back once the rule allows it again.
        protected override void OnAvailabilityChanged(bool _isNowActive)
        {
            if (_isNowActive)
            {
                Apply();
                return;
            }

            UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (urpAsset != null)
            {
                urpAsset.msaaSampleCount = DISABLED_OPTION_VALUE;
            }
        }
    }
}