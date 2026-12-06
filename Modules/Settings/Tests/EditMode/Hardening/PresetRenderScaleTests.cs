using System;
using System.Collections.Generic;
using System.Reflection;
using AbstractPixel.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AbstractPixel.Settings.Tests
{
    // The Upscaler Quality row owns Render Scale, so a saved Graphics Preset must still read as itself after the
    // Upscaler wrote its own scale (for example Balanced 0.58) over the tier's Render Scale mapping.
    [Serializable]
    public class PresetRenderScaleTests
    {
        private SettingsRegistry registry;
        private GraphicsPresetSetting preset;
        private int qualityLevelBefore;
        private float urpScaleBefore;

        [SetUp]
        public void SetUp()
        {
            qualityLevelBefore = QualitySettings.GetQualityLevel();
            UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            urpScaleBefore = urpAsset == null ? 1.0f : urpAsset.renderScale;

            SettingsStartup.Stop();
            preset = new GraphicsPresetSetting();
            SetTiers(Tier("Low", false, 0.5f), Tier("Medium", true, 0.75f), Tier("High", true, 1.0f), CustomTier());

            registry = ScriptableObject.CreateInstance<SettingsRegistry>();
            SettingsCategoryGroup group = new SettingsCategoryGroup();
            group.Category = SettingCategory.Graphics;
            group.Settings.Add(preset);
            group.Settings.Add(new RenderScaleSetting());
            group.Settings.Add(new UpscalerQualitySetting());
            group.Settings.Add(new TestToggleSetting());
            registry.AllSettingsList.Add(group);
            SettingsStartup.StartWith(new SettingsManager(registry, () => { }));
            SettingsStartup.Current.FinishLoadingWithDefaults();
        }

        [TearDown]
        public void TearDown()
        {
            SettingsStartup.Stop();
            UnityEngine.Object.DestroyImmediate(registry);
            QualitySettings.SetQualityLevel(qualityLevelBefore, true);
            UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (urpAsset != null)
            {
                urpAsset.renderScale = urpScaleBefore;
            }
        }

        [Test]
        public void UpscalerScaleKeepsPreset()
        {
            SettingsActions.Set<GraphicsPresetSetting>(1);

            SettingsActions.Set<RenderScaleSetting>(0.58f);

            Assert.AreEqual("Medium", preset.OptionDisplayNames[preset.CurrentValue]);
        }

        private static QualityPresetTier Tier(string name, bool toggle, float renderScale)
        {
            List<SettingOverrideMapping> mappings = new List<SettingOverrideMapping>();
            mappings.Add(Mapping(typeof(TestToggleSetting), toggle, 0.0f));
            mappings.Add(Mapping(typeof(RenderScaleSetting), false, renderScale));
            return new QualityPresetTier { TierName = name, Mappings = mappings };
        }

        private static SettingOverrideMapping Mapping(Type settingType, bool boolValue, float floatValue)
        {
            PolymorphicType<ISettingBackend> target = new PolymorphicType<ISettingBackend>();
            JsonUtility.FromJsonOverwrite("{\"selectedClassAssemblyQualifiedName\":\"" + settingType.AssemblyQualifiedName + "\"}", target);
            return new SettingOverrideMapping { TargetSettingType = target, BoolValue = boolValue, FloatValue = floatValue };
        }

        private static QualityPresetTier CustomTier()
        {
            return new QualityPresetTier { TierName = "Custom", Mappings = new List<SettingOverrideMapping>() };
        }

        private void SetTiers(params QualityPresetTier[] tiers)
        {
            PropertyInfo values = typeof(OptionsSetting<QualityPresetTier>).GetProperty("OptionValues");
            values.SetValue(preset, tiers);
            FieldInfo custom = typeof(GraphicsPresetSetting).GetField("customTierIndex", BindingFlags.NonPublic | BindingFlags.Instance);
            custom.SetValue(preset, tiers.Length - 1);
        }
    }
}
