// The older navigation is obsolete on purpose; these tests build menus that still carry it.
#pragma warning disable CS0618
using System;
using AbstractPixel.Core.UI;
using AbstractPixel.Settings.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    [Serializable]
    public class MenuNavigationCheckTests
    {
        private GameObject root;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("Test menu root");
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(root);
        }

        private TabController MakeMenu()
        {
            GameObject menuObject = new GameObject("Test menu");
            menuObject.transform.SetParent(root.transform);
            return menuObject.AddComponent<TabController>();
        }

        [Test]
        public void NoScript_IsNone()
        {
            Assert.AreEqual(MenuNavigation.None, MenuNavigationCheck.Read(MakeMenu()));
        }

        [Test]
        public void SpatialOnParent_IsSpatial()
        {
            TabController menu = MakeMenu();
            root.AddComponent<AutoSpatialNavigation>();

            Assert.AreEqual(MenuNavigation.Spatial, MenuNavigationCheck.Read(menu));
        }

        [Test]
        public void SpatialOnChild_IsSpatial()
        {
            TabController menu = MakeMenu();
            GameObject child = new GameObject("Panel");
            child.transform.SetParent(menu.transform);
            child.AddComponent<AutoSpatialNavigation>();

            Assert.AreEqual(MenuNavigation.Spatial, MenuNavigationCheck.Read(menu));
        }

        [Test]
        public void OlderScriptOnly_IsOlder()
        {
            TabController menu = MakeMenu();
            menu.gameObject.AddComponent<AutoVerticalNavigation>();

            Assert.AreEqual(MenuNavigation.OlderOnly, MenuNavigationCheck.Read(menu));
        }

        [Test]
        public void Fix_AddsAndKeepsOlder()
        {
            TabController menu = MakeMenu();
            menu.gameObject.AddComponent<AutoVerticalNavigation>();

            MenuNavigationCheck.Fix(menu);

            Assert.AreEqual(MenuNavigation.Spatial, MenuNavigationCheck.Read(menu));
            Assert.IsNotNull(menu.GetComponent<AutoVerticalNavigation>(), "Fix only adds; it never removes a component.");
        }

        [Test]
        public void Fix_WhenWorking_AddsNone()
        {
            TabController menu = MakeMenu();
            root.AddComponent<AutoSpatialNavigation>();

            MenuNavigationCheck.Fix(menu);

            Assert.AreEqual(1, root.GetComponentsInChildren<AutoSpatialNavigation>(true).Length);
        }

        [Test]
        public void Fix_CanBeUndone()
        {
            TabController menu = MakeMenu();
            Undo.IncrementCurrentGroup();

            MenuNavigationCheck.Fix(menu);
            Undo.PerformUndo();

            Assert.AreEqual(MenuNavigation.None, MenuNavigationCheck.Read(menu));
        }

        private const string TEMP_PREFAB = "Assets/MenuNavigationCheckTemp.prefab";

        private TabController MakePrefabMenu()
        {
            MakeMenu();
            PrefabUtility.SaveAsPrefabAsset(root, TEMP_PREFAB);
            return AssetDatabase.LoadAssetAtPath<GameObject>(TEMP_PREFAB).GetComponentInChildren<TabController>(true);
        }

        [Test]
        public void PrefabMode_AddsInStage()
        {
            MakePrefabMenu();
            try
            {
                bool added = MenuNavigationCheck.FixInPrefabMode(TEMP_PREFAB, "Test menu");

                Assert.IsTrue(added);
                PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
                TabController inStage = stage.prefabContentsRoot.GetComponentInChildren<TabController>(true);
                Assert.AreEqual(MenuNavigation.Spatial, MenuNavigationCheck.Read(inStage));
                TabController onDisk = AssetDatabase.LoadAssetAtPath<GameObject>(TEMP_PREFAB).GetComponentInChildren<TabController>(true);
                Assert.AreEqual(MenuNavigation.None, MenuNavigationCheck.Read(onDisk));
            }
            finally
            {
                LeavePrefabMode();
                AssetDatabase.DeleteAsset(TEMP_PREFAB);
            }
        }

        [Test]
        public void PrefabMode_WrongPath()
        {
            MakePrefabMenu();
            try
            {
                Assert.IsFalse(MenuNavigationCheck.FixInPrefabMode(TEMP_PREFAB, "No such object"));
            }
            finally
            {
                LeavePrefabMode();
                AssetDatabase.DeleteAsset(TEMP_PREFAB);
            }
        }

        // Drops the change so Unity does not ask to save when the stage closes.
        private static void LeavePrefabMode()
        {
            PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
            if (stage != null)
            {
                stage.ClearDirtiness();
                StageUtility.GoToMainStage();
            }
        }
    }
}
