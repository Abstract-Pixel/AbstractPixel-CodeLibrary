using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Finds every Settings menu (a TabController) in the open scenes and, when asked, in the prefabs of Assets.</summary>
    internal static class SettingsMenuFinder
    {
        internal static List<TabController> InOpenScenes()
        {
            List<TabController> menus = new List<TabController>();
#if UNITY_6000_7_OR_NEWER
            TabController[] found = Object.FindObjectsByType<TabController>(FindObjectsInactive.Include);
#else
            TabController[] found = Object.FindObjectsByType<TabController>(FindObjectsInactive.Include, FindObjectsSortMode.None);
#endif
            foreach (TabController menu in found)
            {
                // Prefab assets opened in the Prefab Stage are listed by the prefab scan, not twice.
                if (menu.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(menu))
                {
                    menus.Add(menu);
                }
            }
            return menus;
        }

        // Loads every prefab under Assets, so the card runs it only when the developer asks.
        internal static List<TabController> InPrefabs()
        {
            List<TabController> menus = new List<TabController>();
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                if (prefab != null)
                {
                    menus.AddRange(prefab.GetComponentsInChildren<TabController>(true));
                }
            }
            return menus;
        }
    }
}
