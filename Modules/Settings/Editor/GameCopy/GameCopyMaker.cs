using AbstractPixel.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Create Settings' copy step: copies the Template Registry, the plain menu, its Rows and the description panel
    /// into the game's folder, points the copies at each other and puts the Registry in Preloaded Assets.
    /// </summary>
    // Statics are reset by tests, so Unity must not clear them too.
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class GameCopyMaker
    {
        private const string LIBRARY = "Packages/com.abstractpixel.library/Modules/Settings/";
        private const string ROWS = LIBRARY + "Runtime/Prefabs/IndividualPrefabs/";
        internal const string MENU_NAME = "Settings Menu.prefab";
        internal const string REGISTRY_NAME = "Settings Registry.asset";
        internal const string ROWS_FOLDER = "Rows";

        // An asset label, so Create Settings can say which onboarding made the copy it found.
        private const string GAME_MANAGEMENT_LABEL = "MadeByGameManagementOnboarding";

        internal static readonly string[] WHOLE_PROJECT = { "Assets" };

        /// <summary>
        /// Where <see cref="FindAnywhere"/> looks. Always the whole project, except in tests: they narrow it to their own
        /// temporary folders so a game's real Settings copy does not change their result.
        /// </summary>
        internal static string[] SearchFolders = WHOLE_PROJECT;

        /// <summary>
        /// Makes the Game Copy in <paramref name="folder"/>, or returns the one already in the project (in any folder),
        /// so the two onboardings never make a second copy.
        /// </summary>
        internal static GameCopy Make(string folder)
        {
            return Make(folder, SearchFolders);
        }

        /// <summary>Same, but looks for a copy already made only under <paramref name="searchFolders"/>.</summary>
        internal static GameCopy Make(string folder, string[] searchFolders)
        {
            GameCopy existing = FindAnywhere(searchFolders);
            if (existing != null)
            {
                return existing;
            }
            GameCopy copy = new GameCopy();
            copy.RegistryPath = CopyFromLibrary(LIBRARY + "SettingsRegistryTemplate.asset", SettingsFolderCheck.Join(folder, REGISTRY_NAME));
            string rowsFolder = SettingsFolderCheck.Join(folder, ROWS_FOLDER);
            if (AssetDatabase.IsValidFolder(rowsFolder) == false)
            {
                AssetDatabase.CreateFolder(SettingsFolderCheck.Normalize(folder), ROWS_FOLDER);
            }
            GameCopyRows rows = new GameCopyRows();
            rows.FloatSlider = CopyFromLibrary(ROWS + "BaseUiSliderSetting.prefab", rowsFolder + "/Float Slider Row.prefab");
            rows.IntSlider = CopyFromLibrary(ROWS + "BaseUiIntSliderSetting.prefab", rowsFolder + "/Int Slider Row.prefab");
            rows.Dropdown = CopyFromLibrary(ROWS + "BaseUiDropDownSetting.prefab", rowsFolder + "/Dropdown Row.prefab");
            rows.Toggle = CopyFromLibrary(ROWS + "BaseUiToggleSetting.prefab", rowsFolder + "/Toggle Row.prefab");
            rows.DescriptionPanel = CopyFromLibrary(ROWS + "BaseDescriptionPanel.prefab", rowsFolder + "/Description Panel.prefab");
            copy.MenuPath = CopyFromLibrary(LIBRARY + "Runtime/Prefabs/BaseSettingsMenu.prefab", SettingsFolderCheck.Join(folder, MENU_NAME));
            GameCopyMenu.PointAtCopies(copy.MenuPath, rows);
            AddToPreloadedAssets(AssetDatabase.LoadAssetAtPath<SettingsRegistry>(copy.RegistryPath));
            return copy;
        }

        /// <summary>The Game Copy already made in this folder, or null.</summary>
        internal static GameCopy FindIn(string folder)
        {
            string menuPath = SettingsFolderCheck.Join(folder, MENU_NAME);
            GameObject menu = AssetDatabase.LoadAssetAtPath<GameObject>(menuPath);
            if (menu == null || menu.GetComponent<SettingsMenuRows>() == null)
            {
                return null;
            }
            GameCopy existing = new GameCopy();
            existing.MenuPath = menuPath;
            existing.RegistryPath = SettingsFolderCheck.Join(folder, REGISTRY_NAME);
            existing.WasAlreadyThere = true;
            existing.MadeByGameManagement = System.Array.IndexOf(AssetDatabase.GetLabels(menu), GAME_MANAGEMENT_LABEL) >= 0;
            return existing;
        }

        /// <summary>The first Game Copy anywhere under <see cref="SearchFolders"/> (all of Assets), or null.</summary>
        internal static GameCopy FindAnywhere()
        {
            return FindAnywhere(SearchFolders);
        }

        /// <summary>The first Game Copy anywhere under <paramref name="searchFolders"/>, or null.</summary>
        internal static GameCopy FindAnywhere(string[] searchFolders)
        {
            string menuName = System.IO.Path.GetFileNameWithoutExtension(MENU_NAME);
            foreach (string guid in AssetDatabase.FindAssets("\"" + menuName + "\" t:Prefab", searchFolders))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (System.IO.Path.GetFileName(path) != MENU_NAME)
                {
                    continue;
                }
                GameCopy found = FindIn(System.IO.Path.GetDirectoryName(path).Replace('\\', '/'));
                if (found != null)
                {
                    return found;
                }
            }
            return null;
        }

        /// <summary>Marks the copy as made by game management's onboarding.</summary>
        internal static void MarkMadeByGameManagement(GameCopy copy)
        {
            GameObject menu = AssetDatabase.LoadAssetAtPath<GameObject>(copy.MenuPath);
            AssetDatabase.SetLabels(menu, new[] { GAME_MANAGEMENT_LABEL });
            copy.MadeByGameManagement = true;
        }

        private static string CopyFromLibrary(string libraryPath, string wantedPath)
        {
            string path = AssetDatabase.GenerateUniqueAssetPath(wantedPath);
            if (AssetDatabase.CopyAsset(libraryPath, path) == false)
            {
                throw new System.InvalidOperationException($"Create Settings could not copy '{libraryPath}' to '{path}'. Reimport the Abstract Pixel library and press Create Settings again.");
            }
            return path;
        }

        private static void AddToPreloadedAssets(SettingsRegistry registry)
        {
            Object playerSettings = Unsupported.GetSerializedAssetInterfaceSingleton("PlayerSettings");
            Undo.RecordObject(playerSettings, "Create Settings");
            PlayerSettings.SetPreloadedAssets(PreloadedAssetsList.WithOneAssetOfType(PlayerSettings.GetPreloadedAssets(), registry));
        }
    }
}
