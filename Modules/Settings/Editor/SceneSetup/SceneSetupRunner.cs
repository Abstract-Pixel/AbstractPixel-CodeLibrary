using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Adds the scene parts the Enabled Settings need, with Undo, and says what it did in one Console line.
    /// It only adds: nothing is removed or moved.
    /// </summary>
    internal static class SceneSetupRunner
    {
        internal static SceneSetupResult Apply(Scene scene, IEnumerable<ISettingBackend> settings)
        {
            SceneSetupResult result = new SceneSetupResult();
            SceneSetupPlan plan = SceneSetupPlan.Find(scene, settings);
            result.Skipped.AddRange(plan.Skipped);
            foreach (MissingPart part in plan.Missing)
            {
                part.Apply();
                result.Added.Add(part.Label);
            }
            if (result.Added.Count > 0)
            {
                EditorSceneManager.MarkSceneDirty(scene);
            }
            return result;
        }

        /// <summary>The toolbar and the Settings Page call this.</summary>
        internal static void SetUpOpenScene()
        {
            SettingsRegistry registry = SettingsRegistryLookup.Find();
            if (registry == null)
            {
                Debug.LogWarning("[Settings] Set up scene: the project has no Settings Registry yet. Open Project Settings > Abstract Pixel > Settings to create one.");
                ActionNotes.Show(ActionNoteKind.SetUpSceneNow, "Run Set Up Settings first: the project has no Settings Registry yet.");
                return;
            }
            if (PrefabStageUtility.GetCurrentPrefabStage() != null)
            {
                Debug.LogWarning("[Settings] Set up scene: Prefab Mode is open. Close it, then set up the scene.");
                return;
            }
            Scene scene = SceneManager.GetActiveScene();
            SceneSetupResult result = Apply(scene, SettingsOf(registry));
            Report(scene, result);
            ActionNotes.Show(ActionNoteKind.SetUpSceneNow, NoteFor(result));
        }

        private static string NoteFor(SceneSetupResult result)
        {
            if (result.Added.Count > 0)
            {
                return "Settings added to this scene: " + string.Join(", ", result.Added) + ".";
            }
            return "This scene already has everything Settings needs.";
        }

        /// <summary>How many parts the active scene lacks. -1 when there is no Registry, so the toolbar still offers the
        /// button and its click names the fix.</summary>
        internal static int MissingInOpenScene()
        {
            SettingsRegistry registry = SettingsRegistryLookup.Find();
            if (registry == null)
            {
                return -1;
            }
            return SceneSetupPlan.Find(SceneManager.GetActiveScene(), SettingsOf(registry)).Missing.Count;
        }

        internal static IEnumerable<ISettingBackend> SettingsOf(SettingsRegistry registry)
        {
            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                foreach (ISettingBackend setting in group.Settings)
                {
                    yield return setting;
                }
            }
        }

        internal static void Report(Scene scene, SceneSetupResult result)
        {
            if (result.Added.Count > 0)
            {
                Debug.Log("Settings added: " + string.Join(", ", result.Added));
            }
            else if (result.Skipped.Count == 0)
            {
                Debug.Log("Settings: nothing missing in " + (string.IsNullOrEmpty(scene.name) ? "this unsaved scene" : scene.name));
            }
            foreach (string skipped in result.Skipped)
            {
                Debug.LogWarning("[Settings] " + skipped);
            }
        }
    }
}
