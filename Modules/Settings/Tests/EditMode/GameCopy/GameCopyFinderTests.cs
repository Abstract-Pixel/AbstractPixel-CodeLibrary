using AbstractPixel.Settings.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    /// <summary>Both onboardings (Create Settings and game management's) find one Game Copy and never make a second.</summary>
    internal class GameCopyFinderTests
    {
        private const string FIRST = "Assets/__GameCopyFinderFirst";
        private const string SECOND = "Assets/__GameCopyFinderSecond";
        private Object[] preloadedBefore;

        [SetUp]
        public void SetUp()
        {
            preloadedBefore = PlayerSettings.GetPreloadedAssets();
            AssetDatabase.DeleteAsset(FIRST);
            AssetDatabase.DeleteAsset(SECOND);
            AssetDatabase.CreateFolder("Assets", "__GameCopyFinderFirst");
            AssetDatabase.CreateFolder("Assets", "__GameCopyFinderSecond");
            GameCopyMaker.SearchFolders = new[] { FIRST, SECOND };
        }

        [TearDown]
        public void TearDown()
        {
            GameCopyMaker.SearchFolders = GameCopyMaker.WHOLE_PROJECT;
            PlayerSettings.SetPreloadedAssets(preloadedBefore);
            AssetDatabase.DeleteAsset(FIRST);
            AssetDatabase.DeleteAsset(SECOND);
        }

        [Test]
        public void NothingFoundWhenNoCopy()
        {
            Assert.IsNull(GameCopyMaker.FindAnywhere());
        }

        [Test]
        public void FindsCopyInAnyFolder()
        {
            GameCopyMaker.Make(FIRST);

            GameCopy found = GameCopyMaker.FindAnywhere();

            Assert.IsNotNull(found);
            StringAssert.StartsWith(FIRST, found.MenuPath);
            StringAssert.StartsWith(FIRST, found.RegistryPath);
        }

        [Test]
        public void NoCopyInSecondFolder()
        {
            GameCopy first = GameCopyMaker.Make(FIRST);

            GameCopy second = GameCopyMaker.Make(SECOND);

            Assert.IsTrue(second.WasAlreadyThere);
            Assert.AreEqual(first.MenuPath, second.MenuPath);
            Assert.AreEqual(0, AssetDatabase.FindAssets("", new[] { SECOND }).Length);
        }

        [Test]
        public void HookCopyIsMarked()
        {
            new SettingsScreenMaker().MakeSettingsScreen(FIRST, GameCopyMaker.SearchFolders);

            Assert.IsTrue(GameCopyMaker.FindAnywhere().MadeByGameManagement);
        }

        [Test]
        public void HookFindsExistingCopy()
        {
            GameCopy made = GameCopyMaker.Make(FIRST);

            string found = new SettingsScreenMaker().FindSettingsScreen();

            Assert.AreEqual(made.MenuPath, found);
            Assert.IsFalse(GameCopyMaker.FindAnywhere().MadeByGameManagement);
        }
    }
}
