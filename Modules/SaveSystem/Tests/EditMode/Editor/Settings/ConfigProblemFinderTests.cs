using System.Collections.Generic;
using AbstractPixel.SaveSystem.Editor;
using NUnit.Framework;

namespace AbstractPixel.SaveSystem.Tests
{
    public class ConfigProblemFinderTests
    {
        const string GoodPath = "Assets/Settings/SaveSystem/SaveSystemConfig.asset";

        [Test]
        public void NoConfig_ReportsNoConfigOnly()
        {
            List<ConfigProblemKind> problems = ConfigProblemFinder.Find(new List<string>(), false);

            CollectionAssert.AreEqual(new[] { ConfigProblemKind.NoConfig }, problems);
        }

        [Test]
        public void OneGoodPreloadedConfig_HasNoProblems()
        {
            List<ConfigProblemKind> problems = ConfigProblemFinder.Find(new List<string> { GoodPath }, true);

            Assert.IsEmpty(problems);
        }

        [Test]
        public void ConfigInResources_IsReported()
        {
            List<ConfigProblemKind> problems = ConfigProblemFinder.Find(new List<string> { "Assets/Resources/SaveSystemConfig.asset" }, true);

            CollectionAssert.AreEqual(new[] { ConfigProblemKind.InResources }, problems);
        }

        [Test]
        public void TwoConfigs_AreReported()
        {
            List<ConfigProblemKind> problems = ConfigProblemFinder.Find(new List<string> { GoodPath, "Assets/Other/SaveSystemConfig.asset" }, true);

            CollectionAssert.AreEqual(new[] { ConfigProblemKind.TwoConfigs }, problems);
        }

        [Test]
        public void ConfigNotPreloaded_IsReported()
        {
            List<ConfigProblemKind> problems = ConfigProblemFinder.Find(new List<string> { GoodPath }, false);

            CollectionAssert.AreEqual(new[] { ConfigProblemKind.NotPreloaded }, problems);
        }
    }
}
