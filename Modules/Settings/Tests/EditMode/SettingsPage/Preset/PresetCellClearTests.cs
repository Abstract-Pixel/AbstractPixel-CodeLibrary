using System;
using AbstractPixel.Settings.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    [Serializable]
    public class PresetCellClearTests
    {
        private const string TARGET = "TargetSettingType.selectedClassAssemblyQualifiedName";

        private PresetTierHolder holder;

        [SetUp]
        public void MakeTier()
        {
            holder = ScriptableObject.CreateInstance<PresetTierHolder>();
            holder.Tier.Mappings.Add(new SettingOverrideMapping());
            holder.Tier.Mappings.Add(new SettingOverrideMapping());
            SerializedObject data = new SerializedObject(holder);
            SerializedProperty mappings = data.FindProperty("Tier.Mappings");
            mappings.GetArrayElementAtIndex(0).FindPropertyRelative(TARGET).stringValue = "Shadows";
            mappings.GetArrayElementAtIndex(1).FindPropertyRelative(TARGET).stringValue = "Fog";
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void DropTier()
        {
            UnityEngine.Object.DestroyImmediate(holder);
        }

        [Test]
        public void ClearRemovesOnlyThatOne()
        {
            SerializedObject data = new SerializedObject(holder);
            SerializedProperty mappings = data.FindProperty("Tier.Mappings");

            bool removed = PresetTableRows.RemoveMapping(mappings, "Fog");
            data.ApplyModifiedPropertiesWithoutUndo();

            Assert.IsTrue(removed);
            Assert.AreEqual(1, mappings.arraySize);
            Assert.AreEqual("Shadows", mappings.GetArrayElementAtIndex(0).FindPropertyRelative(TARGET).stringValue);
        }

        [Test]
        public void ClearEmptyCellDoesNothing()
        {
            SerializedObject data = new SerializedObject(holder);
            SerializedProperty mappings = data.FindProperty("Tier.Mappings");

            bool removed = PresetTableRows.RemoveMapping(mappings, "Bloom");

            Assert.IsFalse(removed);
            Assert.AreEqual(2, mappings.arraySize);
        }
    }
}
