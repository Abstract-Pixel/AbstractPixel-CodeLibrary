using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// One cell of the Preset table: the value one tier gives one Setting. A list Setting gets a dropdown of its
    /// own options; a slider, toggle or text Setting gets the matching field.
    /// </summary>
    internal static class PresetCellField
    {
        internal static VisualElement Create(SerializedProperty mapping, ISettingBackend target)
        {
            if (target is IOptionsSetting options && options.OptionDisplayNames != null && options.OptionDisplayNames.Length > 0)
            {
                return OptionsDropdown(mapping.FindPropertyRelative("IntValue"), options.OptionDisplayNames);
            }
            object currentValue = target != null ? target.BoxedValue : 0f;
            SerializedProperty value = mapping.FindPropertyRelative(PresetTableRows.ValueFieldName(currentValue));
            VisualElement field = UnlabelledField(value);
            field.AddToClassList("settings-preset-cell");
            return field;
        }

        // A PropertyField always keeps room for a label, which left the number box too thin to read in a table cell.
        private static VisualElement UnlabelledField(SerializedProperty value)
        {
            BindableElement field = CreateFieldFor(value.propertyType);
            field.BindProperty(value);
            return field;
        }

        private static BindableElement CreateFieldFor(SerializedPropertyType kind)
        {
            switch (kind)
            {
                case SerializedPropertyType.Integer:
                    return new IntegerField();
                case SerializedPropertyType.Float:
                    return new FloatField();
                case SerializedPropertyType.Boolean:
                    return new Toggle();
                default:
                    return new TextField();
            }
        }

        private static VisualElement OptionsDropdown(SerializedProperty optionIndex, string[] names)
        {
            List<string> choices = new List<string>(names);
            int shownIndex = Math.Max(0, Math.Min(optionIndex.intValue, choices.Count - 1));
            PopupField<string> dropdown = new PopupField<string>(choices, shownIndex);
            dropdown.AddToClassList("settings-preset-cell");
            SerializedObject registryData = optionIndex.serializedObject;
            string path = optionIndex.propertyPath;
            dropdown.RegisterValueChangedCallback(_change =>
            {
                registryData.Update();
                registryData.FindProperty(path).intValue = choices.IndexOf(_change.newValue);
                Undo.SetCurrentGroupName("Change Preset value");
                registryData.ApplyModifiedProperties();
            });
            return dropdown;
        }
    }
}
