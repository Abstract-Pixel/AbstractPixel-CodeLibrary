using System;
using AbstractPixel.Core.Editor;
using UnityEditor;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Finds a module that can make the Settings screen (the Settings module), without referencing it.</summary>
    // SearchFolders is reset by tests, so Unity must not clear it too.
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class SettingsScreenHook
    {
        internal static readonly string[] WholeProject = { "Assets" };

        /// <summary>
        /// Where the setup looks for a Settings screen already made. Always the whole project, except in tests: they narrow
        /// it to their own temporary folder, so a game's real Settings screen does not change their result.
        /// </summary>
        internal static string[] SearchFolders = WholeProject;

        /// <summary>The first usable implementation, or null when no such module is in the project.</summary>
        internal static ISettingsScreenMaker Find()
        {
            foreach (Type type in TypeCache.GetTypesDerivedFrom<ISettingsScreenMaker>())
            {
                if (type.IsAbstract || type.IsInterface || type.GetConstructor(Type.EmptyTypes) == null)
                {
                    continue;
                }
                return (ISettingsScreenMaker)Activator.CreateInstance(type);
            }
            return null;
        }
    }
}
