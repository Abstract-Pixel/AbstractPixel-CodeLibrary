#if UNITY_6000_3_OR_NEWER
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Toolbars;
using UnityEngine.SceneManagement;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Redraws the Settings toolbar button when its state can change: another scene, an edit in the scene, a new asset.</summary>
    [InitializeOnLoad]
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class SettingsToolbarRefresh
    {
        private static bool isRefreshQueued;

        static SettingsToolbarRefresh()
        {
            EditorSceneManager.sceneOpened -= OnSceneOpened;
            EditorSceneManager.sceneOpened += OnSceneOpened;
            EditorApplication.hierarchyChanged -= Queue;
            EditorApplication.hierarchyChanged += Queue;
            EditorApplication.projectChanged -= Queue;
            EditorApplication.projectChanged += Queue;
        }

        private static void OnSceneOpened(Scene scene, OpenSceneMode mode)
        {
            Queue();
        }

        // Once per editor tick at most: the hierarchy changes many times while the developer drags or types.
        private static void Queue()
        {
            if (isRefreshQueued)
            {
                return;
            }
            isRefreshQueued = true;
            EditorApplication.delayCall += Refresh;
        }

        private static void Refresh()
        {
            isRefreshQueued = false;
            MainToolbar.Refresh(SettingsToolbar.ELEMENT_PATH);
        }
    }
}
#endif
