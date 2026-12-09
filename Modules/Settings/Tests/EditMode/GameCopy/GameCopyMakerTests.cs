using AbstractPixel.Settings.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    internal class GameCopyMakerTests
    {
        private const string FOLDER = "Assets/__GameCopyMakerTest";
        private Object[] preloadedBefore;

        [SetUp]
        public void SetUp()
        {
            preloadedBefore = PlayerSettings.GetPreloadedAssets();
            AssetDatabase.DeleteAsset(FOLDER);
            AssetDatabase.CreateFolder("Assets", "__GameCopyMakerTest");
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
        public void CopiesAllIntoFolder()
        {
            GameCopy copy = GameCopyMaker.Make(FOLDER);

            Assert.IsTrue(copy.RegistryPath.StartsWith(FOLDER));
            Assert.IsTrue(copy.MenuPath.StartsWith(FOLDER));
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SettingsRegistry>(copy.RegistryPath));
            GameObject menu = AssetDatabase.LoadAssetAtPath<GameObject>(copy.MenuPath);
            Assert.IsNotNull(menu.transform.Find("Content"));
        }

        [Test]
        public void FolderWithTrailingSlash_StillMakesTheFilesInsideIt()
        {
            GameCopy copy = GameCopyMaker.Make(FOLDER + "/");

            Assert.AreEqual(FOLDER + "/Settings Registry.asset", copy.RegistryPath);
            Assert.AreEqual(FOLDER + "/Settings Menu.prefab", copy.MenuPath);
            Assert.IsTrue(AssetDatabase.IsValidFolder(FOLDER + "/Rows"));
        }

        [Test]
        public void MenuPointsAtCopies()
        {
            GameCopy copy = GameCopyMaker.Make(FOLDER);

            SettingsMenuRows rows = AssetDatabase.LoadAssetAtPath<GameObject>(copy.MenuPath).GetComponent<SettingsMenuRows>();
            AssertInFolder(rows.FloatSliderRow);
            AssertInFolder(rows.IntSliderRow);
            AssertInFolder(rows.DropdownRow);
            AssertInFolder(rows.ToggleRow);
            SettingDescriptionPanel description = AssetDatabase.LoadAssetAtPath<GameObject>(copy.MenuPath).GetComponentInChildren<SettingDescriptionPanel>(true);
            GameObject source = PrefabUtility.GetCorrespondingObjectFromSource(description.gameObject);
            Assert.IsNotNull(source, "The menu's description panel should be an instance of the copied description panel.");
            StringAssert.StartsWith(FOLDER, AssetDatabase.GetAssetPath(source));
        }

        [Test]
        public void RegistryIsPreloaded()
        {
            GameCopy copy = GameCopyMaker.Make(FOLDER);

            SettingsRegistry registry = AssetDatabase.LoadAssetAtPath<SettingsRegistry>(copy.RegistryPath);
            CollectionAssert.Contains(PlayerSettings.GetPreloadedAssets(), registry);
        }

        [Test]
        public void SecondPressMakesNothing()
        {
            GameCopy first = GameCopyMaker.Make(FOLDER);
            int filesAfterFirst = AssetDatabase.FindAssets("", new[] { FOLDER }).Length;

            GameCopy second = GameCopyMaker.Make(FOLDER);

            Assert.IsTrue(second.WasAlreadyThere);
            Assert.AreEqual(first.MenuPath, second.MenuPath);
            Assert.AreEqual(filesAfterFirst, AssetDatabase.FindAssets("", new[] { FOLDER }).Length);
        }

        [Test]
        public void CopyHasEmptyControlsTab()
        {
            GameCopy copy = GameCopyMaker.Make(FOLDER);

            TabPanel controls = ControlsTabTests.ControlsPanel(AssetDatabase.LoadAssetAtPath<GameObject>(copy.MenuPath));
            Assert.IsNotNull(controls.transform.Find(ControlsTabTests.CONTROLS_CONTENT));
        }

        private static void AssertInFolder(Component row)
        {
            Assert.IsNotNull(row);
            StringAssert.StartsWith(FOLDER, AssetDatabase.GetAssetPath(row));
        }
    }
}
