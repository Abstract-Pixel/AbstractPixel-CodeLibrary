using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace AbstractPixel.Settings.PlayModeTests
{
    /// <summary>The menu shows only the panel of the current tab, however the panels were saved in the scene.</summary>
    internal class TabPanelVisibilityTests
    {
        private GameObject root;
        private readonly List<GameObject> panels = new List<GameObject>();
        private List<TabController.TabData> tabs;

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(root);
            panels.Clear();
            tabs = null;
        }

        [UnityTest]
        public IEnumerator SavedAllOn_OnePanelShows()
        {
            yield return OpenMenuAndCountPanels(true);
        }

        [UnityTest]
        public IEnumerator SavedAllOff_OnePanelShows()
        {
            yield return OpenMenuAndCountPanels(false);
        }

        private IEnumerator OpenMenuAndCountPanels(bool _panelsSavedOn)
        {
            TabController controller = BuildMenu(_panelsSavedOn);
            controller.gameObject.SetActive(true);
            yield return null;

            Assert.AreEqual(1, CountShownPanels(), "Only the panel of the current tab may be shown.");
            Assert.IsTrue(panels[0].GetComponent<TabPanel>().IsShown, "The first tab is the current tab the first time the menu opens.");
        }

        [UnityTest]
        public IEnumerator SwitchingTabs_NeverTurnsAnObjectOnOrOff()
        {
            TabController controller = BuildMenu(false);
            controller.gameObject.SetActive(true);
            yield return null;

            controller.OnTabSelected(tabs[2]);
            yield return null;
            yield return null;

            foreach (GameObject panel in panels)
            {
                Assert.IsTrue(panel.activeSelf, "Panels stay active so the Editor Hierarchy does not redraw on every tab switch.");
            }
            Assert.AreEqual(1, CountShownPanels(), "Only the panel of the new tab may be shown.");
            Assert.IsTrue(panels[2].GetComponent<TabPanel>().IsShown);
        }

        private int CountShownPanels()
        {
            int count = 0;
            foreach (GameObject panel in panels)
            {
                if (panel.GetComponent<TabPanel>().IsShown)
                {
                    count++;
                }
            }
            return count;
        }

        private TabController BuildMenu(bool _panelsSavedOn)
        {
            root = new GameObject("Tab menu test");
            root.SetActive(false);
            TabController controller = root.AddComponent<TabController>();
            tabs = new List<TabController.TabData>();
            for (int index = 0; index < 3; index++)
            {
                tabs.Add(BuildTab(_panelsSavedOn));
            }
            typeof(TabController).GetField("allTabsList", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(controller, tabs);
            return controller;
        }

        private TabController.TabData BuildTab(bool _panelOn)
        {
            GameObject buttonObject = new GameObject("Tab button", typeof(RectTransform));
            buttonObject.transform.SetParent(root.transform);
            TabButton tabButton = buttonObject.AddComponent<TabButton>();
            typeof(TabButton).GetField("tabButton", BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(tabButton, buttonObject.GetComponent<Button>());

            GameObject panelObject = new GameObject("Tab panel", typeof(RectTransform));
            panelObject.transform.SetParent(root.transform);
            TabPanel tabPanel = panelObject.AddComponent<TabPanel>();
            typeof(TabPanel).GetField("panelCanvasGroup", BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(tabPanel, panelObject.GetComponent<CanvasGroup>());
            panelObject.SetActive(_panelOn);
            panels.Add(panelObject);

            TabController.TabData tab = new TabController.TabData();
            tab.TabButton = tabButton;
            tab.TabPanel = tabPanel;
            return tab;
        }
    }
}
