using System;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor.PackageManager;
using AbstractPixel.Settings.Editor;

namespace AbstractPixel.Settings.Tests
{
    [Serializable]
    public class SettingsDocTopicTests
    {
        private const string PAGES_FOLDER = "Modules/Settings/Editor/Documentation/Pages/";

        [TestCase(typeof(GraphicsPresetSetting), "guide/picture-settings#graphics-preset")]
        [TestCase(typeof(BrightnessSetting), "guide/picture-settings#brightness")]
        [TestCase(typeof(UpscalerSetting), "guide/upscaler")]
        [TestCase(typeof(UpscalerQualitySetting), "guide/upscaler")]
        [TestCase(typeof(MasterVolumeSetting), "guide/troubleshooting#sound")]
        [TestCase(typeof(MusicVolumeSetting), "guide/troubleshooting#sound")]
        public void SettingOpensItsOwnPage(Type _settingType, string _expectedTopic)
        {
            Assert.AreEqual(_expectedTopic, SettingsDocTopics.ForSetting(_settingType));
        }

        [Test]
        public void NoPageGivesNull()
        {
            Assert.IsNull(SettingsDocTopics.ForSetting(typeof(VSyncSetting)));
        }

        [Test]
        public void NullTypeGivesNull()
        {
            Assert.IsNull(SettingsDocTopics.ForSetting(null));
        }

        [Test]
        public void EveryTopicResolves()
        {
            string[] topics = SettingsDocTopics.AllTopics();
            Assert.Greater(topics.Length, 5);
            foreach (string topic in topics)
            {
                AssertTopicExists(topic);
            }
        }

        private static void AssertTopicExists(string _topic)
        {
            string[] parts = _topic.Split('#');
            string pagePath = PagesRoot() + parts[0] + ".md";
            Assert.IsTrue(File.Exists(pagePath), "Topic '" + _topic + "' points at a page that does not exist: " + pagePath);
            if (parts.Length < 2)
            {
                return;
            }
            string text = File.ReadAllText(pagePath);
            bool headingFound = false;
            foreach (Match heading in Regex.Matches(text, @"^#{1,6}\s+(.*)$", RegexOptions.Multiline))
            {
                if (HeadingId(heading.Groups[1].Value) == parts[1])
                {
                    headingFound = true;
                }
            }
            Assert.IsTrue(headingFound, "Topic '" + _topic + "' points at a heading that is not on the page.");
        }

        private static string HeadingId(string _heading)
        {
            string withoutComment = Regex.Replace(_heading, "<!--.*?-->", "").Trim().ToLowerInvariant();
            return Regex.Replace(withoutComment, @"[^\w\- ]", "").Replace(" ", "-");
        }

        private static string PagesRoot()
        {
            PackageInfo package = PackageInfo.FindForAssembly(typeof(SettingsDocTopics).Assembly);
            return Path.Combine(package.resolvedPath, PAGES_FOLDER).Replace('\\', '/');
        }
    }
}
