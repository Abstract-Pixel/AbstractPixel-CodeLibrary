using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Builds the debugger window's UI and keeps it in step with the live machine's journal.</summary>
    internal class DebuggerWindowView
    {
        private const string FolderPath = "Packages/com.abstractpixel.library/Modules/GameManagement/Editor/Debugger/Window/";
        private const string ActiveSortClass = "gm-sort-option-active";
        private const string NoTransitionsText = "No transitions yet.";
        private const string NothingMatchesText = "No records match the filter.";

        // Links grey out when their requester is destroyed or renamed; the journal does not move then, so rows are rebound on a timer.
        private const int PollsBetweenLinkChecks = 5;

        // The rows need about 740 px for all columns. Below that the Reason goes on its own line instead of off-screen.
        private const float NarrowBelowWidth = 740f;
        private const string NarrowClass = "gm-narrow";

        /// <summary>Raised when the person changes the filter or the order, so the window can remember them.</summary>
        public Action<JournalOutcomes, bool> ViewChanged;

        private readonly ListView list;
        private readonly VisualElement debuggerRoot;
        private readonly VisualElement detailsPane;
        private readonly VisualElement journalHeader;
        private readonly Label emptyLabel;
        private readonly Label entryCount;
        private readonly Label toggleHint;
        private readonly Button newestButton;
        private readonly Button oldestButton;
        private readonly VisualTreeAsset rowTemplate;
        private readonly List<JournalRow> rows = new List<JournalRow>();

        private JournalOutcomes shown;
        private bool newestFirst;
        private bool isNarrow;
        private TransitionRecord selected;
        private GameStateMachine shownMachine;
        private int shownVersion = -1;
        private int pollsSinceLinkCheck;

        public DebuggerWindowView(VisualElement _root, JournalOutcomes _shown, bool _newestFirst)
        {
            shown = _shown;
            newestFirst = _newestFirst;

            VisualTreeAsset tree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(FolderPath + "DebuggerWindow.uxml");
            rowTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(FolderPath + "JournalRow.uxml");
            if (tree == null || rowTemplate == null)
            {
                _root.Add(new Label("The debugger window's layout files are missing from the library. Reimport the library."));
                return;
            }

            tree.CloneTree(_root);
            debuggerRoot = _root.Q<VisualElement>(className: "gm-debugger");
            list = _root.Q<ListView>("journalList");
            detailsPane = _root.Q<VisualElement>("detailsPane");
            journalHeader = _root.Q<VisualElement>("journalHeader");
            emptyLabel = _root.Q<Label>("emptyLabel");
            entryCount = _root.Q<Label>("entryCount");
            toggleHint = _root.Q<Label>("toggleHint");
            newestButton = _root.Q<Button>("sortNewest");
            oldestButton = _root.Q<Button>("sortOldest");
            SetUpList();
            SetUpToolbar(_root);
            debuggerRoot.RegisterCallback<GeometryChangedEvent>(_event => ApplyWidth(_event.newRect.width));
            DetailsFooter.Show(detailsPane, RowDetails.NothingSelected());
        }

        /// <summary>Picks the layout for the window width: all columns on one line, or the narrow layout with the Reason below.</summary>
        public void ApplyWidth(float _width)
        {
            bool narrow = _width < NarrowBelowWidth;
            if (narrow == isNarrow)
            {
                return;
            }

            isNarrow = narrow;
            debuggerRoot.EnableInClassList(NarrowClass, narrow);
            // Wrapped rows are taller, so the list measures them again. The narrow rows fit, so there is no sideways scroll.
            list.horizontalScrollingEnabled = !narrow;
            list.Rebuild();
        }

        /// <summary>Redraws only when a Play session started or ended, or the journal got a new record.</summary>
        public void RefreshIfJournalMoved()
        {
            GameStateMachine machine = CurrentMachine();
            int version = machine != null ? machine.Journal.Version : 0;
            if (machine != shownMachine || version != shownVersion)
            {
                Refresh();
                return;
            }

            pollsSinceLinkCheck++;
            if (pollsSinceLinkCheck >= PollsBetweenLinkChecks && rows.Count > 0)
            {
                pollsSinceLinkCheck = 0;
                list.RefreshItems();
            }
        }

        public void Refresh()
        {
            if (list == null)
            {
                return;
            }

            GameStateMachine machine = CurrentMachine();
            if (machine != shownMachine)
            {
                selected = null;
            }
            shownMachine = machine;
            pollsSinceLinkCheck = 0;
            shownVersion = machine != null ? machine.Journal.Version : 0;

            List<TransitionRecord> records = machine != null ? machine.Journal.Records.ToList() : new List<TransitionRecord>();
            rows.Clear();
            rows.AddRange(JournalRows.Build(records, shown, newestFirst));
            ShowToggleHint();
            list.itemsSource = rows;
            list.Rebuild();
            ShowCountAndEmptyText(records.Count);
            KeepSelection(records);
        }

        private void ShowToggleHint()
        {
            GameManagementSettings settings = GameManagementSettingsSource.Find();
            InputActionReference reference = settings != null ? settings.DebuggerToggleAction : null;
            InputAction action = reference != null ? reference.action : null;
            string binding = action != null ? action.GetBindingDisplayString() : null;
            toggleHint.text = DebuggerToggleHint.For(DebuggerEditorHookup.CurrentKey(), binding, action != null ? action.name : null);
        }

        private static GameStateMachine CurrentMachine()
        {
            return GameStates.HasMachine ? GameStates.Machine : null;
        }

        private GameStateCatalog CurrentCatalog()
        {
            GameManagementSettings settings = GameManagementSettingsSource.Find();
            return settings != null ? settings.Catalog : null;
        }

        private void SetUpList()
        {
            list.makeItem = () => JournalRowView.Make(rowTemplate);
            list.bindItem = (_element, _index) => JournalRowView.Bind(_element, rows[_index]);
            list.selectionChanged += OnSelectionChanged;

            // The rows are wider than a narrow window and scroll sideways; the column headers must travel with them.
            Scroller sideways = list.Q<ScrollView>().horizontalScroller;
            sideways.valueChanged += _offset => journalHeader.style.translate = new Translate(-_offset, 0f);
        }

        private void SetUpToolbar(VisualElement _root)
        {
            EnumFlagsField filter = new EnumFlagsField(shown);
            filter.AddToClassList("gm-flags-filter");
            filter.tooltip = "Which kinds of records the list shows. Refused alone shows only refusals.";
            filter.RegisterValueChangedCallback(_event =>
            {
                shown = (JournalOutcomes)_event.newValue;
                OnViewChanged();
            });
            _root.Q<VisualElement>("outcomeFilterHost").Add(filter);

            newestButton.clicked += () => SetOrder(true);
            oldestButton.clicked += () => SetOrder(false);
            ShowSortState();
        }

        private void SetOrder(bool _newestFirst)
        {
            newestFirst = _newestFirst;
            OnViewChanged();
        }

        private void OnViewChanged()
        {
            ShowSortState();
            ViewChanged?.Invoke(shown, newestFirst);
            Refresh();
        }

        private void ShowSortState()
        {
            newestButton.EnableInClassList(ActiveSortClass, newestFirst);
            oldestButton.EnableInClassList(ActiveSortClass, !newestFirst);
        }

        private void ShowCountAndEmptyText(int _total)
        {
            entryCount.text = rows.Count == _total ? _total + " entries" : rows.Count + " of " + _total + " entries";
            emptyLabel.text = _total == 0 ? NoTransitionsText : NothingMatchesText;
            emptyLabel.style.display = rows.Count == 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // The records are the same objects from one refresh to the next, so the selection follows the record, not its position.
        private void KeepSelection(List<TransitionRecord> _records)
        {
            int index = rows.FindIndex(_row => _row.Record == selected);
            if (index < 0)
            {
                list.ClearSelection();
                selected = null;
                DetailsFooter.Show(detailsPane, RowDetails.NothingSelected());
                return;
            }
            list.SetSelectionWithoutNotify(new[] { index });
            DetailsFooter.Show(detailsPane, RowDetails.From(selected, CurrentCatalog()));
        }

        private void OnSelectionChanged(IEnumerable<object> _items)
        {
            JournalRow row = _items.OfType<JournalRow>().FirstOrDefault();
            selected = row != null ? row.Record : null;
            DetailsFooter.Show(detailsPane, row != null ? RowDetails.From(row.Record, CurrentCatalog()) : RowDetails.NothingSelected());
        }
    }
}
