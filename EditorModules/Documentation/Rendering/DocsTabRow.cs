using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// One row of joined tab buttons with a thin line between them. The picked tab is lit. Any block that needs
    /// "pick one of these" can use it; it knows nothing about what the tabs mean.
    /// </summary>
    public sealed class DocsTabRow
    {
        public const string RowClass = "docs-tab-row";
        public const string TabClass = "docs-tab";
        public const string LastTabClass = "docs-tab-last";
        public const string SelectedClass = "docs-tab-selected";

        public VisualElement Root { get; }
        private readonly List<Button> tabs = new List<Button>();

        /// <param name="_picked">Called with the tab's index when the reader clicks a tab.</param>
        public DocsTabRow(IList<string> _labels, Action<int> _picked)
        {
            Root = new VisualElement();
            Root.AddToClassList(RowClass);
            for (int index = 0; index < _labels.Count; index++)
            {
                int picked = index;
                Button tab = new Button();
                tab.text = _labels[index];
                tab.AddToClassList(TabClass);
                tab.EnableInClassList(LastTabClass, index == _labels.Count - 1);
                tab.clicked += () =>
                {
                    Select(picked);
                    _picked(picked);
                };
                tabs.Add(tab);
                Root.Add(tab);
            }
        }

        /// <summary>Lights one tab and unlights the rest. Does not call the picked action.</summary>
        public void Select(int _index)
        {
            for (int index = 0; index < tabs.Count; index++)
            {
                tabs[index].EnableInClassList(SelectedClass, index == _index);
            }
        }
    }
}
