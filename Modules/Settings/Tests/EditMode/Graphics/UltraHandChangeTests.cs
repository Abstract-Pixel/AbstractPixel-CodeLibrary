using System;
using System.Collections.Generic;
using System.Reflection;
using AbstractPixel.Core;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    // A player who picks Ultra and then changes a driven Setting by hand sees Custom.
    [Serializable]
    public class UltraHandChangeTests
    {
        private SettingsRegistry registry;
        private GraphicsPresetSetting preset;
        private int qualityLevelBefore;

        [SetUp]
        public void SetUp()
        {
            // The preset sets Unity's quality level; put the Editor's back afterwards.
            qualityLevelBefore = QualitySettings.GetQualityLevel();
            SettingsStartup.Stop();
            preset = new GraphicsPresetSetting();
            // Every tier turns the toggle on, so turning it off matches no tier.
            SetTiers(Tier("Low"), Tier("Medium"), Tier("High"), CustomTier());
            GraphicsPresetUltra.Add(preset, 0);

            registry = ScriptableObject.CreateInstance<SettingsRegistry>();
            SettingsCategoryGroup group = new SettingsCategoryGroup();
            group.Category = SettingCategory.Graphics;
            group.Settings.Add(preset);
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
        }

        [Test]
        public void HandChangeMakesCustom()
        {
            SettingsActions.Set<GraphicsPresetSetting>(3);
            Assert.AreEqual("Ultra", preset.OptionDisplayNames[preset.CurrentValue]);
            Assert.IsTrue(SettingsActions.Get<TestToggleSetting>().CurrentValue, "Ultra pushed its value");

            SettingsActions.Set<TestToggleSetting>(false);

            Assert.AreEqual("Custom", preset.OptionDisplayNames[preset.CurrentValue]);
        }

        private QualityPresetTier Tier(string name)
        {
            PolymorphicType<ISettingBackend> target = new PolymorphicType<ISettingBackend>();
            JsonUtility.FromJsonOverwrite("{\"selectedClassAssemblyQualifiedName\":\"" + typeof(TestToggleSetting).AssemblyQualifiedName + "\"}", target);
            SettingOverrideMapping toggleOn = new SettingOverrideMapping { TargetSettingType = target, BoolValue = true };
            return new QualityPresetTier { TierName = name, Mappings = new List<SettingOverrideMapping> { toggleOn } };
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
