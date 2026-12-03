using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AbstractPixel.Settings
{
    [Serializable]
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

            OptionValues = new SoftwareAntiAliasingOptionData[]
            {
                // Index 0: Disabled
                new SoftwareAntiAliasingOptionData
                {
                    Mode = AntialiasingMode.None,
                    Quality = AntialiasingQuality.Low,
                    TaaSharpening = 0.0f
                },
                // Index 1: FXAA
                new SoftwareAntiAliasingOptionData
                {
                    Mode = AntialiasingMode.FastApproximateAntialiasing,
                    Quality = AntialiasingQuality.Low,
                    TaaSharpening = 0.0f
                },
                // Index 2: SMAA (Low)
                new SoftwareAntiAliasingOptionData
                {
                    Mode = AntialiasingMode.SubpixelMorphologicalAntiAliasing,
                    Quality = AntialiasingQuality.Low,
                    TaaSharpening = 0.0f
                },
                // Index 3: SMAA (Medium)
                new SoftwareAntiAliasingOptionData
                {
                    Mode = AntialiasingMode.SubpixelMorphologicalAntiAliasing,
                    Quality = AntialiasingQuality.Medium,
                    TaaSharpening = 0.0f
                },
                // Index 4: SMAA (High)
                new SoftwareAntiAliasingOptionData
                {
                    Mode = AntialiasingMode.SubpixelMorphologicalAntiAliasing,
                    Quality = AntialiasingQuality.High,
                    TaaSharpening = 0.0f
                },
                // Index 5: TAA (Low)
                new SoftwareAntiAliasingOptionData
                {
                    Mode = AntialiasingMode.TemporalAntiAliasing,
                    Quality = AntialiasingQuality.Low, // Ignored by TAA
                    TaaSharpening = 0.25f
                },
                // Index 6: TAA (Medium)
                new SoftwareAntiAliasingOptionData
                {
                    Mode = AntialiasingMode.TemporalAntiAliasing,
                    Quality = AntialiasingQuality.Medium, // Ignored by TAA
                    TaaSharpening = 0.60f
                },
                // Index 7: TAA (High)
                new SoftwareAntiAliasingOptionData
                {
                    Mode = AntialiasingMode.TemporalAntiAliasing,
                    Quality = AntialiasingQuality.High, // Ignored by TAA
                    TaaSharpening = 1.0f
                }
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