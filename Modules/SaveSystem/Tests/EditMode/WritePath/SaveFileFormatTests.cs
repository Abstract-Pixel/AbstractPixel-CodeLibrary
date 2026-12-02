using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Tests
{
    // The two file format settings: the Editor one is used in the Editor, the build one in every build (dev or release).
    public class SaveFileFormatTests
    {
        class Sample
        {
            public int Coins = 5;
            public string Name = "Ada";
        }

        string Serialize(SaveFileFormat format)
        {
            SaveJson json = new SaveJson(format);
            json.TrySerialize(new Sample(), out string text);
            return text;
        }

        void SetField(SaveSystemConfigSO config, string name, SaveFileFormat value)
        {
            typeof(SaveSystemConfigSO)
                .GetField($"<{name}>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(config, value);
        }

        [Test]
        public void Readable_WritesIndentedText()
        {
            Assert.That(Serialize(SaveFileFormat.Readable), Does.Contain("\n"));
        }

        [Test]
        public void Compact_WritesOneCompactLine()
        {
            string text = Serialize(SaveFileFormat.Compact);
            Assert.That(text, Does.Not.Contain("\n"));
            Assert.That(text, Is.EqualTo("{\"Coins\":5,\"Name\":\"Ada\"}"));
        }

        [Test]
        public void NewConfig_EditorIsReadable_BuildIsCompact()
        {
            SaveSystemConfigSO config = ScriptableObject.CreateInstance<SaveSystemConfigSO>();
            Assert.That(config.GetFileFormat(true), Is.EqualTo(SaveFileFormat.Readable));
            Assert.That(config.GetFileFormat(false), Is.EqualTo(SaveFileFormat.Compact));
            Object.DestroyImmediate(config);
        }

        [Test]
        public void InEditor_UsesEditorSetting_InBuild_UsesBuildSetting()
        {
            SaveSystemConfigSO config = ScriptableObject.CreateInstance<SaveSystemConfigSO>();
            SetField(config, "EditorFileFormat", SaveFileFormat.Compact);
            SetField(config, "BuildFileFormat", SaveFileFormat.Readable);
            Assert.That(config.GetFileFormat(true), Is.EqualTo(SaveFileFormat.Compact));
            Assert.That(config.GetFileFormat(false), Is.EqualTo(SaveFileFormat.Readable));
            Object.DestroyImmediate(config);
        }

        [Test]
        public void OldAutoValue_UsesTheDefaultForEachSetting()
        {
            SaveSystemConfigSO config = ScriptableObject.CreateInstance<SaveSystemConfigSO>();
            SetField(config, "EditorFileFormat", (SaveFileFormat)0);
            SetField(config, "BuildFileFormat", (SaveFileFormat)0);
            Assert.That(config.GetFileFormat(true), Is.EqualTo(SaveFileFormat.Readable));
            Assert.That(config.GetFileFormat(false), Is.EqualTo(SaveFileFormat.Compact));
            Object.DestroyImmediate(config);
        }
    }
}
