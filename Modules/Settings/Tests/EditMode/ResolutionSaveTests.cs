using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    // The resolution is saved as "width x height", so a different monitor list cannot change it.
    public class ResolutionSaveTests
    {
        ResolutionSetting setting;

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

            setting.SaveToDataTransferObject(savedData);

            Assert.AreEqual("1920 x 1080", savedData.StringSettings["ResolutionSetting"]);
            Assert.IsFalse(savedData.IntegerSettings.ContainsKey("ResolutionSetting"));
        }

        [Test]
        public void ReadsATextSave()
        {
            SettingsDTO savedData = new SettingsDTO();
            savedData.StringSettings["ResolutionSetting"] = "1280 x 720";

            setting.LoadFromDataTransferObject(savedData);

            Assert.AreEqual("1280 x 720", setting.OptionDisplayNames[setting.CurrentValue]);
        }

        [Test]
        public void ConvertsAnOldIndexSaveToText()
        {
            SettingsDTO savedData = new SettingsDTO();
            savedData.IntegerSettings["ResolutionSetting"] = 0;

            setting.LoadFromDataTransferObject(savedData);
            setting.SaveToDataTransferObject(savedData);

            Assert.AreEqual(0, setting.CurrentValue);
            Assert.AreEqual(setting.OptionDisplayNames[0], savedData.StringSettings["ResolutionSetting"]);
            Assert.IsFalse(savedData.IntegerSettings.ContainsKey("ResolutionSetting"));
        }

        [Test]
        public void UnknownTextKeepsTheCurrentValue()
        {
            setting.SetValue(2);
            SettingsDTO savedData = new SettingsDTO();
            savedData.StringSettings["ResolutionSetting"] = "640 x 480";

            setting.LoadFromDataTransferObject(savedData);

            Assert.AreEqual(2, setting.CurrentValue);
        }

        int IndexOf(string label)
        {
            return System.Array.IndexOf(setting.OptionDisplayNames, label);
        }

        static Resolution MakeResolution(int width, int height)
        {
            Resolution resolution = new Resolution();
            resolution.width = width;
            resolution.height = height;
            return resolution;
        }
    }
}
