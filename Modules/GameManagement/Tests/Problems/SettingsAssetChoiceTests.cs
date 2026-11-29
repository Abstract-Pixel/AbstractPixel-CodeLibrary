using System.Collections.Generic;
using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>F18: with two settings assets, the preloaded one is used (never one picked by chance), and a Problems row names the other.</summary>
    public class SettingsAssetChoiceTests
    {
        private const string FirstPath = "Assets/Alpha/GameManagementSettings.asset";
        private const string SecondPath = "Assets/Beta/GameManagementSettings.asset";
        private const string PackagePath = "Packages/com.abstractpixel.library/Samples/Settings.asset";

        private readonly Dictionary<GameManagementSettings, string> paths = new Dictionary<GameManagementSettings, string>();
        private GameManagementSettings first;
        private GameManagementSettings second;
        private GameManagementSettings fromPackage;

        [SetUp]
        public void SetUp()
        {
            first = Make(FirstPath);
            second = Make(SecondPath);
            fromPackage = Make(PackagePath);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameManagementSettings settings in paths.Keys)
            {
                Object.DestroyImmediate(settings);
            }
            paths.Clear();
        }

        private GameManagementSettings Make(string _path)
        {
            GameManagementSettings settings = ScriptableObject.CreateInstance<GameManagementSettings>();
            paths[settings] = _path;
            return settings;
        }

        private string PathOf(GameManagementSettings _settings)
        {
            return paths[_settings];
        }

        [Test]
        public void F18_ThePreloadedAssetWinsWhateverTheSearchOrderIs()
        {
            GameManagementSettings[] preloaded = { second };

            Assert.AreSame(second, GameManagementSettingsAssets.Pick(preloaded, new[] { first, second }, PathOf, true));
            Assert.AreSame(second, GameManagementSettingsAssets.Pick(preloaded, new[] { second, first }, PathOf, true));
        }

        [Test]
        public void F18_WithNothingPreloadedTheSamePathWinsWhateverTheSearchOrderIs()
        {
            GameManagementSettings[] none = new GameManagementSettings[0];

            Assert.AreSame(first, GameManagementSettingsAssets.Pick(none, new[] { second, first }, PathOf, true));
            Assert.AreSame(first, GameManagementSettingsAssets.Pick(none, new[] { first, second }, PathOf, true));
        }

        [Test]
        public void F18_AProjectAssetBeatsAPackageAssetEvenWhenThePackageOneIsPreloaded()
        {
            GameManagementSettings[] preloaded = { fromPackage };

            Assert.AreSame(first, GameManagementSettingsAssets.Pick(preloaded, new[] { fromPackage, first }, PathOf, true));
        }

        [Test]
        public void F18_ThePreloadedPackageAssetIsUsedWhenTheProjectHasNone()
        {
            GameManagementSettings[] preloaded = { fromPackage };

            Assert.AreSame(fromPackage, GameManagementSettingsAssets.Pick(preloaded, new[] { fromPackage }, PathOf, false));
        }

        [Test]
        public void F18_TheProblemRowNamesBothPathsAndSaysWhichOneIsUsed()
        {
            StateProblem problem = SettingsAssetClash.Describe(SecondPath, new List<string> { FirstPath });

            Assert.IsNotNull(problem);
            StringAssert.Contains(FirstPath, problem.Message);
            StringAssert.Contains(SecondPath, problem.Message);
            StringAssert.Contains("is the one used", problem.Message);
        }

        [Test]
        public void F18_NoOtherAssetMeansNoProblemRow()
        {
            Assert.IsNull(SettingsAssetClash.Describe(FirstPath, new List<string>()));
        }
    }
}
