using System;
using System.IO;
using AbstractPixel.Settings.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    /// <summary>"Make a copy": the menu, a Row type and the Registry. Copies are real, never overwrite, never point at library Rows.</summary>
    [Serializable]
    public class MakeCopyTests
    {
        private const string GAME = "Assets/__MakeCopyGame";
        private const string COPIES = "Assets/__MakeCopyCopies";
        private const string LIBRARY_ROWS = "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Prefabs/IndividualPrefabs/";
        private UnityEngine.Object[] preloadedBefore;
        private GameCopy game;

        [SetUp]
        public void MakeGameCopy()
        {
            preloadedBefore = PlayerSettings.GetPreloadedAssets();
            AssetDatabase.DeleteAsset(GAME);
            AssetDatabase.DeleteAsset(COPIES);
            AssetDatabase.CreateFolder("Assets", "__MakeCopyGame");
            AssetDatabase.CreateFolder("Assets", "__MakeCopyCopies");
            GameCopyMaker.SearchFolders = new[] { GAME };
            game = GameCopyMaker.Make(GAME);
        }

        [TearDown]
        public void RemoveCopies()
        {
            GameCopyMaker.SearchFolders = GameCopyMaker.WHOLE_PROJECT;
            PlayerSettings.SetPreloadedAssets(preloadedBefore);
            // The copies nest the game's panel, so they go first.
            AssetDatabase.DeleteAsset(COPIES);
            AssetDatabase.DeleteAsset(GAME);
        }

        private static SettingsMenuRows RowsOf(string menuPath)
        {
            return AssetDatabase.LoadAssetAtPath<GameObject>(menuPath).GetComponent<SettingsMenuRows>();
        }

        [Test]
        public void MenuCopy_IsNewPrefab()
        {
            string copy = MenuCopier.CopyMenu(game.MenuPath, COPIES, "My Menu");

            Assert.AreNotEqual(game.MenuPath, copy);
            StringAssert.StartsWith(COPIES, copy);
            Assert.IsNotNull(RowsOf(copy));
        }

        [Test]
        public void MenuCopy_KeepsGameRows()
        {
            string copy = MenuCopier.CopyMenu(game.MenuPath, COPIES, "My Menu");

            Assert.AreEqual(AssetDatabase.GetAssetPath(RowsOf(game.MenuPath).FloatSliderRow), AssetDatabase.GetAssetPath(RowsOf(copy).FloatSliderRow));
            Assert.AreEqual(AssetDatabase.GetAssetPath(RowsOf(game.MenuPath).ToggleRow), AssetDatabase.GetAssetPath(RowsOf(copy).ToggleRow));
        }

        [Test]
        public void MenuCopy_NoLibraryRows()
        {
            string copy = MenuCopier.CopyMenu(game.MenuPath, COPIES, "My Menu");

            foreach (string dependency in AssetDatabase.GetDependencies(copy, true))
            {
                StringAssert.DoesNotStartWith(LIBRARY_ROWS, dependency);
            }
        }

        [Test]
        public void LibraryMenuCopy_OwnsRows()
        {
            string library = "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Prefabs/BaseSettingsMenu.prefab";
            string first = MenuCopier.CopyMenu(library, COPIES, "Library Menu");
            string second = MenuCopier.CopyMenu(library, COPIES, "Library Menu Two");

            foreach (string menu in new[] { first, second })
            {
                SettingsMenuRows rows = RowsOf(menu);
                foreach (Component row in new Component[] { rows.FloatSliderRow, rows.IntSliderRow, rows.DropdownRow, rows.ToggleRow })
                {
                    StringAssert.StartsWith(COPIES, AssetDatabase.GetAssetPath(row));
                }
            }
            Assert.AreEqual(AssetDatabase.GetAssetPath(RowsOf(first).ToggleRow), AssetDatabase.GetAssetPath(RowsOf(second).ToggleRow));
            Assert.AreEqual(6, Directory.GetFiles(COPIES, "*.prefab").Length);
        }

        [Test]
        public void SecondCopy_NewName()
        {
            string first = MenuCopier.CopyMenu(game.MenuPath, COPIES, "My Menu");
            byte[] firstBytes = File.ReadAllBytes(first);

            string second = MenuCopier.CopyMenu(game.MenuPath, COPIES, "My Menu");

            Assert.AreNotEqual(first, second);
            CollectionAssert.AreEqual(firstBytes, File.ReadAllBytes(first));
        }

        [Test]
        public void RowCopy_UpdatesSlot()
        {
            string menuCopy = MenuCopier.CopyMenu(game.MenuPath, COPIES, "My Menu");
            string gameRow = AssetDatabase.GetAssetPath(RowsOf(game.MenuPath).FloatSliderRow);

            string rowCopy = MenuCopier.CopyRow(gameRow, COPIES, "Big Slider", menuCopy);

            Assert.AreNotEqual(gameRow, rowCopy);
            Assert.AreEqual(rowCopy, AssetDatabase.GetAssetPath(RowsOf(menuCopy).FloatSliderRow));
            Assert.AreEqual(gameRow, AssetDatabase.GetAssetPath(RowsOf(game.MenuPath).FloatSliderRow));
        }

        [Test]
        public void RowCopy_LeavesOtherSlots()
        {
            string menuCopy = MenuCopier.CopyMenu(game.MenuPath, COPIES, "My Menu");
            string gameRow = AssetDatabase.GetAssetPath(RowsOf(game.MenuPath).FloatSliderRow);

            MenuCopier.CopyRow(gameRow, COPIES, "Big Slider", menuCopy);

            Assert.AreEqual(AssetDatabase.GetAssetPath(RowsOf(game.MenuPath).ToggleRow), AssetDatabase.GetAssetPath(RowsOf(menuCopy).ToggleRow));
        }

        [Test]
        public void RegistryCopy_IsSecond()
        {
            RegistryCopyResult result = RegistryCopier.Copy(game.RegistryPath, COPIES, "Second Registry");

            Assert.AreNotEqual(game.RegistryPath, result.Path);
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SettingsRegistry>(result.Path));
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SettingsRegistry>(game.RegistryPath));
        }

        [Test]
        public void RegistryCopy_Warns()
        {
            RegistryCopyResult result = RegistryCopier.Copy(game.RegistryPath, COPIES, "Second Registry");

            Assert.IsTrue(result.PreloadedStillPointsAtOriginal);
            StringAssert.Contains("Preloaded Assets", result.Warning);
        }

        [Test]
        public void CleanRegistry_NoDupes()
        {
            SettingsRegistry registry = AssetDatabase.LoadAssetAtPath<SettingsRegistry>(game.RegistryPath);

            Assert.AreEqual(0, SaveKeyCheck.Duplicates(registry).Count);
        }

        [Test]
        public void TwoFovSettings_AreFlagged()
        {
            SettingsRegistry registry = ScriptableObject.CreateInstance<SettingsRegistry>();
            SettingsCategoryGroup group = new SettingsCategoryGroup();
            group.Settings.Add(new FOVSetting());
            group.Settings.Add(new FOVSetting());
            registry.AllSettingsList.Add(group);

            CollectionAssert.Contains(SaveKeyCheck.Duplicates(registry), "FOVSetting");
        }

        [Test]
        public void PageProblemText()
        {
            SettingsRegistry registry = ScriptableObject.CreateInstance<SettingsRegistry>();
            SettingsCategoryGroup group = new SettingsCategoryGroup();
            group.Settings.Add(new FOVSetting());
            registry.AllSettingsList.Add(group);
            Assert.IsNull(SaveKeyCheck.PageProblem(registry));

            group.Settings.Add(new FOVSetting());

            StringAssert.Contains("FOVSetting", SaveKeyCheck.PageProblem(registry));
            StringAssert.Contains("overwrite", SaveKeyCheck.PageProblem(registry));
        }

        [Test]
        public void SameKey_CannotBeAdded()
        {
            SettingsRegistry registry = ScriptableObject.CreateInstance<SettingsRegistry>();
            SettingsCategoryGroup group = new SettingsCategoryGroup();
            group.Settings.Add(new FOVSetting());
            registry.AllSettingsList.Add(group);

            Assert.IsFalse(SaveKeyCheck.CanAdd(registry, new FOVSetting(), out string why));
            StringAssert.Contains("FOVSetting", why);
        }
    }
}
