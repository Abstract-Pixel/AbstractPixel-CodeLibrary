using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEditor;
using UnityEngine;
using AbstractPixel.Settings.Editor;

namespace AbstractPixel.Settings.Tests
{
    [Serializable]
    public class RegistryAddTests
    {
        private SettingsRegistry registry;

        [SetUp]
        public void SetUp()
        {
            registry = ScriptableObject.CreateInstance<SettingsRegistry>();
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(registry);
        }

        private int CountOf(Type settingType)
        {
            int count = 0;
            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                for (int index = 0; index < group.Settings.Count; index++)
                {
                    if (group.Settings[index] != null && group.Settings[index].GetType() == settingType)
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        [Test]
        public void AddPutsSettingInCategory()
        {
            bool added = SettingsRegistryEditing.Add<TestToggleSetting>(registry, SettingCategory.Gameplay);

            Assert.IsTrue(added);
            Assert.AreEqual(1, CountOf(typeof(TestToggleSetting)));
            Assert.AreEqual(SettingCategory.Gameplay, registry.AllSettingsList[0].Category);
        }

        [Test]
        public void AddRecordsUndo()
        {
            SettingsRegistryEditing.Add(registry, typeof(TestToggleSetting), SettingCategory.Gameplay);

            Assert.AreEqual("Add Setting", Undo.GetCurrentGroupName());
        }

        [Test]
        public void SecondAddIsRefused()
        {
            SettingsRegistryEditing.Add<TestToggleSetting>(registry, SettingCategory.Gameplay);

            bool addedAgain = SettingsRegistryEditing.Add<TestToggleSetting>(registry, SettingCategory.Audio);

            Assert.IsFalse(addedAgain);
            Assert.AreEqual(1, CountOf(typeof(TestToggleSetting)));
        }

        [Test]
        public void NotASettingIsRefused()
        {
            LogAssert.Expect(LogType.Error, new Regex("is not a Setting"));

            bool added = SettingsRegistryEditing.Add(registry, typeof(string), SettingCategory.Gameplay);

            Assert.IsFalse(added);
        }

        [Test]
        public void PickerListsOnceEach()
        {
            List<Type> choices = AddSettingChoices.Missing(registry, new[] { typeof(TestToggleSetting) });

            GenericMenu menu = AddSettingPicker.Build(choices, SettingCategory.None, (category, settingType) => { });

            // One entry per Category under the type, None excluded.
            Assert.AreEqual(Enum.GetValues(typeof(SettingCategory)).Length - 1, menu.GetItemCount());
        }

        [Test]
        public void PickerListsOneInCategory()
        {
            GenericMenu menu = AddSettingPicker.Build(new List<Type> { typeof(TestToggleSetting) }, SettingCategory.Audio, (category, settingType) => { });

            Assert.AreEqual(1, menu.GetItemCount());
        }
    }
}
