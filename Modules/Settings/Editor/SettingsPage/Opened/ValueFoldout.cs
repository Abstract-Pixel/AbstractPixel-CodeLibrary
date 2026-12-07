using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The Value foldout of an opened Setting. It changes with the kind: a range control for sliders, the options and a
    /// Default picked from them for lists, a toggle for on/off. Other kinds show their Default field as it is.
    /// </summary>
    internal static class ValueFoldout
    {
        // Fields another part of the opened Setting already shows (or the runtime owns, like CurrentValue).
        private static readonly string[] SHOWN_ELSEWHERE = { "IsEnabled", "CurrentValue", "Metadata", "DefaultValue", "MinValue", "MaxValue", "OptionDisplayNames", "dependencyRulesList" };

        internal static void Fill(VisualElement content, SerializedProperty setting, ISettingBackend backend, Action changeFinished)
        {
            AddDefault(content, setting, backend, changeFinished);
            content.Add(new CurrentValueRow(backend));
            AddKindFields(content, setting, backend);
        }

        private static void AddDefault(VisualElement content, SerializedProperty setting, ISettingBackend backend, Action changeFinished)
        {
            if (backend is FloatSliderSetting)
            {
                content.Add(Range(setting, false, changeFinished));
                return;
            }
            if (backend is IntSliderSetting)
            {
                content.Add(Range(setting, true, changeFinished));
                return;
            }
            if (backend is IOptionsSetting options)
            {
                AddList(content, setting, options);
                return;
            }
            PropertyField defaultField = new PropertyField(SettingProperties.Field(setting, "DefaultValue"), "Default");
            defaultField.tooltip = "The value a new player starts with, and the one Reset to Default goes back to.";
            content.Add(defaultField);
        }

        // Fields only one kind of Setting has (an audio Setting's mixer groups, the slider's display range, the FPS
        // counter's corner) are shown as they are, so the page never hides something a developer could set before.
        private static void AddKindFields(VisualElement content, SerializedProperty setting, ISettingBackend backend)
        {
            SerializedProperty child = setting.Copy();
            SerializedProperty end = setting.GetEndProperty();
            bool isFirst = true;
            while (child.NextVisible(isFirst) && !SerializedProperty.EqualContents(child, end))
            {
                isFirst = false;
                if (IsShownElsewhere(child.name, backend))
                {
                    continue;
                }
                if (IsList(child))
                {
                    content.Add(ListField(child.Copy(), null));
                    continue;
                }
                content.Add(new PropertyField(child.Copy()));
            }
        }

        private static bool IsList(SerializedProperty field)
        {
            return field.isArray && field.propertyType == SerializedPropertyType.Generic;
        }

        // A list drawn by a PropertyField inside the page's ScrollView squashes its items into a 14 px box (08b bug B1).
        // The Inspector's own IMGUI list has no such problem, so lists are drawn that way.
        private static VisualElement ListField(SerializedProperty list, GUIContent label)
        {
            IMGUIContainer container = new IMGUIContainer(() =>
            {
                if (list.serializedObject.targetObject == null)
                {
                    return;
                }
                list.serializedObject.Update();
                if (label == null)
                {
                    EditorGUILayout.PropertyField(list, true);
                }
                else
                {
                    EditorGUILayout.PropertyField(list, label, true);
                }
                list.serializedObject.ApplyModifiedProperties();
            });
            container.AddToClassList("settings-list-field");
            return container;
        }

        private static bool IsShownElsewhere(string fieldName, ISettingBackend backend)
        {
            string propertyName = fieldName.Replace("k__BackingField", "").Trim('<', '>');
            if (propertyName == "OptionValues")
            {
                // The Graphics Preset's tiers live in its Preset table.
                return backend is GraphicsPresetSetting;
            }
            return Array.IndexOf(SHOWN_ELSEWHERE, propertyName) >= 0;
        }

        private static VisualElement Range(SerializedProperty setting, bool isWholeNumbers, Action changeFinished)
        {
            SerializedProperty lowest = SettingProperties.Field(setting, "MinValue");
            SerializedProperty highest = SettingProperties.Field(setting, "MaxValue");
            SerializedProperty defaultValue = SettingProperties.Field(setting, "DefaultValue");
            RangeWithDefault start = new RangeWithDefault(Read(lowest), Read(highest), Read(defaultValue), isWholeNumbers);
            RangeWithDefaultField field = new RangeWithDefaultField(start);
            SerializedProperty displayLowest = SettingProperties.Field(setting, "DisplayMinValue");
            SerializedProperty displayHighest = SettingProperties.Field(setting, "DisplayMaxValue");
            if (displayLowest != null && displayHighest != null)
            {
                // The player sees the menu number (Render Scale 100), not the stored 0-1 value.
                field.DefaultText = _default => SliderDisplayText.For(new Vector2(field.Range.Lowest, field.Range.Highest), new Vector2(Read(displayLowest), Read(displayHighest)), _default);
                field.ShowDefaultAgain();
            }
            // Saved once when a drag ends or a box is confirmed, not on every mouse move:
            // writing the whole Registry asset per move made dragging lag.
            field.ChangeFinished += () =>
            {
                Save(field.Range, lowest, highest, defaultValue);
                // A whole drag becomes one Undo step.
                Undo.IncrementCurrentGroup();
                changeFinished();
            };
            return field;
        }

        private static float Read(SerializedProperty number)
        {
            if (number.propertyType == SerializedPropertyType.Integer)
            {
                return number.intValue;
            }
            return number.floatValue;
        }

        private static void Save(RangeWithDefault range, SerializedProperty lowest, SerializedProperty highest, SerializedProperty defaultValue)
        {
            Write(lowest, range.Lowest);
            Write(highest, range.Highest);
            Write(defaultValue, range.Default);
            Undo.SetCurrentGroupName("Change Setting range");
            lowest.serializedObject.ApplyModifiedProperties();
        }

        private static void Write(SerializedProperty number, float value)
        {
            if (number.propertyType == SerializedPropertyType.Integer)
            {
                number.intValue = (int)Math.Round(value);
                return;
            }
            number.floatValue = value;
        }

        private static void AddList(VisualElement content, SerializedProperty setting, IOptionsSetting options)
        {
            SerializedProperty defaultIndex = SettingProperties.Field(setting, "DefaultValue");
            List<string> names = OptionNames(options);
            if (names.Count == 0)
            {
                content.Add(PageParts.Hint("This list is built when the game runs (for example from the player's screen), so its Default is the first choice the player's machine offers."));
                return;
            }
            int startIndex = Math.Max(0, Math.Min(defaultIndex.intValue, names.Count - 1));
            PopupField<string> picker = new PopupField<string>("Default", names, startIndex);
            picker.tooltip = "The choice a new player starts with.";
            picker.RegisterValueChangedCallback(_change =>
            {
                defaultIndex.intValue = names.IndexOf(_change.newValue);
                Undo.SetCurrentGroupName("Change Setting Default");
                defaultIndex.serializedObject.ApplyModifiedProperties();
            });
            content.Add(picker);
            SerializedProperty shownNames = SettingProperties.Field(setting, "OptionDisplayNames");
            if (shownNames != null)
            {
                GUIContent optionsLabel = new GUIContent("Options", "The names the player sees, in menu order.");
                content.Add(ListField(shownNames.Copy(), optionsLabel));
            }
        }

        private static List<string> OptionNames(IOptionsSetting options)
        {
            List<string> names = new List<string>();
            string[] shown = options.OptionDisplayNames;
            if (shown == null)
            {
                return names;
            }
            for (int index = 0; index < shown.Length; index++)
            {
                string name = string.IsNullOrEmpty(shown[index]) ? "Choice " + (index + 1) : shown[index];
                // A popup cannot hold two equal names, so a repeat gets its place added.
                names.Add(names.Contains(name) ? name + " (" + (index + 1) + ")" : name);
            }
            return names;
        }
    }
}
