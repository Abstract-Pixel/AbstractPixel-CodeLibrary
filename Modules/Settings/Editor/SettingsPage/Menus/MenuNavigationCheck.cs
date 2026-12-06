// The check also looks for the retired AutoVerticalNavigation, so it can say a menu still uses it.
#pragma warning disable CS0618
using AbstractPixel.Core.UI;
using UnityEditor;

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
        internal static void Fix(TabController menu)
        {
            if (Read(menu) == MenuNavigation.Spatial)
            {
                return;
            }
            Undo.AddComponent<AutoSpatialNavigation>(menu.gameObject);
            EditorUtility.SetDirty(menu.gameObject);
        }

        private static bool HasNavigation<T>(TabController menu) where T : UnityEngine.Component
        {
            return menu.GetComponentInParent<T>(true) != null || menu.GetComponentInChildren<T>(true) != null;
        }
    }
}
