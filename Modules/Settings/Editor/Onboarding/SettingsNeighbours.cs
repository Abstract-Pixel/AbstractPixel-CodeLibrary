using UnityEditor;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Asks whether the two other setup windows' work exists in this project, and opens their windows. It looks for their
    /// assets by type name and opens them by menu path, so Settings setup does not depend on their Editor code.
    /// </summary>
    internal static class SettingsNeighbours
    {
        internal const string SAVE_SYSTEM_MENU = "Tools/External Project Tools/Save System/Set Up Save System";
        internal const string GAME_MANAGEMENT_MENU = "Tools/External Project Tools/Game Management/Set Up Game Management";

        private const string SAVE_CONFIG_TYPE = "SaveSystemConfigSO";
        private const string GAME_MANAGEMENT_SETTINGS_TYPE = "GameManagementSettings";

        /// <summary>True when the project has its own Save System config under Assets.</summary>
        internal static bool SaveSystemIsSetUp()
        {
            return HasAssetOfType(SAVE_CONFIG_TYPE);
        }

        /// <summary>True when the project has its own Game Management settings under Assets.</summary>
        internal static bool GameManagementIsSetUp()
        {
            return HasAssetOfType(GAME_MANAGEMENT_SETTINGS_TYPE);
        }

        internal static void OpenSaveSystemSetup()
        {
            OpenMenu(SAVE_SYSTEM_MENU);
        }

        internal static void OpenGameManagementSetup()
        {
            OpenMenu(GAME_MANAGEMENT_MENU);
        }

        private static bool HasAssetOfType(string typeName)
        {
            return AssetDatabase.FindAssets("t:" + typeName, new[] { "Assets" }).Length > 0;
        }

        private static void OpenMenu(string menuPath)
        {
            if (!EditorApplication.ExecuteMenuItem(menuPath))
            {
                throw new System.InvalidOperationException("[Settings] The menu item '" + menuPath + "' was not found. Open it by hand from the Tools menu, or reimport the Abstract Pixel library.");
            }
        }
    }
}
