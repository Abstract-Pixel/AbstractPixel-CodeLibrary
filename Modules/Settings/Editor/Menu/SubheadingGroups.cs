using System.Collections.Generic;
using System.Reflection;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Puts Settings that share a subheading next to each other, so each subheading is made once above one block of Rows.
    /// The Registry order is kept inside a block, and blocks go in the order of their first Setting.
    /// </summary>
    internal static class SubheadingGroups
    {
        internal static List<ISettingBackend> InOrder(IEnumerable<ISettingBackend> settings)
        {
            List<string> groupOrder = new List<string>();
            Dictionary<string, List<ISettingBackend>> groups = new Dictionary<string, List<ISettingBackend>>();
            foreach (ISettingBackend setting in settings)
            {
                string key = SubheadingOf(setting);
                if (groups.ContainsKey(key) == false)
                {
                    groups[key] = new List<ISettingBackend>();
                    groupOrder.Add(key);
                }
                groups[key].Add(setting);
            }

            List<ISettingBackend> ordered = new List<ISettingBackend>();
            foreach (string key in groupOrder)
            {
                ordered.AddRange(groups[key]);
            }
            return ordered;
        }

        // Settings with no subheading share the empty key, so they stay together too.
        private static string SubheadingOf(ISettingBackend setting)
        {
            SettingSubheadingAttribute subheading = setting.GetType().GetCustomAttribute<SettingSubheadingAttribute>(false);
            if (subheading == null)
            {
                return string.Empty;
            }
            return subheading.Text;
        }
    }
}
