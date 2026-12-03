using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AbstractPixel.Settings
{
    /// <summary>Reaches components in every loaded scene and in the Don't Destroy On Load scene, inactive ones too.</summary>
    internal static class LoadedSceneObjects
    {
        internal static List<T> CollectAll<T>() where T : Component
        {
            List<T> found = new List<T>();
            List<T> foundUnderRoot = new List<T>();
            List<GameObject> rootObjects = new List<GameObject>();
            foreach (Scene scene in LoadedScenes())
            {
                scene.GetRootGameObjects(rootObjects);
                foreach (GameObject rootObject in rootObjects)
                {
                    rootObject.GetComponentsInChildren(true, foundUnderRoot);
                    found.AddRange(foundUnderRoot);
                }
            }
            return found;
        }

        /// <summary>Changes when an object is spawned at the top of a scene: cheap enough to read every frame.</summary>
        internal static int RootObjectCount()
        {
            int count = 0;
            foreach (Scene scene in LoadedScenes())
            {
                count += scene.rootCount;
            }
            return count;
        }

        private static IEnumerable<Scene> LoadedScenes()
        {
            for (int index = 0; index < SceneManager.sceneCount; index++)
            {
                Scene scene = SceneManager.GetSceneAt(index);
                if (scene.isLoaded)
                {
                    yield return scene;
                }
            }
            // The Settings Runner lives in Don't Destroy On Load, so its scene is that scene.
            Scene persistentScene = SettingsStartup.PersistentScene;
            if (persistentScene.IsValid())
            {
                yield return persistentScene;
            }
        }
    }
}
