// The older navigation is obsolete on purpose; these tests build menus that still carry it.
#pragma warning disable CS0618
using System;
using AbstractPixel.Core.UI;
using AbstractPixel.Settings.Editor;
using NUnit.Framework;
using UnityEditor;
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
    }
}
