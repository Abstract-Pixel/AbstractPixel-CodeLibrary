using System;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Native, Quality, Balanced, Performance, Ultra Performance or Custom. Picking a mode moves the Render Scale
    /// Setting to that mode's scale; moving Render Scale by hand shows the mode that matches it, or Custom.
    /// Give it the Upscaler On dependency rule so it is greyed out while the Upscaler is Off.
    /// </summary>
    [Serializable]
#pragma warning disable UAC1002 // Left as is on purpose: marking BaseSetting<T> Serializable could change what is stored in settings assets and prefabs
    [SettingSubheading("Upscaling")]
    public class UpscalerQualitySetting : OptionsSetting<int>
#pragma warning restore UAC1002
    {
        public UpscalerQualitySetting()
        {
            int[] modes = { 0, 1, 2, 3, 4, 5 };
            SetOptions(modes, UpscalerQualityModes.DISPLAY_NAMES);
            DefaultValue = UpscalerQualityModes.NATIVE;
        }

        protected override void OnInitialize()
        {
            SettingsActions.AnySettingChanged -= FollowRenderScale;
            SettingsActions.AnySettingChanged += FollowRenderScale;
            SettingsActions.WhenLoaded(ShowModeOfRenderScale);
        }

        protected override void Apply()
        {
            // Custom keeps whatever scale the player set by hand.
            if (CurrentValue == UpscalerQualityModes.CUSTOM)
            {
                return;
            }

            RenderScaleSetting renderScale = SettingsActions.Get<RenderScaleSetting>();
            float wantedScale = UpscalerQualityModes.RenderScaleOf(CurrentValue);
            if (renderScale != null && UpscalerQualityModes.ModeFor(renderScale.CurrentValue) != CurrentValue)
            {
                SettingsActions.Set<RenderScaleSetting>(wantedScale);
            }
        }

        public override void Deconstruct()
        {
            SettingsActions.AnySettingChanged -= FollowRenderScale;
            base.Deconstruct();
        }

        private void FollowRenderScale(ISettingBackend changedSetting)
        {
            if (changedSetting is RenderScaleSetting)
            {
                ShowModeOfRenderScale();
            }
        }

        // Render Scale is the saved truth; this row only names it.
        private void ShowModeOfRenderScale()
        {
            RenderScaleSetting renderScale = SettingsActions.Get<RenderScaleSetting>();
            if (renderScale == null)
            {
                return;
            }

            int matchingMode = UpscalerQualityModes.ModeFor(renderScale.CurrentValue);
            if (matchingMode != CurrentValue)
            {
                SettingsActions.Set<UpscalerQualitySetting>(matchingMode);
            }
        }
    }
}
