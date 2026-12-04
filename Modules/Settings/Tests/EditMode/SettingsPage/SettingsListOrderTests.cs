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

        private string NameAt(int groupIndex, int settingIndex)
        {
            return registry.AllSettingsList[groupIndex].Settings[settingIndex].Metadata.DisplayName;
        }
    }
}
