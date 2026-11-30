using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>
    /// A foldout panel of input actions (the same panel as Parents): the list name and a count in the header, then an Add action
    /// button and one numbered row per action with its own Remove button. An empty list says so and names the fix. Used twice in the
    /// "Open and close" group, and each panel opens and closes on its own.
    /// </summary>
    internal class StateActionRowsList : StateListPanel
    {
        private readonly SerializedObject data;
        private readonly string path;
        private readonly Action changed;
        private readonly Label emptyNote;
        private readonly VisualElement rows = new VisualElement();
        private int shownCount = -1;

        public StateActionRowsList(SerializedObject _data, string _path, string _caption, string _emptyText, Action _changed)
            : base(_caption, _emptyText, "gm-state-" + _path)
        {
            data = _data;
            path = _path;
            changed = _changed;
            AddToClassList("si-action-rows");

            VisualElement header = new VisualElement();
            header.AddToClassList("si-action-rows-header");
            Button add = new Button(AddRow) { text = "Add action", tooltip = "Adds an empty row. Drag an input action into it." };
            add.AddToClassList("si-action-rows-add");
            header.Add(add);
            Body.Add(header);

            emptyNote = new Label(_emptyText);
            emptyNote.AddToClassList("si-inherited");
            Body.Add(emptyNote);
            Body.Add(rows);
            Refresh();
        }

        /// <summary>Rebuilds the rows when the number of actions changed. The fields follow their values on their own.</summary>
        public void Refresh()
        {
            data.Update();
            SerializedProperty list = data.FindProperty(path);
            ShowCount(list.arraySize);
            emptyNote.style.display = list.arraySize == 0 ? DisplayStyle.Flex : DisplayStyle.None;
            if (list.arraySize == shownCount)
            {
                return;
            }
            shownCount = list.arraySize;
            rows.Clear();
            for (int i = 0; i < list.arraySize; i++)
            {
                rows.Add(MakeRow(i));
            }
        }

        private VisualElement MakeRow(int _index)
        {
            SerializedProperty element = data.FindProperty(path).GetArrayElementAtIndex(_index);
            VisualElement row = new VisualElement();
            row.AddToClassList("si-action-row");

            Label index = new Label((_index + 1).ToString());
            index.AddToClassList("si-rank");
            row.Add(index);

            ObjectField field = new ObjectField { objectType = typeof(InputActionReference), allowSceneObjects = false };
            field.AddToClassList("si-action-row-field");
            field.BindProperty(element);
            Label shownText = field.Q<Label>(className: "unity-object-field-display__label");
            shownText?.RegisterValueChangedCallback(_change => ShowName(field, field.value));
            row.Add(field);

            Button remove = new Button(() => RemoveRow(_index)) { text = "Remove", tooltip = "Removes this row from the list" };
            remove.AddToClassList("si-action-row-remove");
            row.Add(remove);

            Label empty = new Label("This row has no action, so it does nothing. Drag an input action into it, or remove the row.");
            empty.AddToClassList("si-action-row-empty");
            row.Add(empty);
            field.RegisterValueChangedCallback(_change => Show(row, field, _change.newValue));
            Show(row, field, element.objectReferenceValue);
            return row;
        }

        private static void Show(VisualElement _row, ObjectField _field, UnityEngine.Object _value)
        {
            _row.Q<Label>(className: "si-action-row-empty").style.display = _value == null ? DisplayStyle.Flex : DisplayStyle.None;
            InputActionReference reference = _value as InputActionReference;
            InputAction action = reference != null ? reference.action : null;
            _field.tooltip = action != null && action.actionMap != null ? "Action: " + action.name + "\nMap: " + action.actionMap.name : "Pick an input action.";
            ShowName(_field, _value);
        }

        // Unity writes "Map/Action (Input Action Reference)" in the field, which is too long to read. Show the action's name.
        private static void ShowName(ObjectField _field, UnityEngine.Object _value)
        {
            Label text = _field.Q<Label>(className: "unity-object-field-display__label");
            InputActionReference reference = _value as InputActionReference;
            if (text != null && reference != null && reference.action != null)
            {
                ((INotifyValueChanged<string>)text).SetValueWithoutNotify(reference.action.name);
            }
        }

        internal void AddRow()
        {
            data.Update();
            SerializedProperty list = data.FindProperty(path);
            list.arraySize++;
            // Unity copies the last element into a new slot, which would list the same action twice.
            list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = null;
            data.ApplyModifiedProperties();
            Refresh();
            changed();
        }

        private void RemoveRow(int _index)
        {
            data.Update();
            SerializedProperty list = data.FindProperty(path);
            if (_index >= list.arraySize)
            {
                return;
            }
            list.GetArrayElementAtIndex(_index).objectReferenceValue = null;
            list.DeleteArrayElementAtIndex(_index);
            data.ApplyModifiedProperties();
            Refresh();
            changed();
        }
    }
}
