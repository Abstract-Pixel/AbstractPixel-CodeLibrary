using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The Editor does not load Preloaded Assets for Play, so Play finds the game's Settings Registry here: the one in
    /// Preloaded Assets first, otherwise the only Registry in the project's Assets folder.
    /// </summary>
    internal static class SettingsRegistryLookup
    {
        [InitializeOnLoadMethod]
        private static void RegisterLookup()
        {
            SettingsRegistrySource.EditorLookup = Find;
        }

        internal static SettingsRegistry Find()
        {
            SettingsRegistry registryInPreloadedAssets = FindPreloaded();
            if (registryInPreloadedAssets != null)
            {
                return registryInPreloadedAssets;
            }

            List<string> registryPaths = RegistryPathsInAssets();
            if (registryPaths.Count == 0)
            {
                return null;
            }
            if (registryPaths.Count > 1)
            {
                Debug.LogWarning($"[Settings] The project has {registryPaths.Count} Settings Registries ({string.Join(", ", registryPaths)}) and none is in Preloaded Assets. Play uses '{registryPaths[0]}'. Put the game's Registry in Project Settings > Player > Preloaded Assets to choose.");
            }
            return AssetDatabase.LoadAssetAtPath<SettingsRegistry>(registryPaths[0]);
        }

        internal static SettingsRegistry FindPreloaded()
        {
            foreach (Object preloaded in PlayerSettings.GetPreloadedAssets())
            {
                if (preloaded is SettingsRegistry registryInPreloadedAssets)
                {
                    return registryInPreloadedAssets;
                }
            }
            return null;
        }

        internal static List<string> RegistryPathsInAssets()
        {
            List<string> registryPaths = new List<string>();
            foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(SettingsRegistry), new[] { "Assets" }))
            {
                registryPaths.Add(AssetDatabase.GUIDToAssetPath(guid));
            }
            return registryPaths;
        }
    }
}
