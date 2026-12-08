using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Writes the Setting's name and a sample value into a Row's texts while the menu is built, so the Row shows real names in
    /// Edit mode and not the prefab's placeholders (Play mode writes them again from the live Setting). Safe to run again.
    /// </summary>
    internal static class RowPreviewText
    {
        private const string TEXT_PROPERTY = "m_text";

        internal static void Apply(MonoBehaviour row, ISettingBackend setting)
        {
            SerializedObject rowData = new SerializedObject(row);
            SetTextOf(rowData.FindProperty("settingTextName"), setting.Metadata.DisplayName);
            SetTextOf(rowData.FindProperty("settingValueText"), SliderSample(rowData, setting));
            SetTextOf(CaptionOf(rowData.FindProperty("targetDropDown")), DropdownSample(setting));
        }

        private static string SliderSample(SerializedObject rowData, ISettingBackend setting)
        {
            FloatSliderSetting slider = setting as FloatSliderSetting;
            if (slider == null || rowData.FindProperty("settingValueText") == null)
            {
                return null;
            }
            SerializedProperty prefix = rowData.FindProperty("DISPLAY_TEXT_PREFIX");
            string suffix = prefix == null ? string.Empty : prefix.stringValue;
            return slider.DisplayValueFor(slider.CurrentValue).ToString("0") + suffix;
        }

        private static string DropdownSample(ISettingBackend setting)
        {
            IOptionsSetting options = setting as IOptionsSetting;
            if (options == null || options.OptionDisplayNames == null || options.OptionDisplayNames.Length == 0)
            {
                return null;
            }
            return options.OptionDisplayNames[0];
        }

        // The dropdown's caption is the text that shows the chosen option.
        private static SerializedProperty CaptionOf(SerializedProperty dropdown)
        {
            if (dropdown == null || dropdown.objectReferenceValue == null)
            {
                return null;
            }
            return new SerializedObject(dropdown.objectReferenceValue).FindProperty("m_CaptionText");
        }

        private static void SetTextOf(SerializedProperty textReference, string text)
        {
            if (textReference == null || textReference.objectReferenceValue == null || string.IsNullOrEmpty(text))
            {
                return;
            }
            SerializedObject textData = new SerializedObject(textReference.objectReferenceValue);
            SerializedProperty property = textData.FindProperty(TEXT_PROPERTY);
            if (property == null)
            {
                return;
            }
            property.stringValue = text;
            textData.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
