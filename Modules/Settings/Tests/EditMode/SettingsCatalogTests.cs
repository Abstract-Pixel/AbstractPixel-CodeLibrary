using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AbstractPixel.Settings.Tests
{
    public class SettingsCatalogTests
    {
        SettingsRegistry registry;

        [SetUp]
        public void SetUp()
        {
            registry = ScriptableObject.CreateInstance<SettingsRegistry>();
            registry.name = "TestRegistry";
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(registry);
        }

        [Test]
        public void DuplicateDoesNotStopLaterSettingsFromLoading()
        {
            SettingsCategoryGroup group = AddGroup(SettingCategory.Gameplay);
            group.Settings.Add(new TestToggleSetting());
            group.Settings.Add(new TestToggleSetting());
            group.Settings.Add(new TestOtherToggleSetting());
            LogAssert.Expect(LogType.Warning, new Regex("TestToggleSetting"));

            SettingsCatalog catalog = SettingsCatalog.Build(registry);

            Assert.IsNotNull(catalog.Find(typeof(TestOtherToggleSetting)));
        }

        [Test]
        public void MissingSettingLogsAnErrorNamingTheSettingAndTheRegistry()
        {
            AddGroup(SettingCategory.Gameplay).Settings.Add(new TestToggleSetting());
            SettingsCatalog catalog = SettingsCatalog.Build(registry);
            LogAssert.Expect(LogType.Error, new Regex("TestOtherToggleSetting.*TestRegistry"));

            ISettingBackend found = catalog.Find(typeof(TestOtherToggleSetting));

            Assert.IsNull(found);
        }

        [Test]
        public void SettingTakesTheCategoryOfItsGroup()
        {
            AddGroup(SettingCategory.Audio).Settings.Add(new TestToggleSetting());

            SettingsCatalog catalog = SettingsCatalog.Build(registry);

            Assert.AreEqual(SettingCategory.Audio, catalog.Find(typeof(TestToggleSetting)).Category);
        }

        [Test]
        public void ManagerFindsASettingBeforeItsAwakeRuns()
        {
            AddGroup(SettingCategory.Gameplay).Settings.Add(new TestToggleSetting());
            GameObject holder = new GameObject("Settings");
            holder.SetActive(false);
            SettingsManager manager = holder.AddComponent<SettingsManager>();
            FieldInfo registryField = typeof(SettingsManager).GetField("activeRegistry", BindingFlags.NonPublic | BindingFlags.Instance);
            registryField.SetValue(manager, registry);

            ISettingBackend found = manager.GetSetting(typeof(TestToggleSetting));

            Object.DestroyImmediate(holder);
            Assert.IsNotNull(found);
        }

        SettingsCategoryGroup AddGroup(SettingCategory category)
        {
            SettingsCategoryGroup group = new SettingsCategoryGroup();
            group.Category = category;
            registry.AllSettingsList.Add(group);
            return group;
        }
    }
}
