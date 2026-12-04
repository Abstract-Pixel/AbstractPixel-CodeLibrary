using UnityEditor;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Finds a Setting's saved fields inside the Registry, by the names Unity gives auto-property fields.</summary>
    internal static class SettingProperties
    {
        internal static string SettingPath(int groupIndex, int settingIndex)
        {
            return SettingsListOrder.SettingsListPath(groupIndex) + ".Array.data[" + settingIndex + "]";
        }

        /// <summary>The field behind a property such as DefaultValue: Unity saves it as &lt;DefaultValue&gt;k__BackingField.</summary>
        internal static SerializedProperty Field(SerializedProperty setting, string propertyName)
        {
            SerializedProperty field = setting.FindPropertyRelative("<" + propertyName + ">k__BackingField");
            if (field != null)
            {
                return field;
            }
            return setting.FindPropertyRelative(propertyName);
        }
    }
}
