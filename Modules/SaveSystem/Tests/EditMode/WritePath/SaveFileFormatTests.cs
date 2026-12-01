using NUnit.Framework;

namespace AbstractPixel.SaveSystem.Tests
{
    // The "Save file format" setting: Auto is readable in the Editor and development builds, compact in release builds.
    public class SaveFileFormatTests
    {
        class Sample
        {
            public int Coins = 5;
            public string Name = "Ada";
        }

        string Serialize(SaveFileFormat format, bool isDevelopmentBuild)
        {
            SaveJson json = new SaveJson(format, isDevelopmentBuild);
            json.TrySerialize(new Sample(), out string text);
            return text;
        }

        [Test]
        public void Auto_InDevelopmentBuild_WritesIndentedText()
        {
            Assert.That(Serialize(SaveFileFormat.Auto, true), Does.Contain("\n"));
        }

        [Test]
        public void Auto_InReleaseBuild_WritesOneCompactLine()
        {
            string text = Serialize(SaveFileFormat.Auto, false);
            Assert.That(text, Does.Not.Contain("\n"));
            Assert.That(text, Is.EqualTo("{\"Coins\":5,\"Name\":\"Ada\"}"));
        }

        [Test]
        public void AlwaysReadable_InReleaseBuild_WritesIndentedText()
        {
            Assert.That(Serialize(SaveFileFormat.AlwaysReadable, false), Does.Contain("\n"));
        }

        [Test]
        public void AlwaysCompact_InDevelopmentBuild_WritesOneCompactLine()
        {
            Assert.That(Serialize(SaveFileFormat.AlwaysCompact, true), Does.Not.Contain("\n"));
        }

        [Test]
        public void NewConfig_DefaultsToAuto()
        {
            SaveSystemConfigSO config = UnityEngine.ScriptableObject.CreateInstance<SaveSystemConfigSO>();
            Assert.That(config.FileFormat, Is.EqualTo(SaveFileFormat.Auto));
            UnityEngine.Object.DestroyImmediate(config);
        }
    }
}
