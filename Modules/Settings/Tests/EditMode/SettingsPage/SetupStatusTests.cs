using System;
using System.Collections.Generic;
using AbstractPixel.Settings.Editor;
using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    [Serializable]
    public class SetupStatusTests
    {
        [Test]
        public void NoRegistryOffersSetup()
        {
            List<SetupStatusLine> lines = SetupStatus.Describe(null, new List<string>());

            Assert.AreEqual(1, lines.Count);
            Assert.IsFalse(lines[0].IsFine);
            StringAssert.Contains("No Registry yet", lines[0].Text);
            StringAssert.Contains("Settings setup window", lines[0].Text);
        }

        [Test]
        public void PreloadedStartsItself()
        {
            List<SetupStatusLine> lines = SetupStatus.Describe("Assets/Game.asset", new List<string> { "Assets/Game.asset" });

            Assert.AreEqual(1, lines.Count);
            Assert.IsTrue(lines[0].IsFine);
            StringAssert.Contains("start by themselves", lines[0].Text);
        }

        [Test]
        public void NotPreloadedWarnsBuild()
        {
            List<SetupStatusLine> lines = SetupStatus.Describe(null, new List<string> { "Assets/Game.asset" });

            Assert.AreEqual(1, lines.Count);
            Assert.IsFalse(lines[0].IsFine);
            StringAssert.Contains("Preloaded Assets", lines[0].Text);
        }

        [Test]
        public void TwoRegistriesNameFirst()
        {
            List<SetupStatusLine> lines = SetupStatus.Describe(null, new List<string> { "Assets/A.asset", "Assets/B.asset" });

            Assert.AreEqual(2, lines.Count);
            StringAssert.Contains("2 Registries", lines[1].Text);
            StringAssert.Contains("Assets/A.asset", lines[1].Text);
            StringAssert.DoesNotContain("Assets/B.asset", lines[1].Text);
        }

        [Test]
        public void TwoNamesThePreloaded()
        {
            List<SetupStatusLine> lines = SetupStatus.Describe("Assets/B.asset", new List<string> { "Assets/A.asset", "Assets/B.asset" });

            Assert.AreEqual(2, lines.Count);
            Assert.IsTrue(lines[0].IsFine);
            StringAssert.Contains("Assets/B.asset", lines[1].Text);
            Assert.IsTrue(lines[1].IsFine);
        }
    }
}
