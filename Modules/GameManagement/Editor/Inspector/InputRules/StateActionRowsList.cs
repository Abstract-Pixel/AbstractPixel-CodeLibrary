using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>
    /// A foldout panel of input actions (the same panel as Parents): the list name and a count in the header, a footer with + and −
    /// (like Parents), then one numbered row per action with its own Remove button. An empty list says so and names the fix, and
    /// empty rows share one warning line. Used twice in the "Open and close" group; each panel opens and closes on its own.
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

            // Same footer as the Parents list: the note on the left, + and − on the right. It sits above the rows so the buttons never move.
            VisualElement footer = new VisualElement();
            footer.AddToClassList("si-list-footer");
            footer.AddToClassList("si-action-rows-footer");
            emptyNote = new Label(_emptyText);
            emptyNote.AddToClassList("si-list-empty");
            footer.Add(emptyNote);
            footer.Add(new Button(AddRow) { text = "+", tooltip = "Add an action row. Drag an input action into it." });
            footer.Add(new Button(RemoveLastRow) { text = "−", tooltip = "Remove the last row" });
            Body.Add(footer);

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

        private void RemoveLastRow()
        {
            data.Update();
            int count = data.FindProperty(path).arraySize;
            if (count > 0)
            {
                RemoveRow(count - 1);
            }
        }

        // One row: the number, then two captioned lines (the action, and the map it belongs to), then Remove.
        private VisualElement MakeRow(int _index)
        {
            SerializedProperty element = data.FindProperty(path).GetArrayElementAtIndex(_index);
            VisualElement item = new VisualElement();
            item.AddToClassList("si-action-item");
            VisualElement row = new VisualElement();
            row.AddToClassList("si-action-row");

            Label index = new Label((_index + 1).ToString());
            index.AddToClassList("si-rank");
            row.Add(index);

            VisualElement body = new VisualElement();
            body.AddToClassList("si-action-row-body");
            ObjectField field = new ObjectField { objectType = typeof(InputActionReference), allowSceneObjects = false };
            field.AddToClassList("si-action-row-field");
            field.BindProperty(element);
            Label shownText = field.Q<Label>(className: "unity-object-field-display__label");
            shownText?.RegisterValueChangedCallback(_change => ShowName(field, field.value));
            VisualElement actionLine = Line("Action");
            actionLine.Add(field);
            body.Add(actionLine);
            VisualElement mapLine = Line("Map");
            mapLine.AddToClassList("si-map-line");
            Label map = new Label { enableRichText = false };
            map.AddToClassList("si-map-name");
            mapLine.Add(map);
            body.Add(mapLine);
            row.Add(body);

            Button remove = new Button(() => RemoveRow(_index)) { text = "Remove", tooltip = "Removes this row from the list" };
            remove.AddToClassList("si-action-row-remove");
            row.Add(remove);
            item.Add(row);
            HelpBox warning = new HelpBox("This row has no action, so it does nothing. Drag an input action into it, or remove the row.", HelpBoxMessageType.Warning);
            warning.AddToClassList("si-action-row-warning");
            item.Add(warning);
            field.RegisterValueChangedCallback(_change => Show(field, map, warning, _change.newValue));
            Show(field, map, warning, element.objectReferenceValue);
            return item;
        }

        private static VisualElement Line(string _caption)
        {
            VisualElement line = new VisualElement();
            line.AddToClassList("si-name-line");
            Label caption = new Label(_caption);
            caption.AddToClassList("si-name-caption");
            line.Add(caption);
            return line;
        }

        private static void Show(ObjectField _field, Label _map, VisualElement _warning, UnityEngine.Object _value)
        {
            _field.EnableInClassList("si-action-row-missing", _value == null);
            _warning.style.display = _value == null ? DisplayStyle.Flex : DisplayStyle.None;
            InputActionReference reference = _value as InputActionReference;
            InputAction action = reference != null ? reference.action : null;
            InputActionMap actionMap = action != null ? action.actionMap : null;
            _map.text = actionMap != null ? actionMap.name : "none: pick an action first";
            _field.tooltip = actionMap != null ? "Action: " + action.name + "\nMap: " + actionMap.name : "Pick an input action.";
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
