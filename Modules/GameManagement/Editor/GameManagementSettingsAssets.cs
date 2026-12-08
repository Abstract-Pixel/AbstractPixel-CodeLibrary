using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Finds the game management settings asset wherever it lives and keeps it in Player Settings' Preloaded Assets,
    /// so builds load it from any folder. Same method as the scene system's settings.</summary>
    [InitializeOnLoad]
    public static class GameManagementSettingsAssets
    {
        static GameManagementSettingsAssets()
        {
            GameManagementSettingsSource.EditorLookup = Find;
        }

        /// <summary>The project's settings if it has any. Without them, a package's (a sample's) settings are used only while a scene
        /// from a package is open, so a project that never set up game management does not run it. A project's own settings always
        /// win. Read-only for a package one: check <see cref="IsProjectPath"/> before writing.</summary>
        public static GameManagementSettings Find()
        {
            GameManagementSettings project = FindProjectSettings();
            if (project != null)
            {
                return project;
            }
            if (!IsPackageSceneOpen())
            {
                return null;
            }
            return FindInPreloadedOrAnywhere(false);
        }

        private static bool IsPackageSceneOpen()
        {
            List<string> openScenePaths = new List<string>();
            for (int index = 0; index < UnityEngine.SceneManagement.SceneManager.sceneCount; index++)
            {
                openScenePaths.Add(UnityEngine.SceneManagement.SceneManager.GetSceneAt(index).path);
            }
            return AnyPackagePath(openScenePaths);
        }

        /// <summary>True when any of these paths is outside the project's Assets folder, as a package sample scene is. Pure.</summary>
        internal static bool AnyPackagePath(IEnumerable<string> _scenePaths)
        {
            foreach (string path in _scenePaths)
            {
                if (!string.IsNullOrEmpty(path) && !IsProjectPath(path))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>The settings inside this project's Assets folder: the one in Preloaded Assets if any, otherwise the first found by
        /// type. Null when the project has none, even if a package ships some.</summary>
        public static GameManagementSettings FindProjectSettings()
        {
            return FindInPreloadedOrAnywhere(true);
        }

        private static GameManagementSettings FindInPreloadedOrAnywhere(bool _projectOnly)
        {
            List<GameManagementSettings> everyAsset = new List<GameManagementSettings>();
            foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(GameManagementSettings)))
            {
                GameManagementSettings found = AssetDatabase.LoadAssetAtPath<GameManagementSettings>(AssetDatabase.GUIDToAssetPath(guid));
                if (found != null)
                {
                    everyAsset.Add(found);
                }
            }
            return Pick(Preloaded(), everyAsset, AssetDatabase.GetAssetPath, _projectOnly);
        }

        /// <summary>The paths of every other settings asset inside the project's Assets folder. A package's (a sample's) is always there and read-only, so it is no clash.</summary>
        internal static List<string> OtherPaths(GameManagementSettings _used)
        {
            List<string> others = new List<string>();
            string usedPath = AssetDatabase.GetAssetPath(_used);
            foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(GameManagementSettings)))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path != usedPath && IsProjectPath(path))
                {
                    others.Add(path);
                }
            }
            others.Sort(string.CompareOrdinal);
            return others;
        }

        private static List<GameManagementSettings> Preloaded()
        {
            List<GameManagementSettings> preloaded = new List<GameManagementSettings>();
            foreach (Object item in PlayerSettings.GetPreloadedAssets())
            {
                if (item is GameManagementSettings settings)
                {
                    preloaded.Add(settings);
                }
            }
            return preloaded;
        }

        /// <summary>The one settings asset to use. The Editor and the build step both ask here, so they always agree.</summary>
        internal static GameManagementSettings Pick(IList<GameManagementSettings> _preloaded, IList<GameManagementSettings> _everyAsset,
            System.Func<GameManagementSettings, string> _pathOf, bool _projectOnly)
        {
            foreach (GameManagementSettings preloaded in _preloaded)
            {
                if (preloaded != null && IsWanted(_pathOf(preloaded), _projectOnly))
                {
                    return preloaded;
                }
            }
            // The asset search has no fixed order, so sort by path. Two assets then never swap places between runs.
            List<GameManagementSettings> byPath = new List<GameManagementSettings>(_everyAsset);
            byPath.RemoveAll(_asset => _asset == null);
            byPath.Sort((_left, _right) => string.CompareOrdinal(_pathOf(_left), _pathOf(_right)));
            foreach (GameManagementSettings found in byPath)
            {
                if (IsWanted(_pathOf(found), _projectOnly))
                {
                    return found;
                }
            }
            return null;
        }

        private static bool IsWanted(string _path, bool _projectOnly)
        {
            return !_projectOnly || IsProjectPath(_path);
        }

        /// <summary>True for a path inside this project's Assets folder. Anything else (a package) is not the project's to edit.</summary>
        public static bool IsProjectPath(string _path)
        {
            return _path == "Assets" || (_path != null && _path.StartsWith("Assets/"));
        }

        /// <summary>True when these settings live outside Assets, for example a sample's inside the library package.</summary>
        public static bool IsPackageAsset(GameManagementSettings _settings)
        {
            return _settings != null && !IsProjectPath(AssetDatabase.GetAssetPath(_settings));
        }

        /// <summary>True when builds will load these settings.</summary>
        public static bool IsPreloaded(GameManagementSettings _settings)
        {
            return System.Array.IndexOf(PlayerSettings.GetPreloadedAssets(), _settings) >= 0;
        }

        /// <summary>Makes every missing folder of a path under Assets. Returns the outermost one it made, or null.</summary>
        internal static string EnsureFolder(string _folder)
        {
            string outermostMade = null;
            string parent = "Assets";
            foreach (string part in _folder.Substring("Assets".Length).Split(new[] { '/' }, System.StringSplitOptions.RemoveEmptyEntries))
            {
                string child = parent + "/" + part;
                if (!AssetDatabase.IsValidFolder(child))
                {
                    AssetDatabase.CreateFolder(parent, part);
                    if (outermostMade == null)
                    {
                        outermostMade = child;
                    }
                }
                parent = child;
            }
            return outermostMade;
        }

        /// <summary>Makes the settings and an empty state list in this folder and uses them. Existing assets are never written over.</summary>
        public static GameManagementSettings Create(string _folder)
        {
            EnsureFolder(_folder);
            string parent = _folder;
            GameStateCatalog catalog = ScriptableObject.CreateInstance<GameStateCatalog>();
            AssetDatabase.CreateAsset(catalog, AssetDatabase.GenerateUniqueAssetPath(parent + "/GameStateCatalog.asset"));
            GameManagementSettings settings = ScriptableObject.CreateInstance<GameManagementSettings>();
            settings.Catalog = catalog;
            AssetDatabase.CreateAsset(settings, AssetDatabase.GenerateUniqueAssetPath(parent + "/GameManagementSettings.asset"));
            AssetDatabase.SaveAssets();
            Use(settings);
            Debug.Log("[Game management] Created the settings in " + parent + ".", settings);
            return settings;
        }

        /// <summary>Makes this asset the project's settings: the only settings in Preloaded Assets.</summary>
        public static void Use(GameManagementSettings _settings)
        {
            Object[] current = PlayerSettings.GetPreloadedAssets();
            Object[] wanted = WithSettingsPreloaded(current, _settings);
            PlayerSettings.SetPreloadedAssets(wanted);
        }

        /// <summary>The preloaded list with empty entries and other settings removed and these settings present once. Pure.</summary>
        public static Object[] WithSettingsPreloaded(Object[] _preloaded, GameManagementSettings _settings)
        {
            List<Object> result = new List<Object>();
            foreach (Object item in _preloaded)
            {
                if (item == null || item is GameManagementSettings)
                {
                    continue;
                }
                result.Add(item);
            }
            if (_settings != null)
            {
                result.Add(_settings);
            }
            return result.ToArray();
        }

        /// <summary>Before a build, puts the found settings into Preloaded Assets so the build can load them.</summary>
        private class PreloadBeforeBuild : IPreprocessBuildWithReport
        {
            public int callbackOrder
            {
                get { return 0; }
            }

            public void OnPreprocessBuild(BuildReport _report)
            {
                GameManagementSettings settings = Find();
                if (settings != null)
                {
                    Use(settings);
                }
            }
        }
    }
}
