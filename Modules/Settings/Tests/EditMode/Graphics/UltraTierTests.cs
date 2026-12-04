using System;
using System.Collections.Generic;
using System.Reflection;
using AbstractPixel.Core;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    [Serializable]
    public class UltraTierTests
    {
        [Test]
        public void UltraAtOrAboveHigh()
        {
            QualityPresetTier high = Tier("High",
                Mapping<ShadowQualitySetting>(1, 0f),
                Mapping<LightingQualitySetting>(2, 0f),
                Mapping<TerrainQualitySetting>(1, 0f),
                Mapping<TextureQualitySetting>(1, 0f),
                Mapping<HardwareAntiAliasingSetting>(1, 0f),
                Mapping<SoftwareAntiAliasingSetting>(2, 0f),
                Mapping<RenderScaleSetting>(0, 0.9f),
                Mapping<MotionBlurSetting>(1, 0f));

            QualityPresetTier ultra = UltraTier.From(high, 3);

            Assert.AreEqual("Ultra", ultra.TierName);
            Assert.AreEqual(3, ultra.UnityQualityIndex);
            Assert.AreEqual(UltraOptions.ULTRA_OPTION, IntFor<ShadowQualitySetting>(ultra), "Shadows Ultra");
            Assert.AreEqual(UltraOptions.ULTRA_OPTION, IntFor<LightingQualitySetting>(ultra), "Lighting Ultra");
            Assert.AreEqual(UltraOptions.ULTRA_OPTION, IntFor<TerrainQualitySetting>(ultra), "Terrain Ultra");
            Assert.AreEqual(0, IntFor<TextureQualitySetting>(ultra), "Textures Full");
            Assert.AreEqual(2, IntFor<HardwareAntiAliasingSetting>(ultra), "MSAA 4x");
            Assert.AreEqual(UltraTier.SMAA_HIGH, IntFor<SoftwareAntiAliasingSetting>(ultra), "SMAA High");
            Assert.AreEqual(1f, Find<RenderScaleSetting>(ultra).FloatValue, 0.0001f, "Render Scale native");
            Assert.AreEqual(1, IntFor<MotionBlurSetting>(ultra), "Motion Blur keeps High");
        }

        [Test]
        public void HigherHighValueKept()
        {
            QualityPresetTier high = Tier("High", Mapping<HardwareAntiAliasingSetting>(3, 0f), Mapping<RenderScaleSetting>(0, 1.1f));

            QualityPresetTier ultra = UltraTier.From(high, 3);

            Assert.AreEqual(3, IntFor<HardwareAntiAliasingSetting>(ultra));
            Assert.AreEqual(1.1f, Find<RenderScaleSetting>(ultra).FloatValue, 0.0001f);
        }

        [Test]
        public void UltraBeforeCustomOnce()
        {
            GraphicsPresetSetting preset = new GraphicsPresetSetting();
            SetTiers(preset, Tier("Low"), Tier("Medium"), Tier("High"), Tier("Custom"));

            Assert.IsTrue(GraphicsPresetUltra.Add(preset, 3));
            Assert.IsFalse(GraphicsPresetUltra.Add(preset, 3), "a second Ultra");

            CollectionAssert.AreEqual(new[] { "Low", "Medium", "High", "Ultra", "Custom" }, preset.OptionDisplayNames);
            Assert.AreEqual(4, CustomIndex(preset));
        }

        [Test]
        public void OldUltraTierMovesUp()
        {
            QualityPresetTier oldUltra = Tier("Ultra", Mapping<ShadowQualitySetting>(2, 0f), Mapping<TerrainQualitySetting>(2, 0f), Mapping<MotionBlurSetting>(1, 0f));
            GraphicsPresetSetting preset = new GraphicsPresetSetting();
            SetTiers(preset, Tier("High"), oldUltra, Tier("Custom"));

            Assert.IsTrue(GraphicsPresetUltra.PickUltraOptions(preset));

            Assert.AreEqual(UltraOptions.ULTRA_OPTION, IntFor<ShadowQualitySetting>(oldUltra));
            Assert.AreEqual(UltraOptions.ULTRA_OPTION, IntFor<TerrainQualitySetting>(oldUltra));
            Assert.AreEqual(1, IntFor<MotionBlurSetting>(oldUltra), "Motion Blur untouched");
            Assert.IsFalse(GraphicsPresetUltra.PickUltraOptions(preset), "nothing left to change");
        }

        [Test]
        public void UltraUpscalesNative()
        {
            Assert.AreEqual(UpscalerQualityModes.NATIVE, UpscalerQualityModes.ForPresetLevel(3, 4));
            Assert.AreEqual(UpscalerQualityModes.QUALITY, UpscalerQualityModes.ForPresetLevel(2, 4));
            Assert.AreEqual(UpscalerQualityModes.PERFORMANCE, UpscalerQualityModes.ForPresetLevel(0, 4));
        }

        private static QualityPresetTier Tier(string name, params SettingOverrideMapping[] mappings)
        {
            return new QualityPresetTier { TierName = name, Mappings = new List<SettingOverrideMapping>(mappings) };
        }

        private static SettingOverrideMapping Mapping<TSetting>(int intValue, float floatValue)
        {
            PolymorphicType<ISettingBackend> target = new PolymorphicType<ISettingBackend>();
            JsonUtility.FromJsonOverwrite("{\"selectedClassAssemblyQualifiedName\":\"" + typeof(TSetting).AssemblyQualifiedName + "\"}", target);
            return new SettingOverrideMapping { TargetSettingType = target, IntValue = intValue, FloatValue = floatValue };
        }

        private static SettingOverrideMapping Find<TSetting>(QualityPresetTier tier)
        {
            return tier.Mappings.Find(_mapping => _mapping.TargetSettingType.TBaseType == typeof(TSetting));
        }

        private static int IntFor<TSetting>(QualityPresetTier tier)
        {
            return Find<TSetting>(tier).IntValue;
        }

        private static void SetTiers(GraphicsPresetSetting preset, params QualityPresetTier[] tiers)
        {
            PropertyInfo values = typeof(OptionsSetting<QualityPresetTier>).GetProperty("OptionValues");
            values.SetValue(preset, tiers);
            FieldInfo custom = typeof(GraphicsPresetSetting).GetField("customTierIndex", BindingFlags.NonPublic | BindingFlags.Instance);
            custom.SetValue(preset, tiers.Length - 1);
        }

        private static int CustomIndex(GraphicsPresetSetting preset)
        {
            FieldInfo custom = typeof(GraphicsPresetSetting).GetField("customTierIndex", BindingFlags.NonPublic | BindingFlags.Instance);
            return (int)custom.GetValue(preset);
        }
    }
}
