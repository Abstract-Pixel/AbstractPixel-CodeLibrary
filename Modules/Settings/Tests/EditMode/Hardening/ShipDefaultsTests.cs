using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using AbstractPixel.Settings.Editor;

namespace AbstractPixel.Settings.Tests
{
    // Bugs found in the 2026-12-07 builds: a game made from the template must work out of the box.
    [System.Serializable]
    public class ShipDefaultsTests
    {
        private const string TEMPLATE_PATH = "Packages/com.abstractpixel.library/Modules/Settings/SettingsRegistryTemplate.asset";

        [Test]
        public void VolumesOwnParameters()
        {
            HashSet<string> names = new HashSet<string>
            {
                ParameterOf(new MasterVolumeSetting()),
                ParameterOf(new MusicVolumeSetting()),
                ParameterOf(new SFXVolumeSetting()),
                ParameterOf(new UIVolumeSetting()),
                ParameterOf(new AmbienceVolumeSetting())
            };

            Assert.AreEqual(5, names.Count);
        }

        [Test]
        public void TemplateVolumesDiffer()
        {
            string text = System.IO.File.ReadAllText(System.IO.Path.GetFullPath(TEMPLATE_PATH));
            HashSet<string> names = new HashSet<string>();
            foreach (string line in text.Split('\n'))
            {
                string trimmed = line.Trim();
                if (trimmed.StartsWith("exposedParameterName:"))
                {
                    Assert.IsTrue(names.Add(trimmed), "two volumes share " + trimmed);
                }
            }
            Assert.AreEqual(5, names.Count);
        }

        [Test]
        public void ScreenModeNotExclusive()
        {
            ScreenModeSetting screenMode = new ScreenModeSetting();

            Assert.AreNotEqual(FullScreenMode.ExclusiveFullScreen, screenMode.OptionValues[screenMode.DefaultValue]);
        }

        [TestCase(true, 1, "NothingToDo")]
        [TestCase(false, 0, "NothingToDo")]
        [TestCase(false, 1, "AddTheOnlyRegistry")]
        [TestCase(false, 2, "CannotChoose")]
        [TestCase(true, 3, "NothingToDo")]
        public void BuildPutsTheRegistryBack(bool _preloaded, int _inAssets, string _expected)
        {
            Assert.AreEqual(_expected, PreloadedRegistryRepair.Decide(_preloaded, _inAssets).ToString());
        }

        private static string ParameterOf(AudioVolumeSetting _setting)
        {
            return (string)typeof(AudioVolumeSetting)
                .GetField("exposedParameterName", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .GetValue(_setting);
        }
    }
}
