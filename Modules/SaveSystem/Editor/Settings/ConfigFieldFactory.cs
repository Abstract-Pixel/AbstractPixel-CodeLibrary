using UnityEditor;
using UnityEditor.UIElements;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>Makes a bound field for one setting of the save system config, so the settings page and the onboarding edit settings the same way (with Undo).</summary>
    internal static class ConfigFieldFactory
    {
        /// <summary>The field for a config setting, by its property name (for example "SaveOnQuit").</summary>
        internal static PropertyField Create(SerializedObject configData, string propertyName, string label)
        {
            SerializedProperty property = configData.FindProperty("<" + propertyName + ">k__BackingField");
            PropertyField field = new PropertyField(property, label);
            field.tooltip = property.tooltip;
            field.Bind(configData);
            return field;
        }
    }
}
