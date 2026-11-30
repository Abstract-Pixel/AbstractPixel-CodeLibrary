using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// The pager under a page: two equal halves, a small "Previous" or "Next" over the page title, Next on the right.
    /// The order is the contents' order. The first page has no Previous and the last has no Next.
    /// </summary>
    public static class DocsPagerCards
    {
        public static VisualElement Create(DocsModule _module, string _page, Action<string> _open)
        {
            VisualElement pager = new VisualElement();
            pager.AddToClassList("docs-pager-cards");
            List<DocsContentsEntry> all = _module.Contents.Flatten();
            int index = all.FindIndex(_entry => _entry.Topic == _page);
            bool hasPrevious = index > 0;
            bool hasNext = index >= 0 && index < all.Count - 1;
            pager.Add(hasPrevious ? Card("Previous", all[index - 1], false, _open) : Spacer());
            pager.Add(hasNext ? Card("Next", all[index + 1], true, _open) : Spacer());
            return pager;
        }

        private static VisualElement Spacer()
        {
            VisualElement spacer = new VisualElement();
            spacer.AddToClassList("docs-pager-card-space");
            return spacer;
        }

        private static Button Card(string _caption, DocsContentsEntry _entry, bool _isNext, Action<string> _open)
        {
            Button card = new Button(() => _open(_entry.Topic));
            card.tooltip = "Opens " + _entry.Title;
            card.AddToClassList("docs-pager-card");
            card.EnableInClassList("docs-pager-card-next", _isNext);
            Label caption = new Label(_isNext ? _caption + " →" : "← " + _caption);
            caption.AddToClassList("docs-pager-card-caption");
            card.Add(caption);
            Label title = new Label(_entry.Title);
            title.AddToClassList("docs-pager-card-title");
            card.Add(title);
            return card;
        }
    }
}
