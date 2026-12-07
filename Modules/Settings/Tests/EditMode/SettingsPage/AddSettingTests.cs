using System;
using System.Collections.Generic;
using AbstractPixel.Settings.Editor;
using NUnit.Framework;
using UnityEditor;

namespace AbstractPixel.Settings.Tests
{
    [Serializable]
    public class AddSettingTests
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
            Undo.ClearAll();
            UnityEngine.Object.DestroyImmediate(registry);
        }

        [Test]
        public void ChoicesSkipTypesInGame()
        {
            List<Type> candidates = new List<Type> { typeof(TestNamedToggleSetting), typeof(TestToggleSetting) };

            List<Type> choices = AddSettingChoices.Missing(registry, candidates);

            Assert.AreEqual(1, choices.Count);
            Assert.AreEqual(typeof(TestToggleSetting), choices[0]);
        }

        [Test]
        public void ChoicesSkipEveryTestAssembly()
        {
            List<Type> choices = AddSettingChoices.ForRegistry(registry);

            foreach (Type choice in choices)
            {
                string assemblyName = choice.Assembly.GetName().Name;
                Assert.IsFalse(assemblyName.EndsWith("Tests"), choice.Name + " comes from the test assembly " + assemblyName + " and must not be offered to a game.");
            }
        }

        [Test]
        public void ChoicesAreSortedByName()
        {
            List<Type> candidates = new List<Type> { typeof(TestToggleSetting), typeof(TestOtherToggleSetting) };

            List<Type> choices = AddSettingChoices.Missing(registry, candidates);

            Assert.AreEqual(typeof(TestOtherToggleSetting), choices[0]);
        }

        [Test]
        public void AddGoesToCategoryEnd()
        {
            SettingsListEdit.Add(registry, SettingCategory.Display, typeof(TestToggleSetting));

            Assert.AreEqual(3, registry.AllSettingsList[0].Settings.Count);
            Assert.IsInstanceOf<TestToggleSetting>(registry.AllSettingsList[0].Settings[2]);
        }

        [Test]
        public void AddMakesMissingCategory()
        {
            SettingsListEdit.Add(registry, SettingCategory.Gameplay, typeof(TestToggleSetting));

            Assert.AreEqual(3, registry.AllSettingsList.Count);
            Assert.AreEqual(SettingCategory.Gameplay, registry.AllSettingsList[2].Category);
            Assert.IsInstanceOf<TestToggleSetting>(registry.AllSettingsList[2].Settings[0]);
        }

        [Test]
        public void RemoveTakesSettingOut()
        {
            SettingsListEdit.Remove(registry, 0, 0);

            Assert.AreEqual(1, registry.AllSettingsList[0].Settings.Count);
            Assert.AreEqual("Brightness", registry.AllSettingsList[0].Settings[0].Metadata.DisplayName);
        }

        [Test]
        public void UndoBringsSettingBack()
        {
            SettingsListEdit.Remove(registry, 0, 0);
            Undo.PerformUndo();

            Assert.AreEqual(2, registry.AllSettingsList[0].Settings.Count);
            Assert.AreEqual("Field of View", registry.AllSettingsList[0].Settings[0].Metadata.DisplayName);
        }

        [Test]
        public void AddRefusesClassWithoutSerializableAndNamesTheFix()
        {
            UnityEngine.TestTools.LogAssert.Expect(UnityEngine.LogType.Error, new System.Text.RegularExpressions.Regex(@"TestNotSerializableSetting.*\[System\.Serializable\]"));

            bool added = SettingsListEdit.Add(registry, SettingCategory.Display, typeof(TestNotSerializableSetting));

            Assert.IsFalse(added);
            Assert.AreEqual(2, registry.AllSettingsList[0].Settings.Count);
        }
    }
}
