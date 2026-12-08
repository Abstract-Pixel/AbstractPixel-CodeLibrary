using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Card 5 "Your own look": the game's Settings Menu prefab and Fill Rows on every tab of it.
    /// The two Copy buttons open the Make a copy window.
    /// </summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    internal static class OwnLookCard
    {
        // Remembered while the Editor is open, so a menu picked by hand survives the page rebuilding itself.
        private static GameObject pickedMenu;

        internal static VisualElement Create()
        {
            VisualElement section = PageParts.Section("5. Your own look", "Copies of the menu and its Rows that you can restyle.", SettingsDocTopics.MAKE_A_COPY, out VisualElement card);
            ObjectField menuField = new ObjectField("Settings Menu");
            menuField.objectType = typeof(GameObject);
            menuField.allowSceneObjects = false;
            menuField.tooltip = "Your Settings Menu prefab. The Settings setup fills this in for you.";
            menuField.value = MenuOrGameCopy();
            menuField.RegisterValueChangedCallback(change => pickedMenu = change.newValue as GameObject);
            card.Add(menuField);
            card.Add(PageParts.Hint("Your copy of the menu and its Rows. Restyle them freely: the library never changes your copies."));
            VisualElement buttons = PageParts.ButtonLine();
            buttons.Add(CopyButton("Copy the menu", () => OpenCopy(menuField.value as GameObject, CopyKind.Menu)));
            buttons.Add(CopyButton("Copy a Row type", () => OpenCopy(menuField.value as GameObject, CopyKind.RowType)));
            Button fill = PageParts.LeftButton("Fill Rows on every tab", () => FillEveryTab(menuField.value as GameObject));
            fill.tooltip = "Makes one Row per Enabled Setting on every tab of the menu. Rows already there are kept.";
            buttons.Add(fill);
            card.Add(buttons);
            return section;
        }

        /// <summary>The menu the page uses from now on, for example the copy that was just made.</summary>
        internal static void PickMenu(GameObject menu)
        {
            pickedMenu = menu;
            SettingsPageProvider.QueueRebuild();
        }

        /// <summary>The menu card 5 is using, or null when there is none yet.</summary>
        internal static GameObject CurrentMenu()
        {
            return MenuOrGameCopy();
        }

        private static Button CopyButton(string text, System.Action clicked)
        {
            Button button = PageParts.LeftButton(text, clicked);
            button.tooltip = "Opens the Make a copy window. Your copies are real copies: the library never changes them.";
            return button;
        }

        private static void OpenCopy(GameObject menu, CopyKind kind)
        {
            if (menu == null)
            {
                Debug.LogError("[Settings] Make a copy has no Settings Menu. Run the Settings setup (Open Settings setup on card 1), or drag your menu prefab into the Settings Menu field on card 5.");
                return;
            }
            CopyRequest request = new CopyRequest();
            request.Kind = kind;
            request.SourcePath = AssetDatabase.GetAssetPath(menu);
            request.MenuPath = request.SourcePath;
            MakeCopyWindow.Open(request);
        }

        private static GameObject MenuOrGameCopy()
        {
            if (pickedMenu != null)
            {
                return pickedMenu;
            }
            GameCopy copy = GameCopyMaker.FindAnywhere();
            if (copy == null)
            {
                return null;
            }
            return AssetDatabase.LoadAssetAtPath<GameObject>(copy.MenuPath);
        }

        /// <summary>Fill Rows on every tab of the menu card 5 is using. Logs what happened; false when nothing could be filled.</summary>
        internal static bool FillEveryTabOfCurrentMenu()
        {
            return FillEveryTab(MenuOrGameCopy());
        }

        private static bool FillEveryTab(GameObject menu)
        {
            if (menu == null)
            {
                Debug.LogError("[Settings] Fill Rows on every tab has no Settings Menu. Run the Settings setup (Open Settings setup on card 1), or drag your menu prefab into the Settings Menu field on card 5.");
                return false;
            }
            SettingsRegistry registry = SettingsRegistryLookup.Find();
            if (registry == null)
            {
                Debug.LogError("[Settings] Fill Rows on every tab found no Settings Registry. Run the Settings setup first (Open Settings setup on card 1).");
                return false;
            }
            string path = AssetDatabase.GetAssetPath(menu);
            int added = RowFiller.FillEveryTabOfPrefab(path, registry, false);
            if (added < 0)
            {
                Debug.LogError($"[Settings] '{path}' has no Settings Menu Rows, so it is not a Settings Menu. Pick the menu prefab the Settings setup made.", menu);
                return false;
            }
            Debug.Log($"[Settings] Fill Rows on every tab added {added} Row(s) to '{path}'.", menu);
            return true;
        }
    }
}
