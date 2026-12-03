using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AbstractPixel.Settings
{
    [Serializable]
#pragma warning disable UAC1002 // Left as is on purpose: marking BaseSetting<T> Serializable could change what is stored in settings assets and prefabs
    public class BrightnessSetting : FloatSliderSetting
#pragma warning restore UAC1002
    {
        private List<VolumeProfile> registeredProfiles = new List<VolumeProfile>();
        private List<ColorAdjustments> colorAdjustmentsList = new List<ColorAdjustments>();
        private List<float> baseExposureValuesList = new List<float>();

        // The value is a Post Exposure offset in EV, added to what each profile was authored with.
        public BrightnessSetting()
        {
            MinValue = -2.0f;
            MaxValue = 2.0f;
            DisplayMinValue = -2.0f;
            DisplayMaxValue = 2.0f;
            DefaultValue = 0.0f;
        }

        public void RegisterProfile(VolumeProfile _profile)
        {
            if (_profile == null || registeredProfiles.Contains(_profile) == true)
            {
                return;
            }

            PruneDestroyedReferences();

            if (_profile.TryGet(out ColorAdjustments _colorAdjustmentComponent) == true)
            {
                float initialAuthoredExposure = _colorAdjustmentComponent.postExposure.value;

                registeredProfiles.Add(_profile);
                colorAdjustmentsList.Add(_colorAdjustmentComponent);
                baseExposureValuesList.Add(initialAuthoredExposure);

                ApplyExposureToComponent(_colorAdjustmentComponent, initialAuthoredExposure);
            }
        }

        public void UnRegisterProfile(VolumeProfile _profile)
        {
            if (_profile == null || registeredProfiles.Contains(_profile) == false)
            {
                return;
            }

            int profileIndex = registeredProfiles.IndexOf(_profile);

            if (profileIndex >= 0)
            {
                if (profileIndex < colorAdjustmentsList.Count && colorAdjustmentsList[profileIndex] != null && profileIndex < baseExposureValuesList.Count)
                {
                    colorAdjustmentsList[profileIndex].postExposure.value = baseExposureValuesList[profileIndex];
                }

                registeredProfiles.RemoveAt(profileIndex);

                if (profileIndex < colorAdjustmentsList.Count)
                {
                    colorAdjustmentsList.RemoveAt(profileIndex);
                }

                if (profileIndex < baseExposureValuesList.Count)
                {
                    baseExposureValuesList.RemoveAt(profileIndex);
                }
            }

            PruneDestroyedReferences();
        }

        protected override void Apply()
        {
            for (int i = colorAdjustmentsList.Count - 1; i >= 0; i--)
            {
                ColorAdjustments colorAdjustmentComponent = colorAdjustmentsList[i];

                if (colorAdjustmentComponent == null)
                {
                    colorAdjustmentsList.RemoveAt(i);

                    if (i < registeredProfiles.Count)
                    {
                        registeredProfiles.RemoveAt(i);
                    }

                    if (i < baseExposureValuesList.Count)
                    {
                        baseExposureValuesList.RemoveAt(i);
                    }

                    continue;
                }

                float baseExposure = baseExposureValuesList[i];
                ApplyExposureToComponent(colorAdjustmentComponent, baseExposure);
            }
        }

        private void ApplyExposureToComponent(ColorAdjustments _colorAdjustmentComponent, float _baseExposure)
        {
            if (_colorAdjustmentComponent == null)
            {
                return;
            }

            _colorAdjustmentComponent.active = true;
            _colorAdjustmentComponent.postExposure.overrideState = true;
            _colorAdjustmentComponent.postExposure.value = _baseExposure + CurrentValue;
        }

        private void PruneDestroyedReferences()
        {
            for (int i = colorAdjustmentsList.Count - 1; i >= 0; i--)
            {
                if (colorAdjustmentsList[i] == null)
                {
                    colorAdjustmentsList.RemoveAt(i);

                    if (i < registeredProfiles.Count)
                    {
                        registeredProfiles.RemoveAt(i);
                    }

                    if (i < baseExposureValuesList.Count)
                    {
                        baseExposureValuesList.RemoveAt(i);
                    }
                }
            }
        }

    }
}