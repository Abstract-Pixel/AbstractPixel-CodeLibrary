using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AbstractPixel.Settings
{
    [Serializable]
    [SettingSubheading("Upscaling")]
    public class RenderScaleSetting : FloatSliderSetting
    {
        private const float FULL_SIZE = 1.0f;

        public RenderScaleSetting()
        {
            ConfigureSliderLimits();
        }

        private void ConfigureSliderLimits()
        {
            MinValue = 0.1f;
            MaxValue = 1.5f;
            DefaultValue = 1.0f;
            DisplayMinValue = 10.0f;
            DisplayMaxValue = 150.0f;
        }

        protected override void Apply()
        {
            WriteRenderScale(CurrentValue);
        }

        // Unavailable (for example while the Upscaler is Off): render at full size, but keep the player's value for later.
        protected override void OnAvailabilityChanged(bool isNowAvailable)
        {
            WriteRenderScale(isNowAvailable ? CurrentValue : FULL_SIZE);
        }

        private static void WriteRenderScale(float renderScale)
        {
            UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (urpAsset != null)
            {
                urpAsset.renderScale = renderScale;
            }
        }

    }
}