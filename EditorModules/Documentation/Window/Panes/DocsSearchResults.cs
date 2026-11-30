using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>The list of search hits that replaces the contents tree while the search field has text.</summary>
    public class DocsSearchResults
    {
        private readonly DocsModule module;
        private readonly Action<string> open;
        private readonly List<DocsSearch.Result> shownResults = new List<DocsSearch.Result>();

        public ListView View { get; private set; }

        public int Count
        {
            get { return shownResults.Count; }
        }

        /// <param name="_open">Called with the topic of a hit the reader chose.</param>
        public DocsSearchResults(DocsModule _module, Action<string> _open)
        {
            module = _module;
            open = _open;
            View = Build();
        }

        /// <summary>Fills the list with the hits for a query. An empty query leaves it empty.</summary>
        public void Show(string _query)
        {
            shownResults.Clear();
            if (!string.IsNullOrEmpty(_query))
            {
                shownResults.AddRange(module.Search.Find(_query));
            }
            View.RefreshItems();
        }

        /// <summary>Opens the best hit. Does nothing when there is none.</summary>
        public void OpenFirst()
        {
            if (shownResults.Count > 0)
            {
                open(shownResults[0].Topic);
            }
        }

        private ListView Build()
        {
            ListView list = new ListView();
            list.AddToClassList("docs-results");
            list.AddToClassList("docs-hidden");
            list.fixedItemHeight = 34;
            list.itemsSource = shownResults;
            list.makeItem = () =>
            {
                VisualElement row = new VisualElement();
                row.AddToClassList("docs-result");
                Label text = new Label();
                text.AddToClassList("docs-result-text");
                row.Add(text);
                Label category = new Label();
                category.AddToClassList("docs-result-category");
                row.Add(category);
                return row;
            };
            list.bindItem = (_element, _index) =>
            {
                DocsSearch.Result result = shownResults[_index];
                _element.Q<Label>(className: "docs-result-text").text = result.Text;
                _element.Q<Label>(className: "docs-result-category").text = result.Category;
                _element.tooltip = "Opens " + result.Text;
            };
            list.itemsChosen += _chosen => OpenChosen(_chosen);
            list.selectionChanged += _chosen => OpenChosen(_chosen);
            return list;
        }

        private void OpenChosen(IEnumerable<object> _items)
        {
            foreach (object item in _items)
            {
                DocsSearch.Result result = item as DocsSearch.Result;
                if (result != null)
                {
                    open(result.Topic);
                }
                return;
            }
        }
    }
}
