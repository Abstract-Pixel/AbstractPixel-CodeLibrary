using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AbstractPixel.Settings
{
    [Serializable]
    [SettingSubheading("Anti-aliasing")]
    public class SoftwareAntiAliasingSetting : OptionsSetting<SoftwareAntiAliasingOptionData>
    {
        // Null until the Setting first applies, so cameras are left alone before Settings are Loaded.
        private SoftwareAntiAliasingOptionData? appliedOption;

        public SoftwareAntiAliasingSetting()
        {
            GenerateDefaultOptions();
        }

        private void GenerateDefaultOptions()
        {
            OptionDisplayNames = new string[]
            {
                "Disabled",
                "FXAA",
                "SMAA (Low)",
                "SMAA (Medium)",
                "SMAA (High)",
                "TAA (Low)",
                "TAA (Medium)",
                "TAA (High)"
            };

            DefaultValue = 0; // Default to "Disabled"

            // TAA ignores Quality; its sharpening grows with the level instead.
            OptionValues = new SoftwareAntiAliasingOptionData[]
            {
                Option(AntialiasingMode.None, AntialiasingQuality.Low, 0.0f),
                Option(AntialiasingMode.FastApproximateAntialiasing, AntialiasingQuality.Low, 0.0f),
                Option(AntialiasingMode.SubpixelMorphologicalAntiAliasing, AntialiasingQuality.Low, 0.0f),
                Option(AntialiasingMode.SubpixelMorphologicalAntiAliasing, AntialiasingQuality.Medium, 0.0f),
                Option(AntialiasingMode.SubpixelMorphologicalAntiAliasing, AntialiasingQuality.High, 0.0f),
                Option(AntialiasingMode.TemporalAntiAliasing, AntialiasingQuality.Low, 0.25f),
                Option(AntialiasingMode.TemporalAntiAliasing, AntialiasingQuality.Medium, 0.60f),
                Option(AntialiasingMode.TemporalAntiAliasing, AntialiasingQuality.High, 1.0f)
            };
        }

        private static SoftwareAntiAliasingOptionData Option(AntialiasingMode mode, AntialiasingQuality quality, float taaSharpening)
        {
            return new SoftwareAntiAliasingOptionData
            {
                Mode = mode,
                Quality = quality,
                TaaSharpening = taaSharpening
            };
        }

        protected override void OnInitialize()
        {
            // Every camera gets the choice as it renders, so scenes and camera prefabs need no setup.
            RenderPipelineManager.beginCameraRendering += HandleCameraRendering;
        }

        public override void Deconstruct()
        {
            RenderPipelineManager.beginCameraRendering -= HandleCameraRendering;
            base.Deconstruct();
        }

        protected override void Apply()
        {
            if (OptionValues == null || CurrentValue < 0 || CurrentValue >= OptionValues.Length)
            {
                return;
            }
            appliedOption = OptionValues[CurrentValue];
        }

        private void HandleCameraRendering(ScriptableRenderContext context, Camera renderingCamera)
        {
            // Scene view and preview cameras, and cameras outside Play mode, are the developer's: never change them.
            if (appliedOption.HasValue == false || Application.isPlaying == false || renderingCamera.cameraType != CameraType.Game)
            {
                return;
            }
            ApplyAntiAliasingToCamera(renderingCamera, appliedOption.Value);
        }

        private void ApplyAntiAliasingToCamera(Camera cameraInstance, SoftwareAntiAliasingOptionData option)
        {
            if (cameraInstance.TryGetComponent(out UniversalAdditionalCameraData cameraData))
            {
                // 1. Set the AA Mode and SMAA Quality
                cameraData.antialiasing = option.Mode;
                cameraData.antialiasingQuality = option.Quality;
                if(option.Mode is not AntialiasingMode.TemporalAntiAliasing)
                {
                    return;
                }
                // 2. Set the TAA Contrast Adaptive Sharpening (CAS)
                // Note: taaSettings is a 'ref struct' property in modern URP, so modifying it here directly modifies the camera!
                cameraData.taaSettings.contrastAdaptiveSharpening = option.TaaSharpening;
            }
        }

    }
}