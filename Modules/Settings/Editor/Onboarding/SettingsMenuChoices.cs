using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// What the setup's "Where the menu goes" and "How players move" steps change on the Settings Menu copy: who opens it
    /// (game management or the developer's own button) and which inputs work on it.
    /// </summary>
    internal static class SettingsMenuChoices
    {
        private const string CANCEL_KEYBOARD_FIELD = "cancelWithKeyboard";
        private const string CANCEL_GAMEPAD_FIELD = "cancelWithGamepad";
        private const string MOUSE_FIELD = "mouseWorks";

        /// <summary>Changes the menu object in memory. Returns false when it has no Settings Menu Opener, so the caller can say so.</summary>
        internal static bool Apply(GameObject menu, MenuInputChoice choice)
        {
            SettingsMenuOpener opener = menu.GetComponentInChildren<SettingsMenuOpener>(true);
            if (opener == null)
            {
                return false;
            }
            // Game management opens and closes the menu itself, so the opener stays out of its way.
            opener.enabled = !choice.GameManagementOpensMenu;
            SerializedObject openerData = new SerializedObject(opener);
            openerData.FindProperty(CANCEL_KEYBOARD_FIELD).boolValue = choice.Keyboard;
            openerData.FindProperty(CANCEL_GAMEPAD_FIELD).boolValue = choice.Controller;
            openerData.FindProperty(MOUSE_FIELD).boolValue = choice.Mouse;
            openerData.ApplyModifiedPropertiesWithoutUndo();
            return true;
        }

        /// <summary>Applies the choices to the menu prefab on disk. Returns false when the prefab has no Settings Menu Opener.</summary>
        internal static bool ApplyToPrefab(string menuPath, MenuInputChoice choice)
        {
            GameObject contents = PrefabUtility.LoadPrefabContents(menuPath);
            try
            {
                bool found = Apply(contents, choice);
                if (found)
                {
                    PrefabUtility.SaveAsPrefabAsset(contents, menuPath);
                }
                return found;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(contents);
            }
        }
    }
}
