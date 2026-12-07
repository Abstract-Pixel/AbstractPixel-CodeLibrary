using AbstractPixel.Core.Editor;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// A build only finds the Settings Registry through Preloaded Assets. A broken compile (for example during a Unity
    /// upgrade) can drop it from that list, and the player then shows a Settings menu with no rows. Before each build
    /// this puts the Registry back when the project has exactly one.
    /// </summary>
    internal class PreloadedRegistryRepair : IPreprocessBuildWithReport
    {
        public int callbackOrder
        {
            get
            {
                return 0;
            }
        }

        internal enum Repair
        {
            NothingToDo,
            AddTheOnlyRegistry,
            CannotChoose
        }

        /// <summary>What to do, from whether Preloaded Assets has a Registry and how many Registries are in Assets.</summary>
        internal static Repair Decide(bool _preloadedHasRegistry, int _registriesInAssets)
        {
            if (_preloadedHasRegistry || _registriesInAssets == 0)
            {
                return Repair.NothingToDo;
            }
            if (_registriesInAssets == 1)
            {
                return Repair.AddTheOnlyRegistry;
            }
            return Repair.CannotChoose;
        }

        public void OnPreprocessBuild(BuildReport _report)
        {
            List<string> registryPaths = SettingsRegistryLookup.RegistryPathsInAssets();
            bool preloadedHasRegistry = SettingsRegistryLookup.FindPreloaded() != null;

            switch (Decide(preloadedHasRegistry, registryPaths.Count))
            {
                case Repair.AddTheOnlyRegistry:
                    SettingsRegistry registry = AssetDatabase.LoadAssetAtPath<SettingsRegistry>(registryPaths[0]);
                    PlayerSettings.SetPreloadedAssets(PreloadedAssetsList.WithOneAssetOfType(PlayerSettings.GetPreloadedAssets(), registry));
                    Debug.LogWarning($"[Settings] The Settings Registry was missing from Preloaded Assets, so the build would have had no Settings. Added '{registryPaths[0]}' back.");
                    break;
                case Repair.CannotChoose:
                    Debug.LogError($"[Settings] No Settings Registry is in Preloaded Assets and the project has {registryPaths.Count} ({string.Join(", ", registryPaths)}). The build will have no Settings. Put the game's Registry in Project Settings > Player > Preloaded Assets.");
                    break;
            }
        }
    }
}
