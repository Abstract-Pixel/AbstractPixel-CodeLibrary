using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Card 5 "Your own look": the game's Settings Menu prefab and Fill Rows on every tab of it.
    /// The two Copy buttons stay greyed until the copy window ticket (18) lands.
    /// </summary>
    internal static class OwnLookCard
    {
        private const string LATER_TOOLTIP = "Comes in the copy window ticket.";

        // Remembered while the Editor is open, so a menu picked by hand survives the page rebuilding itself.
        private static GameObject pickedMenu;

        internal static VisualElement Create()
        {
            VisualElement section = PageParts.Section("5. Your own look", "Copies of the menu and its Rows that you can restyle.", out VisualElement card);
            ObjectField menuField = new ObjectField("Settings Menu");
            menuField.objectType = typeof(GameObject);
            menuField.allowSceneObjects = false;
            menuField.tooltip = "Your Settings Menu prefab. The Settings setup fills this in for you.";
            menuField.value = MenuOrGameCopy();
            menuField.RegisterValueChangedCallback(change => pickedMenu = change.newValue as GameObject);
            card.Add(menuField);
            card.Add(PageParts.Hint("Your copy of the menu and its Rows. Restyle them freely: the library never changes your copies."));
            VisualElement buttons = PageParts.ButtonLine();
            buttons.Add(LaterButton("Copy the menu"));
            buttons.Add(LaterButton("Copy a Row type"));
            Button fill = PageParts.LeftButton("Fill Rows on every tab", () => FillEveryTab(menuField.value as GameObject));
            fill.tooltip = "Makes one Row per Enabled Setting on every tab of the menu. Rows already there are kept.";
            buttons.Add(fill);
            card.Add(buttons);
            return section;
        }

        private static Button LaterButton(string text)
        {
            Button button = PageParts.LaterButton(text);
            button.tooltip = LATER_TOOLTIP;
            return button;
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

        private static void FillEveryTab(GameObject menu)
        {
            if (menu == null)
            {
                Debug.LogError("[Settings] Fill Rows on every tab has no Settings Menu. Run the Settings setup (Open Settings setup on card 1), or drag your menu prefab into the Settings Menu field on card 5.");
                return;
            }
            SettingsRegistry registry = SettingsRegistryLookup.Find();
            if (registry == null)
            {
                Debug.LogError("[Settings] Fill Rows on every tab found no Settings Registry. Run the Settings setup first (Open Settings setup on card 1).");
                return;
            }
            string path = AssetDatabase.GetAssetPath(menu);
            int added = RowFiller.FillEveryTabOfPrefab(path, registry);
            if (added < 0)
            {
                Debug.LogError($"[Settings] '{path}' has no Settings Menu Rows, so it is not a Settings Menu. Pick the menu prefab the Settings setup made.", menu);
                return;
            }
            Debug.Log($"[Settings] Fill Rows on every tab added {added} Row(s) to '{path}'.", menu);
        }
    }
}
