using UnityEditor;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>Creates the save system config in its default folder and puts it into Preloaded Assets, so nobody has to remember the name or folder.</summary>
    public static class SaveSystemConfigCreator
    {
        /// <summary>Creates the config in Assets/Settings/SaveSystem and selects it, unless the project already has one.</summary>
        [MenuItem("Tools/External Project Tools/Save System/Create Config")]
        public static void CreateConfig()
        {
            SaveSystemConfigSO config = SaveSystemConfigFinder.FindInProject();
            if (config == null)
            {
                config = CreateOrFind(SaveSystemConfigFinder.DefaultAssetPath);
                SaveSystemConfigAssets.EnsurePreloaded(config);
            }
            else
            {
                SaveLog.Warning($"[SaveSystem] A save system config already exists at '{AssetDatabase.GetAssetPath(config)}', so none was created. A project has one config. Use that one, or delete it first to make a new one.");
            }
            Selection.activeObject = config;
            EditorGUIUtility.PingObject(config);
        }

        /// <summary>
        /// Creates the config at <paramref name="assetPath"/>, with the built-in rows and a row for each module save
        /// file, and creates the folders on the way. If a config is already there, returns it unchanged.
        /// </summary>
        public static SaveSystemConfigSO CreateOrFind(string assetPath)
        {
            SaveSystemConfigSO existing = AssetDatabase.LoadAssetAtPath<SaveSystemConfigSO>(assetPath);
            if (existing != null)
            {
                return existing;
            }

            SaveSystemConfigAssets.CreateAssetFolders(System.IO.Path.GetDirectoryName(assetPath).Replace('\\', '/'));
            SaveSystemConfigSO config = ScriptableObject.CreateInstance<SaveSystemConfigSO>();
            SaveFileListSync.AddMissingRows(config.EditableSaveFileList, SaveFileListSync.FindModuleSaveFileClasses());
            AssetDatabase.CreateAsset(config, assetPath);
            // Writing GameSaveFiles.cs now means the first Play never asks the developer to press Update save file classes.
            SaveFilesCodeWriter.WriteFile(config);
            AssetDatabase.SaveAssets();
            SaveLog.Info($"[SaveSystem] Created the save system config at '{assetPath}'.");
            return config;
        }
    }
}
