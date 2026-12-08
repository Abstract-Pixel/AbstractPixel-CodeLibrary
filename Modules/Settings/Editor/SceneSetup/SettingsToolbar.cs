#if UNITY_6000_3_OR_NEWER
using UnityEditor;
using UnityEditor.Toolbars;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The "Settings" dropdown on Unity's main toolbar, right after Play, Pause and Step. Its icon and tooltip say what state
    /// the open scene is in: a cog when Settings is ready to set up here or already set up, a warning when the project has
    /// no Settings Registry yet.
    /// </summary>
    internal static class SettingsToolbar
    {
        internal const string ELEMENT_PATH = "Abstract Pixel/Settings";
        private const string SETTINGS_PAGE = "Project/Abstract Pixel/Settings";

        [MainToolbarElement(ELEMENT_PATH, defaultDockPosition = MainToolbarDockPosition.Middle, defaultDockIndex = 1)]
        public static MainToolbarElement CreateDropdown()
        {
            int missing = SceneSetupRunner.MissingInOpenScene();
            MainToolbarContent content = new MainToolbarContent("Settings", IconFor(missing), TooltipFor(missing));
            return new MainToolbarDropdown(content, ShowMenu);
        }

        internal static string TooltipFor(int missing)
        {
            if (missing < 0)
            {
                return "Settings: this project has no Settings Registry yet. Run Set Up Settings first (open the menu, then Open the Settings Page).";
            }
            if (missing == 0)
            {
                return "Settings is set up in this scene.";
            }
            return "Set up Settings in this scene: " + missing + " part(s) missing. Open the menu and pick Set up this scene now.";
        }

        private static Texture2D IconFor(int missing)
        {
            string name = missing < 0 ? "console.warnicon.sml" : "d_Settings";
            GUIContent icon = EditorGUIUtility.IconContent(name);
            return icon == null ? null : icon.image as Texture2D;
        }

        private static void ShowMenu(Rect buttonRect)
        {
            GenericMenu menu = new GenericMenu();
            menu.AddItem(new GUIContent("Set up scenes on save (adds missing parts)"), SceneSetupSwitch.SetUpOnSave, ToggleSetUpOnSave);
            AddSetUpNowItem(menu);
            menu.AddItem(new GUIContent("What is this?"), false, OpenHelp);
            menu.AddItem(new GUIContent("Open the Settings Page"), false, OpenSettingsPage);
            menu.DropDown(buttonRect);
        }

        // Greyed, with the missing step in its name, when the button cannot work yet (no Registry) or has nothing to do.
        private static void AddSetUpNowItem(GenericMenu menu)
        {
            int missing = SceneSetupRunner.MissingInOpenScene();
            if (missing < 0)
            {
                menu.AddDisabledItem(new GUIContent("Set up this scene now (run Set Up Settings first)"));
                return;
            }
            if (missing == 0)
            {
                menu.AddDisabledItem(new GUIContent("This scene is set up"));
                return;
            }
            menu.AddItem(new GUIContent("Set up this scene now (" + missing + " missing)"), false, SetUpNow);
        }

        private static void SetUpNow()
        {
            SceneSetupRunner.SetUpOpenScene();
            MainToolbar.Refresh(ELEMENT_PATH);
        }

        private static void ToggleSetUpOnSave()
        {
            SceneSetupSwitch.SetUpOnSave = !SceneSetupSwitch.SetUpOnSave;
            SettingsPageProvider.QueueRebuild();
        }

        private static void OpenHelp()
        {
            SettingsDocs.Open(SettingsDocTopics.SCENES);
        }

        private static void OpenSettingsPage()
        {
            SettingsService.OpenProjectSettings(SETTINGS_PAGE);
        }
    }
}
#endif
