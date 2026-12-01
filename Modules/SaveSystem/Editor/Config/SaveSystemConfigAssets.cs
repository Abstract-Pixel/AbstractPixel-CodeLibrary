using AbstractPixel.Core.Editor;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>
    /// Keeps exactly one save system config in Player Settings > Preloaded Assets, so a build finds it in any folder, and
    /// tells the runtime how the Editor finds it. Moves an old config out of a Resources folder.
    /// </summary>
    [InitializeOnLoad]
    public static class SaveSystemConfigAssets
    {
        static SaveSystemConfigAssets()
        {
            SaveSystemConfigSource.EditorLookup = SaveSystemConfigFinder.FindInProject;
            // Player Settings can't be written while the Editor is still loading, so this waits until it is idle.
            EditorIdleQueue.Run(() => EnsurePreloaded(SaveSystemConfigFinder.FindInProject()));
        }

        /// <summary>
        /// Puts this config into Preloaded Assets and removes empty entries and any other save system config.
        /// Returns true when the list changed.
        /// </summary>
        public static bool EnsurePreloaded(SaveSystemConfigSO config)
        {
            if (config == null)
            {
                return false;
            }

            Object[] current = PlayerSettings.GetPreloadedAssets();
            Object[] wanted = PreloadedAssetsList.WithOneAssetOfType(current, config);
            if (PreloadedAssetsList.HaveSameAssetsInSameOrder(current, wanted))
            {
                return false;
            }
            PlayerSettings.SetPreloadedAssets(wanted);
            AssetDatabase.SaveAssets();
            SaveLog.Info($"[SaveSystem] Put the save system config into Player Settings > Preloaded Assets, so a build can read it before any scene opens. Config: '{AssetDatabase.GetAssetPath(config)}'.");
            return true;
        }

        /// <summary>
        /// Moves the project's save system config out of a Resources folder into Assets/Settings/SaveSystem, keeping its
        /// GUID so every reference and the saved list survive. Returns why it can't, or empty when it moved or did not need to.
        /// </summary>
        public static string MoveOutOfResources()
        {
            return MoveOutOfResources(SaveSystemConfigFinder.FindInProject(), SaveSystemConfigFinder.DefaultFolder);
        }

        internal static string MoveOutOfResources(SaveSystemConfigSO config, string folder)
        {
            if (config == null)
            {
                return "There is no save system config to move.";
            }

            string from = AssetDatabase.GetAssetPath(config);
            bool isInResources = from.Contains("/Resources/");
            if (!isInResources)
            {
                return string.Empty;
            }

            CreateAssetFolders(folder);
            string to = folder + "/" + System.IO.Path.GetFileName(from);
            string problem = AssetDatabase.ValidateMoveAsset(from, to);
            if (!string.IsNullOrEmpty(problem))
            {
                return $"The save system config could not move from '{from}' to '{to}': {problem} Move it by hand in the Project window, to any folder that is not named Resources.";
            }

            AssetDatabase.MoveAsset(from, to);
            EnsurePreloaded(config);
            SaveLog.Info($"[SaveSystem] Moved the save system config from '{from}' to '{to}'. Its GUID is unchanged.");
            return string.Empty;
        }

        internal static void CreateAssetFolders(string folder)
        {
            string[] folderNames = folder.Split('/');
            string parentFolder = folderNames[0];
            for (int index = 1; index < folderNames.Length; index++)
            {
                string child = parentFolder + "/" + folderNames[index];
                if (!AssetDatabase.IsValidFolder(child))
                {
                    AssetDatabase.CreateFolder(parentFolder, folderNames[index]);
                }
                parentFolder = child;
            }
        }

        /// <summary>Before a build, makes sure the config is in Preloaded Assets, in case the list was edited since the Editor loaded.</summary>
        sealed class PreloadBeforeBuild : IPreprocessBuildWithReport
        {
            public int callbackOrder => 0;

            public void OnPreprocessBuild(BuildReport report)
            {
                EnsurePreloaded(SaveSystemConfigFinder.FindInProject());
            }
        }
    }
}
