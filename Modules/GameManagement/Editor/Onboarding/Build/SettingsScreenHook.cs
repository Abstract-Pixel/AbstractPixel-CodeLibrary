using System;
using AbstractPixel.Core.Editor;
using UnityEditor;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Finds a module that can make the Settings screen (the Settings module), without referencing it.</summary>
    internal static class SettingsScreenHook
    {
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
