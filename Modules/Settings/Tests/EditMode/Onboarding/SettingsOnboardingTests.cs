using AbstractPixel.Settings.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    /// <summary>The Settings setup window opens by itself only while no Game Copy exists, and Next makes one copy, like the old button.</summary>
    internal class SettingsOnboardingTests
    {
        private const string FOLDER = "Assets/__SettingsOnboardingTest";
        private Object[] preloadedBefore;

        [SetUp]
        public void SetUp()
        {
            preloadedBefore = PlayerSettings.GetPreloadedAssets();
            AssetDatabase.DeleteAsset(FOLDER);
            AssetDatabase.CreateFolder("Assets", "__SettingsOnboardingTest");
            GameCopyMaker.SearchFolders = new[] { FOLDER };
        }

        [TearDown]
        public void TearDown()
        {
            GameCopyMaker.SearchFolders = GameCopyMaker.WHOLE_PROJECT;
            PlayerSettings.SetPreloadedAssets(preloadedBefore);
            AssetDatabase.DeleteAsset(FOLDER);
        }

        [Test]
        public void NotSetUpWithoutGameCopy()
        {
            Assert.IsFalse(SettingsOnboardingAutoOpen.IsSetUp());
        }

        [Test]
        public void SetUpAfterHookCopy()
        {
            new SettingsScreenMaker().MakeSettingsScreen(FOLDER, GameCopyMaker.SearchFolders);

            Assert.IsTrue(SettingsOnboardingAutoOpen.IsSetUp());
        }

        [Test]
        public void OutsideAssetsRefused()
        {
            Assert.IsNotEmpty(SettingsFolderCheck.WhatIsWrong("Packages/Settings"));
            Assert.IsNotEmpty(SettingsFolderCheck.WhatIsWrong("Assets/../Settings"));
            Assert.IsEmpty(SettingsFolderCheck.WhatIsWrong("Assets/Game/Settings"));
        }
    }
}
