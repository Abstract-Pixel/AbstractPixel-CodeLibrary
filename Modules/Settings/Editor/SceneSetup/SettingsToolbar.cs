#if UNITY_6000_3_OR_NEWER
using UnityEditor;
using UnityEditor.Toolbars;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>The "Settings" dropdown on Unity's main toolbar, right after Play, Pause and Step.</summary>
    internal static class SettingsToolbar
    {
        internal const string ELEMENT_PATH = "Abstract Pixel/Settings";
        private const string SETTINGS_PAGE = "Project/Abstract Pixel/Settings";

        [MainToolbarElement(ELEMENT_PATH, defaultDockPosition = MainToolbarDockPosition.Middle, defaultDockIndex = 1)]
        public static MainToolbarElement CreateDropdown()
        {
            MainToolbarContent content = new MainToolbarContent("Settings", null, "Settings: set up scenes and open the Settings Page");
            return new MainToolbarDropdown(content, ShowMenu);
        }

        private static void ShowMenu(Rect buttonRect)
        {
            GenericMenu menu = new GenericMenu();
            menu.AddItem(new GUIContent("Set up scenes on save"), SceneSetupSwitch.SetUpOnSave, ToggleSetUpOnSave);
            // Greyed when the open scene already has every part, so a click that would do nothing is not offered.
            int missing = SceneSetupRunner.MissingInOpenScene();
            if (missing == 0)
            {
                menu.AddDisabledItem(new GUIContent("This scene is set up"));
            }
            else
            {
                string label = missing > 0 ? "Set up this scene now (" + missing + " missing)" : "Set up this scene now";
                menu.AddItem(new GUIContent(label), false, SceneSetupRunner.SetUpOpenScene);
            }
            menu.AddItem(new GUIContent("Open the Settings Page"), false, OpenSettingsPage);
            menu.DropDown(buttonRect);
        }

        private static void ToggleSetUpOnSave()
        {
            SceneSetupSwitch.SetUpOnSave = !SceneSetupSwitch.SetUpOnSave;
            SettingsPageProvider.QueueRebuild();
        }

        private static void OpenSettingsPage()
        {
            SettingsService.OpenProjectSettings(SETTINGS_PAGE);
        }
    }
}
#endif
