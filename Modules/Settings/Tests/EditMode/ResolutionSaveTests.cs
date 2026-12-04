using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    // The resolution is saved as "width x height", so a different monitor list cannot change it.
    [System.Serializable]
    public class ResolutionSaveTests
    {
        private ResolutionSetting setting;

        [SetUp]
        public void SetUp()
        {
            setting = new ResolutionSetting();
            setting.BuildOptions(new Resolution[]
            {
                MakeResolution(1280, 720),
                MakeResolution(1920, 1080),
                MakeResolution(2560, 1440)
            });
        }

        [Test]
        public void SavesWidthAndHeightAsText()
        {
            setting.SetValue(IndexOf("1920 x 1080"));
            SettingsDTO savedData = new SettingsDTO();

            setting.SaveToSaveData(savedData);

            Assert.AreEqual("1920 x 1080", savedData.StringSettings["ResolutionSetting"]);
            Assert.IsFalse(savedData.IntegerSettings.ContainsKey("ResolutionSetting"));
        }

        [Test]
        public void ReadsATextSave()
        {
            SettingsDTO savedData = new SettingsDTO();
            savedData.StringSettings["ResolutionSetting"] = "1280 x 720";

            setting.LoadFromSaveData(savedData);

            Assert.AreEqual("1280 x 720", setting.OptionDisplayNames[setting.CurrentValue]);
        }

        [Test]
        public void OldIndexSaveBecomesText()
        {
            SettingsDTO savedData = new SettingsDTO();
            savedData.IntegerSettings["ResolutionSetting"] = 0;

            setting.LoadFromSaveData(savedData);
            setting.SaveToSaveData(savedData);

            Assert.AreEqual(0, setting.CurrentValue);
            Assert.AreEqual(setting.OptionDisplayNames[0], savedData.StringSettings["ResolutionSetting"]);
            Assert.IsFalse(savedData.IntegerSettings.ContainsKey("ResolutionSetting"));
        }

        [Test]
        public void UnknownTextKeepsValue()
        {
            setting.SetValue(2);
            SettingsDTO savedData = new SettingsDTO();
            savedData.StringSettings["ResolutionSetting"] = "640 x 480";

            setting.LoadFromSaveData(savedData);

            Assert.AreEqual(2, setting.CurrentValue);
        }

        private int IndexOf(string label)
        {
            return System.Array.IndexOf(setting.OptionDisplayNames, label);
        }

        private static Resolution MakeResolution(int width, int height)
        {
            Resolution resolution = new Resolution();
            resolution.width = width;
            resolution.height = height;
            return resolution;
        }
    }
}
