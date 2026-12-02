using AbstractPixel.EditorModules.Documentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>
    /// The "locate" directive on the sample pages: the engine draws the "Find it in" bar, this says what its buttons
    /// do. Select opens the sample scene next to the open ones (so no unsaved work is lost) and selects the object.
    /// </summary>
    public static class SaveSystemDocsLocate
    {
        public static VisualElement Render(string _scenePath, string _objectPath, string _component)
        {
            return DocsLocate.Render(
                _scenePath,
                _objectPath,
                _component,
                () => DocsActions.SelectAsset(_scenePath, true),
                _path => SelectInScene(_scenePath, _path),
                _action => _action());
        }

        private static void SelectInScene(string _scenePath, string _hierarchyPath)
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
                Debug.LogWarning(SaveSystemDocsModule.LogPrefix + " Nothing at " + _hierarchyPath + " in " + _scenePath + ". Open the scene and check the object name.");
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
