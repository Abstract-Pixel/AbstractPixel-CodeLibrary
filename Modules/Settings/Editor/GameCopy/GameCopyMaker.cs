using AbstractPixel.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Create Settings' copy step: copies the Template Registry, the plain menu, its Rows and the description panel
    /// into the game's folder, points the copies at each other and puts the Registry in Preloaded Assets.
    /// </summary>
    internal static class GameCopyMaker
    {
        private const string LIBRARY = "Packages/com.abstractpixel.library/Modules/Settings/";
        private const string ROWS = LIBRARY + "Runtime/Prefabs/IndividualPrefabs/";
        internal const string MENU_NAME = "Settings Menu.prefab";
        internal const string REGISTRY_NAME = "Settings Registry.asset";
        internal const string ROWS_FOLDER = "Rows";

        /// <summary>Makes the Game Copy in <paramref name="folder"/>, or returns the one already there.</summary>
        internal static GameCopy Make(string folder)
        {
            GameCopy existing = FindIn(folder);
            if (existing != null)
            {
                return existing;
            }
            GameCopy copy = new GameCopy();
            copy.RegistryPath = CopyFromLibrary(LIBRARY + "SettingsRegistryTemplate.asset", folder + "/" + REGISTRY_NAME);
            string rowsFolder = folder + "/" + ROWS_FOLDER;
            if (AssetDatabase.IsValidFolder(rowsFolder) == false)
            {
                AssetDatabase.CreateFolder(folder, ROWS_FOLDER);
            }
            GameCopyRows rows = new GameCopyRows();
            rows.FloatSlider = CopyFromLibrary(ROWS + "BaseUiSliderSetting.prefab", rowsFolder + "/Float Slider Row.prefab");
            rows.IntSlider = CopyFromLibrary(ROWS + "BaseUiIntSliderSetting.prefab", rowsFolder + "/Int Slider Row.prefab");
            rows.Dropdown = CopyFromLibrary(ROWS + "BaseUiDropDownSetting.prefab", rowsFolder + "/Dropdown Row.prefab");
            rows.Toggle = CopyFromLibrary(ROWS + "BaseUiToggleSetting.prefab", rowsFolder + "/Toggle Row.prefab");
            rows.DescriptionPanel = CopyFromLibrary(ROWS + "BaseDescriptionPanel.prefab", rowsFolder + "/Description Panel.prefab");
            copy.MenuPath = CopyFromLibrary(LIBRARY + "Runtime/Prefabs/BaseSettingsMenu.prefab", folder + "/" + MENU_NAME);
            GameCopyMenu.PointAtCopies(copy.MenuPath, rows);
            AddToPreloadedAssets(AssetDatabase.LoadAssetAtPath<SettingsRegistry>(copy.RegistryPath));
            return copy;
        }

        /// <summary>The Game Copy already made in this folder, or null.</summary>
        internal static GameCopy FindIn(string folder)
        {
            string menuPath = folder + "/" + MENU_NAME;
            GameObject menu = AssetDatabase.LoadAssetAtPath<GameObject>(menuPath);
            if (menu == null || menu.GetComponent<SettingsMenuRows>() == null)
            {
                return null;
            }
            GameCopy existing = new GameCopy();
            existing.MenuPath = menuPath;
            existing.RegistryPath = folder + "/" + REGISTRY_NAME;
            existing.WasAlreadyThere = true;
            return existing;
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
