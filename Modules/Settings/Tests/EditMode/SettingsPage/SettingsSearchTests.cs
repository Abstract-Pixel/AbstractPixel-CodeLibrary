using System;
using AbstractPixel.Settings.Editor;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    [Serializable]
    public class SettingsSearchTests
    {
        private SettingsRegistry registry;

        [SetUp]
        public void CreateRegistry()
        {
            registry = TestRegistryBuilder.Create();
        }

        [TearDown]
        public void DestroyRegistry()
        {
            UnityEngine.Object.DestroyImmediate(registry);
        }

        [Test]
        public void EmptySearchMatchesAll()
        {
            Assert.AreEqual(3, SettingsSearch.CountMatches(registry, ""));
        }

        [Test]
        public void NamePartIgnoresCase()
        {
            Assert.AreEqual(1, SettingsSearch.CountMatches(registry, "field"));
            Assert.AreEqual(1, SettingsSearch.CountMatches(registry, "VOLUME"));
        }

        [Test]
        public void CategoryFindsAllInIt()
        {
            Assert.AreEqual(2, SettingsSearch.CountMatches(registry, "display"));
        }

        [Test]
        public void DescriptionFindsSetting()
        {
            Assert.AreEqual(1, SettingsSearch.CountMatches(registry, "camera sees"));
        }

        // Developers know a Setting by its class too: "fov" finds FOVSetting even when its name says "Field of View".
        [Test]
        public void ClassNameFindsSetting()
        {
            Assert.AreEqual(3, SettingsSearch.CountMatches(registry, "namedtoggle"));
        }

        [Test]
        public void NoMatchCountsZero()
        {
            Assert.AreEqual(0, SettingsSearch.CountMatches(registry, "rumble"));
        }

        [Test]
        public void CategoryCountIsOwnOnly()
        {
            Assert.AreEqual(2, SettingsSearch.CountInCategory(registry, SettingCategory.Display));
            Assert.AreEqual(1, SettingsSearch.CountInCategory(registry, SettingCategory.Audio));
            Assert.AreEqual(0, SettingsSearch.CountInCategory(registry, SettingCategory.Controls));
        }

        // An entry whose class was deleted loads as null and gets no row, so the counts must not include it either.
        [Test]
        public void MissingSettingNotCounted()
        {
            registry.AllSettingsList[0].Settings.List.Add(null);

            Assert.AreEqual(3, SettingsSearch.CountMatches(registry, ""));
            Assert.AreEqual(2, SettingsSearch.CountInCategory(registry, SettingCategory.Display));
        }
    }
}
