using System;
using System.Collections.Generic;
using UnityEditor;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>Finds the project's save system config for editor tools, the same one the game loads at startup.</summary>
    public static class SaveSystemConfigFinder
    {
        /// <summary>The folder a new config goes in, and the one MoveOutOfResources moves an old config to.</summary>
        public const string DefaultFolder = "Assets/Settings/SaveSystem";

        /// <summary>The path CreateConfig uses.</summary>
        public const string DefaultAssetPath = DefaultFolder + "/SaveSystemConfig.asset";

        /// <summary>The config the game will load, or null when the project has none yet.</summary>
        /// <remarks>The one in Preloaded Assets wins. Otherwise the first config under Assets by path, so two configs never swap places between runs.</remarks>
        public static SaveSystemConfigSO FindInProject()
        {
            foreach (UnityEngine.Object item in PlayerSettings.GetPreloadedAssets())
            {
                if (item is SaveSystemConfigSO preloaded)
                {
                    return preloaded;
                }
            }

            foreach (string path in FindAllPaths())
            {
                SaveSystemConfigSO config = AssetDatabase.LoadAssetAtPath<SaveSystemConfigSO>(path);
                if (config != null)
                {
                    return config;
                }
            }
            return null;
        }

        /// <summary>The asset path of every save system config under Assets, sorted so the order never changes between runs.</summary>
        public static List<string> FindAllPaths()
        {
            List<string> paths = new List<string>();
            foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(SaveSystemConfigSO), new[] { "Assets" }))
            {
                paths.Add(AssetDatabase.GUIDToAssetPath(guid));
            }
            paths.Sort(StringComparer.Ordinal);
            return paths;
        }
    }
}
