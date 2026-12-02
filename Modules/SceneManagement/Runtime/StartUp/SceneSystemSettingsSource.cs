using System;
using UnityEngine;

namespace AbstractPixel.SceneManagement
{
    /// <summary>Finds the scene system settings at runtime.</summary>
    /// <remarks>
    /// - A build loads them with Player Settings' Preloaded Assets before the first scene.
    /// - The Editor does not load Preloaded Assets for Play, so the scene system's editor code registers a lookup that finds the asset by type.
    /// </remarks>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class SceneSystemSettingsSource
    {
        /// <summary>Set by the scene system's editor code. Null in a build.</summary>
        internal static Func<SceneSystemSettings> EditorLookup;

        /// <summary>The project's scene system settings, or null when there are none.</summary>
        public static SceneSystemSettings Find()
        {
            if (EditorLookup != null)
            {
                SceneSystemSettings fromEditor = EditorLookup();
                if (fromEditor != null)
                {
                    return fromEditor;
                }
            }

            SceneSystemSettings[] loaded = Resources.FindObjectsOfTypeAll<SceneSystemSettings>();
            if (loaded.Length == 0)
            {
                return null;
            }
            return loaded[0];
        }
    }
}
