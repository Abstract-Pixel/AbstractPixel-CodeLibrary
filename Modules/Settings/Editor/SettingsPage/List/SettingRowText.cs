using System;
using System.Globalization;
using System.Reflection;
using UnityEditor;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>The words one Setting row shows: its kind, its Default and what a scene needs for it.</summary>
    internal static class SettingRowText
    {
        internal const string NO_SCENE_SETUP = "No scene setup needed";

        internal static string Kind(ISettingBackend setting)
        {
            if (setting is FloatSliderSetting || setting is IntSliderSetting)
            {
                return "Slider";
            }
            if (setting is BoolSetting)
            {
                return "On/off";
            }
            if (setting is IOptionsSetting)
            {
                return "List";
            }
            return ObjectNames.NicifyVariableName(setting.GetType().Name);
        }

        internal static string DefaultValue(ISettingBackend setting)
        {
            PropertyInfo defaultProperty = setting.GetType().GetProperty("DefaultValue", BindingFlags.Public | BindingFlags.Instance);
            object value = defaultProperty != null ? defaultProperty.GetValue(setting) : null;
            if (value == null)
            {
                return "-";
            }
            if (value is bool isOn)
            {
                return isOn ? "On" : "Off";
            }
            if (value is float number)
            {
                return number.ToString("0.##", CultureInfo.InvariantCulture);
            }
            return value.ToString();
        }

        internal static string NeedsInScene(ISettingBackend setting)
        {
            NeedsApplierAttribute needs = setting.GetType().GetCustomAttribute<NeedsApplierAttribute>(true);
            if (needs == null || needs.ApplierType == null)
            {
                return NO_SCENE_SETUP;
            }
            return ObjectNames.NicifyVariableName(needs.ApplierType.Name) + " on " + needs.PlaceOnWhat;
        }

        internal static string Name(ISettingBackend setting)
        {
            string displayName = setting.Metadata.DisplayName;
            if (string.IsNullOrEmpty(displayName))
            {
                return ObjectNames.NicifyVariableName(setting.GetType().Name);
            }
            return displayName;
        }
    }
}
