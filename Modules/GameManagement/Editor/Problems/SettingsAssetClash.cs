using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>The Problems row for a project that has more than one settings asset.</summary>
    internal static class SettingsAssetClash
    {
        /// <summary>The row for the settings the project uses, or null when it has no other settings asset.</summary>
        public static StateProblem Find(GameManagementSettings _used)
        {
            if (_used == null)
            {
                return null;
            }
            return Describe(AssetDatabase.GetAssetPath(_used), GameManagementSettingsAssets.OtherPaths(_used));
        }

        public static StateProblem Describe(string _usedPath, List<string> _otherPaths)
        {
            if (_otherPaths.Count == 0)
            {
                return null;
            }
            string others = string.Join(", ", _otherPaths);
            return new StateProblem
            {
                Kind = StateProblemKind.ExtraSettingsAsset,
                IsError = false,
                Message = "There is more than one game management settings asset. " + _usedPath + " is the one used (the one in Player Settings > "
                    + "Preloaded Assets comes first, then the first path in alphabetical order). Not used: " + others + ".",
                FixLabel = "Show other asset",
                FixTooltip = "Selects " + _otherPaths[0] + " in the Project window, so you can delete it or move it out of the project"
            };
        }

        /// <summary>Selects the first unused asset in the Project window.</summary>
        public static void ShowOther(GameManagementSettings _used)
        {
            List<string> others = GameManagementSettingsAssets.OtherPaths(_used);
            if (others.Count == 0)
            {
                return;
            }
            Object other = AssetDatabase.LoadAssetAtPath<Object>(others[0]);
            Selection.activeObject = other;
            EditorGUIUtility.PingObject(other);
        }
    }
}
