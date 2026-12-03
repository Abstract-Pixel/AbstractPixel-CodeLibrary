using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.Core.Editor.UI
{
    /// <summary>
    /// A bound list for custom inspectors and settings pages. A header row holds an open/close arrow, the title, the
    /// row count and the + and - buttons. Each row starts with its number. Add and Remove go through the serialized
    /// property, so Undo and the asset's dirty flag work like in the default list.
    /// </summary>
    public static class HeaderListView
    {
        private static readonly Color HeaderColor = new Color(1f, 1f, 1f, 0.05f);
        private static readonly Color MutedText = new Color(0.82f, 0.82f, 0.82f, 0.62f);

        /// <summary>The list as one element. <paramref name="_onRowsAdded"/> gets the new row numbers so a module can clean them.</summary>
        public static VisualElement Create(SerializedObject _owner, SerializedProperty _list, string _title, Action<IEnumerable<int>> _onRowsAdded)
        {
            VisualElement root = new VisualElement();
            root.name = "headerList";

            ListView listView = new ListView();
            listView.bindingPath = _list.propertyPath;
            listView.showBorder = true;
            listView.showFoldoutHeader = false;
            listView.showAddRemoveFooter = false;
            listView.showBoundCollectionSize = false;
            listView.reorderable = true;
            listView.reorderMode = ListViewReorderMode.Animated;
            listView.virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight;
            listView.selectionType = SelectionType.Single;
            listView.makeItem = MakeRow;
            listView.bindItem = (_row, _index) => BindRow(_row, _index, _list);

            Label count = new Label();
            count.name = "rowCount";
            VisualElement header = BuildHeader(_title, count, listView, _list, _onRowsAdded, _owner);
            root.Add(header);
            root.Add(listView);
            root.Bind(_owner);
            UpdateCount(count, _list);
            root.TrackPropertyValue(_list, _changed => UpdateCount(count, _list));
            return root;
        }

        // The row is connected to its list element here, so every row shows the element's own fields.
        private static void BindRow(VisualElement _row, int _index, SerializedProperty _list)
        {
            _row.Q<Label>("rowNumber").text = (_index + 1).ToString();
            if (_index >= _list.arraySize)
            {
                return;
            }
            _row.Q<PropertyField>().BindProperty(_list.GetArrayElementAtIndex(_index));
        }

        private static VisualElement MakeRow()
        {
            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            Label number = new Label();
            number.name = "rowNumber";
            number.style.width = 22;
            number.style.flexShrink = 0;
            number.style.unityTextAlign = TextAnchor.MiddleRight;
            number.style.marginRight = 4;
            number.style.color = MutedText;
            row.Add(number);
            PropertyField field = new PropertyField();
            field.style.flexGrow = 1;
            field.style.flexShrink = 1;
            row.Add(field);
            return row;
        }

        private static VisualElement BuildHeader(string _title, Label _count, ListView _listView, SerializedProperty _list, Action<IEnumerable<int>> _onRowsAdded, SerializedObject _owner)
        {
            VisualElement header = new VisualElement();
            header.style.flexDirection = FlexDirection.Row;
            header.style.alignItems = Align.Center;
            header.style.backgroundColor = HeaderColor;
            header.style.paddingLeft = 4;
            header.style.paddingRight = 4;
            header.style.paddingTop = 2;
            header.style.paddingBottom = 2;

            Foldout arrow = new Foldout();
            arrow.text = _title;
            arrow.value = true;
            arrow.style.flexGrow = 1;
            arrow.style.unityFontStyleAndWeight = FontStyle.Bold;
            arrow.RegisterValueChangedCallback(_event => _listView.style.display = _event.newValue ? DisplayStyle.Flex : DisplayStyle.None);
            header.Add(arrow);

            _count.style.color = MutedText;
            _count.style.marginRight = 8;
            header.Add(_count);
            header.Add(MakeButton("+", "Add a row at the end", () => AddRow(_owner, _list, _onRowsAdded)));
            header.Add(MakeButton("-", "Remove the selected row, or the last row when none is selected", () => RemoveRow(_owner, _list, _listView)));
            return header;
        }

        private static Button MakeButton(string _text, string _tooltip, Action _clicked)
        {
            Button button = new Button(_clicked);
            button.text = _text;
            button.tooltip = _tooltip;
            button.style.width = 22;
            button.style.marginLeft = 2;
            button.style.marginRight = 0;
            return button;
        }

        private static void AddRow(SerializedObject _owner, SerializedProperty _list, Action<IEnumerable<int>> _onRowsAdded)
        {
            int index = _list.arraySize;
            _list.InsertArrayElementAtIndex(index);
            _owner.ApplyModifiedProperties();
            if (_onRowsAdded != null)
            {
                _onRowsAdded(new int[] { index });
            }
        }

        private static void RemoveRow(SerializedObject _owner, SerializedProperty _list, ListView _listView)
        {
            if (_list.arraySize == 0)
            {
                return;
            }
            int index = _listView.selectedIndex >= 0 ? _listView.selectedIndex : _list.arraySize - 1;
            _list.DeleteArrayElementAtIndex(index);
            _owner.ApplyModifiedProperties();
        }

        private static void UpdateCount(Label _count, SerializedProperty _list)
        {
            _count.text = _list.arraySize.ToString();
        }
    }
}
