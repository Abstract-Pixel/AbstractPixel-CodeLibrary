using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// What the "Find it in" bar's buttons do for most modules: Show finds the scene asset, Select opens the scene next to
    /// the open ones (so no unsaved work is lost) and selects the object. A module that needs more overrides
    /// <see cref="DocsHostBase"/>'s RenderLocate.
    /// </summary>
    public static class DocsLocateInScene
    {
        public static VisualElement Render(string _scenePath, string _objectPath, string _component, string _logPrefix)
        {
            return DocsLocate.Render(
                _scenePath,
                _objectPath,
                _component,
                () => DocsActions.SelectAsset(_scenePath, true),
                _path => SelectInScene(_scenePath, _path, _logPrefix),
                _action => _action());
        }

        private static void SelectInScene(string _scenePath, string _hierarchyPath, string _logPrefix)
        {
            Scene scene = SceneManager.GetSceneByPath(_scenePath);
            bool isOpen = scene.IsValid() && scene.isLoaded;
            if (!isOpen && !EditorApplication.isPlaying)
            {
                scene = EditorSceneManager.OpenScene(_scenePath, OpenSceneMode.Additive);
            }
            GameObject found = FindInScene(scene, _hierarchyPath);
            if (found == null)
            {
                Debug.LogWarning(_logPrefix + " Nothing at " + _hierarchyPath + " in " + _scenePath + ". Open the scene and check the object name.");
                return;
            }
            Selection.activeGameObject = found;
            EditorGUIUtility.PingObject(found);
        }

        private static GameObject FindInScene(Scene _scene, string _hierarchyPath)
        {
            if (!_scene.IsValid() || !_scene.isLoaded)
            {
                return null;
            }
            string[] parts = _hierarchyPath.Split('/');
            foreach (GameObject root in _scene.GetRootGameObjects())
            {
                if (root.name != parts[0])
                {
                    continue;
                }
                Transform current = root.transform;
                for (int index = 1; index < parts.Length && current != null; index++)
                {
                    current = current.Find(parts[index]);
                }
                if (current != null)
                {
                    return current.gameObject;
                }
            }
            return null;
        }
    }
}
