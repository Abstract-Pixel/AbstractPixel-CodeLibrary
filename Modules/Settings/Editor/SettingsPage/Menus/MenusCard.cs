using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Card 3 "Menus with keyboard and controller": one line per Settings menu, and Fix navigation for the ones that lack it.</summary>
    // The prefab scan result is kept on purpose; Unity must not clear it.
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class MenusCard
    {
        // The prefab scan loads every prefab, so it runs on a click and the result stays until the next click.
        private static List<TabController> prefabMenus;

        internal static VisualElement Create(System.Action rebuild)
        {
            VisualElement section = PageParts.Section("3. Menus with keyboard and controller", "Checks that every Settings menu can be used without a mouse.", SettingsDocTopics.NAVIGATION, out VisualElement card);
            List<TabController> menus = SettingsMenuFinder.InOpenScenes();
            if (prefabMenus != null)
            {
                menus.AddRange(prefabMenus);
            }
            if (menus.Count == 0)
            {
                card.Add(PageParts.Hint("No Settings menu in the open scenes. Open the scene with your menu, or look in the prefabs."));
            }
            foreach (TabController menu in menus)
            {
                // A listed prefab can be deleted or reimported after the scan; its entry is then a destroyed object.
                if (menu != null)
                {
                    card.Add(MenuLine(menu, rebuild));
                }
            }
            VisualElement buttons = PageParts.ButtonLine();
            Button lookInPrefabs = PageParts.LeftButton("Look in prefabs", () => LookInPrefabs(rebuild));
            lookInPrefabs.tooltip = "Loads every prefab in Assets to find Settings menus. It can take a moment in a big project.";
            buttons.Add(lookInPrefabs);
            Button fill = PageParts.LeftButton("Fill Rows on every tab", () => OwnLookCard.FillEveryTabOfCurrentMenu());
            fill.tooltip = "Makes one Row per Enabled Setting on every tab of your Settings Menu prefab (card 5). Rows already there are kept.";
            buttons.Add(fill);
            card.Add(buttons);
            card.Add(PageParts.Hint("The Settings setup and Fill Rows add navigation for you. This only catches menus made by hand."));
            return section;
        }

        private static VisualElement MenuLine(TabController menu, System.Action rebuild)
        {
            string name = MenuName(menu);
            MenuNavigation navigation = MenuNavigationCheck.Read(menu);
            if (navigation == MenuNavigation.Spatial)
            {
                return PageParts.StatusLine(true, name + " moves with arrows, D-pad and stick.");
            }
            string problem = navigation == MenuNavigation.OlderOnly
                ? name + " uses the retired AutoVerticalNavigation. It still works, but Fix navigation adds the new AutoSpatialNavigation."
                : name + " has no navigation, so a controller cannot use it.";
            HelpBox box = new HelpBox(problem, HelpBoxMessageType.Warning);
            box.AddToClassList("gm-problem");
            VisualElement actions = new VisualElement();
            actions.AddToClassList("gm-help-actions");
            Button fix = new Button(() => FixNavigation(menu, rebuild));
            fix.text = "Fix navigation";
            fix.tooltip = "Adds AutoSpatialNavigation to the menu. Undo works. Nothing is removed.";
            actions.Add(fix);
            Button show = new Button(() => Show(menu));
            show.text = "Show";
            show.tooltip = "Selects the menu so you can see it.";
            actions.Add(show);
            box.Add(actions);
            return box;
        }

        // Named by the menu's root object (the whole menu), not by the object the Tab Controller sits on.
        private static string MenuName(TabController menu)
        {
            string place = IsInPrefabFile(menu) ? AssetDatabase.GetAssetPath(menu.gameObject) : menu.gameObject.scene.name;
            return "'" + menu.transform.root.name + "' (" + place + ")";
        }

        private static bool IsInPrefabFile(TabController menu)
        {
            return EditorUtility.IsPersistent(menu);
        }

        private static void FixNavigation(TabController menu, System.Action rebuild)
        {
            if (IsInPrefabFile(menu))
            {
                FixInPrefabMode(menu, rebuild);
                return;
            }
            MenuNavigationCheck.Fix(menu);
            EditorSceneManager.MarkSceneDirty(menu.gameObject.scene);
            rebuild();
        }

        private static void FixInPrefabMode(TabController menu, System.Action rebuild)
        {
            string prefabPath = AssetDatabase.GetAssetPath(menu.gameObject);
            bool added = MenuNavigationCheck.FixInPrefabMode(prefabPath, PathFromRoot(menu.transform));
            Debug.Log("[Settings] " + (added
                ? "Opened in Prefab Mode: save the prefab to keep the fix. (" + prefabPath + ")"
                : "Nothing changed in " + prefabPath + ": the menu was not found or already has navigation."));
            prefabMenus = SettingsMenuFinder.InPrefabs();
            rebuild();
        }

        private static string PathFromRoot(Transform menuObject)
        {
            string path = "";
            for (Transform node = menuObject; node.parent != null; node = node.parent)
            {
                path = path.Length == 0 ? node.name : node.name + "/" + path;
            }
            return path;
        }

        private static void Show(TabController menu)
        {
            Selection.activeObject = menu.gameObject;
            EditorGUIUtility.PingObject(menu.gameObject);
        }

        private static void LookInPrefabs(System.Action rebuild)
        {
            prefabMenus = SettingsMenuFinder.InPrefabs();
            rebuild();
        }
    }
}
