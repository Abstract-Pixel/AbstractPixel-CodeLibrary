using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The second half of "new Setting from this one". The new class has to compile first, which reloads the Editor,
    /// so the job is kept in SessionState and finished when the Editor is back.
    /// </summary>
    [InitializeOnLoad]
    internal static class NewSettingJob
    {
        private const string KEY = "AbstractPixel.Settings.NewSettingJob";

        static NewSettingJob()
        {
            EditorApplication.delayCall += FinishIfPending;
        }

        /// <summary>Writes the new class and remembers what to do once Unity has compiled it.</summary>
        internal static string Start(CopyRequest request, Type sourceType, string folder, string newName)
        {
            string scriptPath = NewSettingCopier.WriteScript(sourceType, folder, newName);
            SessionState.SetString(KEY, request.RegistryPath + "|" + request.SettingSaveKey + "|" + newName);
            return scriptPath;
        }

        internal static bool IsPending
        {
            get { return string.IsNullOrEmpty(SessionState.GetString(KEY, "")) == false; }
        }

        internal static void FinishIfPending()
        {
            string job = SessionState.GetString(KEY, "");
            if (string.IsNullOrEmpty(job))
            {
                return;
            }
            string[] parts = job.Split('|');
            Type newType = TypeCache.GetTypesDerivedFrom<ISettingBackend>().FirstOrDefault(type => type.Name == parts[2]);
            if (newType == null)
            {
                // Not compiled yet (or the script has an error): the job stays until the class exists.
                return;
            }
            SessionState.EraseString(KEY);
            SettingsRegistry registry = AssetDatabase.LoadAssetAtPath<SettingsRegistry>(parts[0]);
            if (registry == null)
            {
                Debug.LogError("[Settings] The new Setting " + parts[2] + " was written, but the Registry at " + parts[0] + " could not be opened to add it. Add " + parts[2] + " to a group in your Registry by hand.");
                return;
            }
            try
            {
                NewSettingCopier.AddCopy(registry, parts[1], newType);
                AssetDatabase.SaveAssetIfDirty(registry);
                Debug.Log("[Settings] Made a new Setting " + parts[2] + " under " + parts[1] + " in " + registry.name + ". It saves under its own key '" + parts[2] + "'.", registry);
                SettingsPageProvider.QueueRebuild();
            }
            catch (InvalidOperationException problem)
            {
                Debug.LogError("[Settings] " + problem.Message);
            }
        }
    }
}
