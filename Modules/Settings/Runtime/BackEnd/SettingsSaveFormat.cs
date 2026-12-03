using System;
using System.Collections.Generic;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// The one place that knows the settings file keeps a table per value type (int, float, bool, string).
    /// Keys and tables match what shipped, so old saves keep loading.
    /// </summary>
    internal static class SettingsSaveFormat
    {
        public static void Write(SettingsDTO dataTransferObject, string saveKey, object value)
        {
            Remove(dataTransferObject, saveKey);

            if (value is int integerValue)
            {
                dataTransferObject.IntegerSettings[saveKey] = integerValue;
            }
            else if (value is float floatValue)
            {
                dataTransferObject.FloatSettings[saveKey] = floatValue;
            }
            else if (value is bool booleanValue)
            {
                dataTransferObject.BooleanSettings[saveKey] = booleanValue;
            }
            else if (value is string stringValue)
            {
                dataTransferObject.StringSettings[saveKey] = stringValue;
            }
            else
            {
                throw new NotSupportedException($"[Settings] '{saveKey}' has a {value?.GetType().Name ?? "null"} value. The settings file stores int, float, bool and string only: save one of those.");
            }
        }

        public static bool TryRead(SettingsDTO dataTransferObject, string saveKey, out object value)
        {
            value = null;

            if (dataTransferObject.IntegerSettings.TryGetValue(saveKey, out int integerValue))
            {
                value = integerValue;
            }
            else if (dataTransferObject.FloatSettings.TryGetValue(saveKey, out float floatValue))
            {
                value = floatValue;
            }
            else if (dataTransferObject.BooleanSettings.TryGetValue(saveKey, out bool booleanValue))
            {
                value = booleanValue;
            }
            else if (dataTransferObject.StringSettings.TryGetValue(saveKey, out string stringValue))
            {
                value = stringValue;
            }

            return value != null;
        }

        public static void Remove(SettingsDTO dataTransferObject, string saveKey)
        {
            dataTransferObject.IntegerSettings.Remove(saveKey);
            dataTransferObject.FloatSettings.Remove(saveKey);
            dataTransferObject.BooleanSettings.Remove(saveKey);
            dataTransferObject.StringSettings.Remove(saveKey);
        }

        /// <summary>The class name first, then every old name from [SettingSaveKey].</summary>
        public static List<string> KeysToRead(Type settingType)
        {
            List<string> keys = new List<string>();
            keys.Add(settingType.Name);

            object[] oldKeyAttributes = settingType.GetCustomAttributes(typeof(SettingSaveKeyAttribute), false);
            foreach (SettingSaveKeyAttribute oldKeyAttribute in oldKeyAttributes)
            {
                keys.Add(oldKeyAttribute.OldSaveKey);
            }

            return keys;
        }
    }
}
