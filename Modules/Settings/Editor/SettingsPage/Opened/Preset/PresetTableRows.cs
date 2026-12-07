using System.Collections.Generic;
using UnityEditor;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The rules of the Preset table: one row per Setting any tier controls, found by its saved type name,
    /// and which value field of a mapping fits that Setting's value.
    /// </summary>
    internal static class PresetTableRows
    {
        internal const string TARGET_NAME = "TargetSettingType.selectedClassAssemblyQualifiedName";

        internal static List<string> Rows(List<List<string>> targetsPerTier)
        {
            List<string> rows = new List<string>();
            foreach (List<string> tier in targetsPerTier)
            {
                foreach (string target in tier)
                {
                    if (!string.IsNullOrEmpty(target) && !rows.Contains(target))
                    {
                        rows.Add(target);
                    }
                }
            }
            return rows;
        }

        internal static int FindMapping(List<string> tierTargets, string target)
        {
            return tierTargets.IndexOf(target);
        }

        /// <summary>
        /// Takes one Setting out of one tier's mappings, so that tier leaves the Setting as the player set it.
        /// Returns false when the tier had no value for it. The caller applies the change and records Undo.
        /// </summary>
        internal static bool RemoveMapping(SerializedProperty tierMappings, string target)
        {
            for (int index = 0; index < tierMappings.arraySize; index++)
            {
                string mappingTarget = tierMappings.GetArrayElementAtIndex(index).FindPropertyRelative(TARGET_NAME).stringValue;
                if (mappingTarget == target)
                {
                    tierMappings.DeleteArrayElementAtIndex(index);
                    return true;
                }
            }
            return false;
        }

        // Same choice as SettingOverrideMapping.ValueMatching, which the game uses when a tier is picked.
        internal static string ValueFieldName(object currentValue)
        {
            if (currentValue is int)
            {
                return "IntValue";
            }
            if (currentValue is float)
            {
                return "FloatValue";
            }
            if (currentValue is bool)
            {
                return "BoolValue";
            }
            return "StringValue";
        }
    }
}
