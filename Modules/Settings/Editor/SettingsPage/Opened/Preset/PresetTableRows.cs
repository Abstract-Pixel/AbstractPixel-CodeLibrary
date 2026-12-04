using System.Collections.Generic;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The rules of the Preset table: one row per Setting any tier controls, found by its saved type name,
    /// and which value field of a mapping fits that Setting's value.
    /// </summary>
    internal static class PresetTableRows
    {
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
