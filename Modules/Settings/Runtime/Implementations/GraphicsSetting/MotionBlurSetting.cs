using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace AbstractPixel.Settings
{
    [Serializable]
#pragma warning disable UAC1002 // Left as is on purpose: marking BaseSetting<T> Serializable could change what is stored in settings assets and prefabs
    [SettingSubheading("Effects")]
    public class MotionBlurSetting : FloatSliderSetting
#pragma warning restore UAC1002
    {
        [Header("Motion Blur Quality Thresholds")]
        [Tooltip("Values below or equal to this threshold will set Motion Blur to Low Quality.")]
        [SerializeField]
        private float lowQualityMaxThreshold = 0.3f;

        [Tooltip("Values below or equal to this threshold (and above Low) will set Motion Blur to Medium Quality. Values above this will set High Quality.")]
        [SerializeField]
        private float mediumQualityMaxThreshold = 0.6f;

        [Header("Motion Blur Clamp Limits")]
        [Tooltip("Maximum velocity clamp applied when evaluated at Low Quality (in fraction of screen width).")]
        [SerializeField]
        private float lowQualityClampValue = DEFAULT_LOW_CLAMP_VALUE;

        [Tooltip("Maximum velocity clamp applied when evaluated at Medium Quality (in fraction of screen width).")]
        [SerializeField]
        private float mediumQualityClampValue = DEFAULT_MEDIUM_CLAMP_VALUE;

        [Tooltip("Maximum velocity clamp applied when evaluated at High Quality (in fraction of screen width).")]
        [SerializeField]
        private float highQualityClampValue = DEFAULT_HIGH_CLAMP_VALUE;

        private const float DISABLE_EPSILON_THRESHOLD = 0.001f;
        private const float DEFAULT_MOTION_BLUR_INTENSITY = 0.0f;
        private const float DEFAULT_LOW_CLAMP_VALUE = 0.02f;
        private const float DEFAULT_MEDIUM_CLAMP_VALUE = 0.05f;
        private const float DEFAULT_HIGH_CLAMP_VALUE = 0.10f;

        public MotionBlurSetting()
        {
            ConfigureSliderLimits();
        }

        private void ConfigureSliderLimits()
        {
            MinValue = 0.0f;
            MaxValue = 1.0f;
            DisplayMinValue = 0.0f;
            DisplayMaxValue = 100.0f;
            DefaultValue = DEFAULT_MOTION_BLUR_INTENSITY;
        }

        protected override void Apply()
        {
            ApplyToMotionBlur(SettingsVolume.MotionBlur);
        }

        private void ApplyToMotionBlur(MotionBlur _motionBlurComponent)
        {
            if (_motionBlurComponent == null)
            {
                return;
            }

            // Off is an explicit intensity of 0 in the always-active Settings Volume, so it also hides a level's own blur.
            if (CurrentValue <= DISABLE_EPSILON_THRESHOLD)
            {
                _motionBlurComponent.intensity.overrideState = true;
                _motionBlurComponent.intensity.value = 0.0f;
                _motionBlurComponent.clamp.overrideState = true;
                _motionBlurComponent.clamp.value = 0.0f;
                return;
            }

            _motionBlurComponent.intensity.overrideState = true;
            _motionBlurComponent.intensity.value = CurrentValue;

            _motionBlurComponent.quality.overrideState = true;
            _motionBlurComponent.clamp.overrideState = true;

            if (CurrentValue <= lowQualityMaxThreshold)
            {
                _motionBlurComponent.quality.value = MotionBlurQuality.Low;
                _motionBlurComponent.clamp.value = lowQualityClampValue;
            }
            else if (CurrentValue <= mediumQualityMaxThreshold)
            {
                _motionBlurComponent.quality.value = MotionBlurQuality.Medium;
                _motionBlurComponent.clamp.value = mediumQualityClampValue;
            }
            else
            {
                _motionBlurComponent.quality.value = MotionBlurQuality.High;
                _motionBlurComponent.clamp.value = highQualityClampValue;
            }
        }

    }
}