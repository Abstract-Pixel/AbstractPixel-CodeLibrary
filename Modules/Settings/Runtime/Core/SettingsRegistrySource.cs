using System;
using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>Finds the game's Settings Registry at runtime.</summary>
    /// <remarks>
    /// - A build loads it with Player Settings' Preloaded Assets before the first scene.
    /// - The Editor does not load Preloaded Assets for Play, so the Settings editor code registers a lookup that finds it by type.
    /// </remarks>
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class SettingsRegistrySource
    {
        internal const string MissingRegistryMessage =
            "[Settings] No Settings Registry was found, so the game has no Settings. Add your game's Settings Registry to " +
            "Project Settings > Player > Other Settings > Preloaded Assets (create one with Assets > Create > Settings > " +
            "Settings Registry). Until then every SettingsActions call safely does nothing.";

        /// <summary>Set by the Settings editor code. Null in a build.</summary>
        internal static Func<SettingsRegistry> EditorLookup;

        /// <summary>The game's Settings Registry, or null when there is none.</summary>
        internal static SettingsRegistry Find()
        {
            if (EditorLookup != null)
            {
                return EditorLookup();
            }

            SettingsRegistry[] loaded = Resources.FindObjectsOfTypeAll<SettingsRegistry>();
            if (loaded.Length == 0)
            {
                return null;
            }
            return loaded[0];
        }
    }
}
