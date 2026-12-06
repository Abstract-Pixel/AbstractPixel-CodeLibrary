using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>With the tick on, saving a scene first adds the parts the Settings need. It never stops a save.</summary>
    [InitializeOnLoad]
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class SceneSetupOnSave
    {
        static SceneSetupOnSave()
        {
            EditorSceneManager.sceneSaving -= OnSceneSaving;
            EditorSceneManager.sceneSaving += OnSceneSaving;
        }

        private static void OnSceneSaving(Scene scene, string path)
        {
            if (!SceneSetupSwitch.SetUpOnSave || PrefabStageUtility.GetCurrentPrefabStage() != null)
            {
                return;
            }
            try
            {
                SettingsRegistry registry = SettingsRegistryLookup.Find();
                if (registry != null)
                {
                    SceneSetupRunner.Report(scene, SceneSetupRunner.Apply(scene, SceneSetupRunner.SettingsOf(registry)));
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Settings] Set up scenes on save failed, and the save went on: " + exception.Message + " Turn the tick off in Project Settings > Abstract Pixel > Settings, or use 'Set up this scene now' to see it again.");
            }
        }
    }
}
