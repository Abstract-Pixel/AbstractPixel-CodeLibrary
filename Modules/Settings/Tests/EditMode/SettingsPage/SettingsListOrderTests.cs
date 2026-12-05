using System;
using AbstractPixel.Settings.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    [Serializable]
    public class SettingsListOrderTests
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
        public void MoveSetsNewPlace()
        {
            SettingsListOrder.Move(registry, 0, 0, 1);

            Assert.AreEqual("Brightness", NameAt(0, 0));
            Assert.AreEqual("Field of View", NameAt(0, 1));
        }

        [Test]
        public void MoveKeepsOtherCategories()
        {
            SettingsListOrder.Move(registry, 0, 1, 0);

            Assert.AreEqual("Master Volume", NameAt(1, 0));
        }

        [Test]
        public void UndoRestoresOrder()
        {
            SettingsListOrder.Move(registry, 0, 0, 1);
            Undo.PerformUndo();

            Assert.AreEqual("Field of View", NameAt(0, 0));
            Assert.AreEqual("Brightness", NameAt(0, 1));
        }

        [Test]
        public void MoveOutsideDoesNothing()
        {
            SettingsListOrder.Move(registry, 0, 0, 5);

            Assert.AreEqual("Field of View", NameAt(0, 0));
        }

        // A Setting whose class was deleted loads as null; the page's "Missing script" row removes it the same way.
        [Test]
        public void RemoveMissingScriptUndoes()
        {
            registry.AllSettingsList[0].Settings.List[1] = null;

            SettingsListEdit.Remove(registry, 0, 1);

            Assert.AreEqual(1, registry.AllSettingsList[0].Settings.Count);
            Undo.PerformUndo();
            Assert.AreEqual(2, registry.AllSettingsList[0].Settings.Count);
            Assert.IsNull(registry.AllSettingsList[0].Settings[1]);
        }

        private string NameAt(int groupIndex, int settingIndex)
        {
            return registry.AllSettingsList[groupIndex].Settings[settingIndex].Metadata.DisplayName;
        }
    }
}
