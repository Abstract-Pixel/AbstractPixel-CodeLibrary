using System;
using System.Reflection;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// What the Saving foldout says. The Save Key is the Setting's class name, so "changing" it means renaming the
    /// class; the page never renames code, it explains what a rename costs and how to keep players' values.
    /// </summary>
    internal static class SavingText
    {
        internal const string KEEP_IT_HINT = "Players' saved values are stored under this key. Keep it when you rename the Setting.";

        internal static string SaveKey(ISettingBackend setting)
        {
            return setting.SaveKey;
        }

        /// <summary>Old keys this Setting still reads, from its [SettingSaveKey] attributes, comma separated.</summary>
        internal static string OldKeys(ISettingBackend setting)
        {
            SettingSaveKeyAttribute[] oldKeys = (SettingSaveKeyAttribute[])setting.GetType().GetCustomAttributes(typeof(SettingSaveKeyAttribute), false);
            string[] names = new string[oldKeys.Length];
            for (int index = 0; index < oldKeys.Length; index++)
            {
                names[index] = oldKeys[index].OldSaveKey;
            }
            return string.Join(", ", names);
        }

        /// <summary>Null when the typed key is the current one; otherwise what players lose and how to avoid it.</summary>
        internal static string ChangeWarning(string currentKey, string typedKey)
        {
            string trimmed = typedKey == null ? "" : typedKey.Trim();
            if (string.Equals(trimmed, currentKey, StringComparison.Ordinal))
            {
                return null;
            }
            if (trimmed.Length == 0)
            {
                return "A Setting needs a Save Key. Players would lose their saved value.";
            }
            return "Players lose their saved value if the key changes. To use \"" + trimmed + "\", rename the class to "
                + trimmed + " and put [SettingSaveKey(\"" + currentKey + "\")] above it, so old saves still load.";
        }
    }
}
