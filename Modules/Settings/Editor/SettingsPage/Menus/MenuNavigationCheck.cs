// The check also looks for the retired AutoVerticalNavigation, so it can say a menu still uses it.
#pragma warning disable CS0618
using AbstractPixel.Core.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Reads whether a Settings menu has navigation, and adds it when it is missing.</summary>
    internal static class MenuNavigationCheck
    {
        // Looks at the menu's own object, its parents and its children, because the script sits on the menu's
        // container in the library's menu and on the menu object itself in hand-made ones.
        internal static MenuNavigation Read(TabController menu)
        {
            if (HasNavigation<AutoSpatialNavigation>(menu))
            {
                return MenuNavigation.Spatial;
            }
            if (HasNavigation<AutoVerticalNavigation>(menu))
            {
                return MenuNavigation.OlderOnly;
            }
            return MenuNavigation.None;
        }

        // Adds AutoSpatialNavigation with Undo. Never removes anything. Does nothing if the menu already has it.
        // For a menu inside a prefab file use FixInPrefabMode: Unity does not allow adding to a prefab asset directly.
        internal static void Fix(TabController menu)
        {
            if (Read(menu) == MenuNavigation.Spatial)
            {
                return;
            }
            Undo.AddComponent<AutoSpatialNavigation>(menu.gameObject);
            EditorUtility.SetDirty(menu.gameObject);
        }

        // Opens the prefab in Prefab Mode and adds the script to the menu object at the same place in the hierarchy, with Undo.
        // Nothing is written to the prefab file: the developer sees the change and saves the prefab the normal way, so the
        // file keeps its IDs. Returns false when the menu was not found or already has navigation.
        internal static bool FixInPrefabMode(string prefabPath, string menuPathInPrefab)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null || AssetDatabase.OpenAsset(prefab) == false)
            {
                return false;
            }
            PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
            if (stage == null)
            {
                return false;
            }
            Transform root = stage.prefabContentsRoot.transform;
            Transform menuObject = menuPathInPrefab.Length == 0 ? root : root.Find(menuPathInPrefab);
            TabController menu = menuObject != null ? menuObject.GetComponent<TabController>() : null;
            if (menu == null || Read(menu) == MenuNavigation.Spatial)
            {
                return false;
            }
            Fix(menu);
            EditorSceneManager.MarkSceneDirty(stage.scene);
            Selection.activeGameObject = menu.gameObject;
            return true;
        }

        private static bool HasNavigation<T>(TabController menu) where T : Component
        {
            return menu.GetComponentInParent<T>(true) != null || menu.GetComponentInChildren<T>(true) != null;
        }
    }
}
