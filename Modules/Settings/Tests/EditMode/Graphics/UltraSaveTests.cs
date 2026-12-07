using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    // Saves made before Ultra hold a position in the 3-tier list (Low, Medium, High, Custom).
    [Serializable]
    public class UltraSaveTests
    {
        private GraphicsPresetSetting preset;

        [SetUp]
        public void MakePresetWithUltraAdded()
        {
            preset = new GraphicsPresetSetting();
            PropertyInfo values = typeof(OptionsSetting<QualityPresetTier>).GetProperty("OptionValues");
            values.SetValue(preset, new[] { Tier("Low"), Tier("Medium"), Tier("High"), Tier("Custom") });
            FieldInfo custom = typeof(GraphicsPresetSetting).GetField("customTierIndex", BindingFlags.NonPublic | BindingFlags.Instance);
            custom.SetValue(preset, 3);
            GraphicsPresetUltra.Add(preset, 3);
        }

        [Test]
        public void OldCustomLoadsAsCustom()
        {
            SettingsDTO savedData = new SettingsDTO();
            savedData.IntegerSettings[preset.SaveKey] = 3;

            preset.LoadFromSaveData(savedData);

            Assert.AreEqual("Custom", preset.OptionDisplayNames[(int)preset.BoxedValue]);
        }

        [Test]
        public void OldHighLoadsAsHigh()
        {
            SettingsDTO savedData = new SettingsDTO();
            savedData.IntegerSettings[preset.SaveKey] = 2;

            preset.LoadFromSaveData(savedData);

            Assert.AreEqual("High", preset.OptionDisplayNames[(int)preset.BoxedValue]);
        }

        [Test]
        public void NamedUltraLoadsAsUltra()
        {
            preset.SetValue(3);
            SettingsDTO savedData = new SettingsDTO();
            preset.SaveToSaveData(savedData);
            preset.SetValue(0);

            preset.LoadFromSaveData(savedData);

            Assert.AreEqual("Ultra", preset.OptionDisplayNames[(int)preset.BoxedValue]);
        }

        [Test]
        public void SaveWithOldSpellingMeduimLoadsAsMedium()
        {
            SettingsDTO savedData = new SettingsDTO();
            savedData.StringSettings[preset.SaveKey] = "Meduim";

            preset.LoadFromSaveData(savedData);

            Assert.AreEqual("Medium", preset.OptionDisplayNames[(int)preset.BoxedValue]);
        }

        private static QualityPresetTier Tier(string name)
        {
            return new QualityPresetTier { TierName = name, Mappings = new List<SettingOverrideMapping>() };
        }
    }
}
