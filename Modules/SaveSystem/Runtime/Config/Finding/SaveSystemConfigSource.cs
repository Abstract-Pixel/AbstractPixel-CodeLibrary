using System;
using UnityEngine;

namespace AbstractPixel.SaveSystem
{
    /// <summary>Finds the save system config at runtime. Same method as the scene system and Game Management settings.</summary>
    /// <remarks>
    /// - A build loads the config with Player Settings > Preloaded Assets before the first scene.
    /// - The Editor does not load Preloaded Assets for Play, so the save system's editor code sets a lookup that finds the asset by type.
    /// </remarks>
    internal static class SaveSystemConfigSource
    {
        /// <summary>Set by the save system's editor code when it loads. Null in a build.</summary>
#if UNITY_6000_7_OR_NEWER
        // The Editor sets this once when it loads. A statics cleanup at the start of Play would empty it for good.
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        internal static Func<SaveSystemConfigSO> EditorLookup;

        /// <summary>The project's save system config, or null when there is none.</summary>
        internal static SaveSystemConfigSO FindSaveSystemConfig()
        {
            if (EditorLookup != null)
            {
                SaveSystemConfigSO fromEditor = EditorLookup();
                if (fromEditor != null)
                {
                    return fromEditor;
                }
            }

            SaveSystemConfigSO[] loaded = Resources.FindObjectsOfTypeAll<SaveSystemConfigSO>();
            if (loaded.Length == 0)
            {
                return null;
            }
            return loaded[0];
        }
    }
}
