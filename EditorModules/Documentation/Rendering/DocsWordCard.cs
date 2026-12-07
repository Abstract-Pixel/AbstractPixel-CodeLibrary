using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// A small floating card with a word's name and meaning, shown while the pointer is on a glossary word ("term:" link).
    /// One card per window, kept on the window's root so the docs style sheets reach it.
    /// </summary>
    public static class DocsWordCard
    {
        private const string CardName = "docs-word-card";
        private const float Width = 300f;
        private const float Gap = 6f;

        /// <summary>Shows the card under the pointer. The text is "Word: meaning", as a glossary tooltip is written.</summary>
        public static void Show(VisualElement _from, string _wordAndMeaning, Vector2 _pointer)
        {
            VisualElement root = RootOf(_from);
            if (root == null)
            {
                return;
            }
            int split = _wordAndMeaning.IndexOf(": ", System.StringComparison.Ordinal);
            string word = split < 0 ? _wordAndMeaning : _wordAndMeaning.Substring(0, split);
            string meaning = split < 0 ? "" : _wordAndMeaning.Substring(split + 2);
            VisualElement card = root.Q<VisualElement>(CardName);
            if (card == null)
            {
                card = Build();
                root.Add(card);
            }
            card.Q<Label>("docs-word-card-title").text = word;
            card.Q<Label>("docs-word-card-body").text = meaning;
            ApplyAccent(card, root);
            // The page is rebuilt after the card was first added, so without this the page text draws on top of the card.
            card.BringToFront();
            card.style.display = DisplayStyle.Flex;
            Place(card, root, _pointer);
        }

        public static void Hide(VisualElement _from)
        {
            VisualElement root = RootOf(_from);
            VisualElement card = root == null ? null : root.Q<VisualElement>(CardName);
            if (card != null)
            {
                card.style.display = DisplayStyle.None;
            }
        }

        private static VisualElement Build()
        {
            VisualElement card = new VisualElement();
            card.name = CardName;
            card.AddToClassList("docs-word-card");
            card.pickingMode = PickingMode.Ignore;
            Label title = new Label();
            title.name = "docs-word-card-title";
            title.AddToClassList("docs-word-card-title");
            Label body = new Label();
            body.name = "docs-word-card-body";
            body.AddToClassList("docs-word-card-body");
            // The word itself is the link to its glossary entry, so the card only says so. The card never takes the pointer.
            Label readMore = new Label("Click the word to read more in the Glossary");
            readMore.AddToClassList("docs-word-card-more");
            card.Add(title);
            card.Add(body);
            card.Add(readMore);
            return card;
        }

        // The module's accent colour is the toolbar's bottom line. The title and the card's left bar take it.
        private static void ApplyAccent(VisualElement _card, VisualElement _root)
        {
            VisualElement toolbar = _root.Q<VisualElement>(className: "docs-toolbar");
            if (toolbar == null || toolbar.resolvedStyle.borderBottomWidth < 1f)
            {
                return;
            }
            Color accent = toolbar.resolvedStyle.borderBottomColor;
            _card.style.borderLeftColor = accent;
            _card.Q<Label>("docs-word-card-title").style.color = accent;
            _card.Q<Label>(className: "docs-word-card-more").style.color = accent;
        }

        // Under the pointer, kept inside the window: moved left near the right edge, above the pointer near the bottom.
        private static void Place(VisualElement _card, VisualElement _root, Vector2 _pointer)
        {
            // WorldToLocal also undoes any scale the window is drawn with.
            Vector2 local = _root.WorldToLocal(_pointer);
            float rootWidth = _root.layout.width;
            float rootHeight = _root.layout.height;
            float left = Mathf.Clamp(local.x - 20f, Gap, Mathf.Max(Gap, rootWidth - Width - Gap));
            float top = local.y + 22f;
            bool lowOnScreen = local.y > rootHeight * 0.6f;
            if (lowOnScreen)
            {
                top = local.y - 130f;
            }
            _card.style.left = left;
            _card.style.top = top;
        }

        private static VisualElement RootOf(VisualElement _from)
        {
            if (_from == null || _from.panel == null)
            {
                return null;
            }
            VisualElement top = _from;
            while (top.parent != null && top.parent != _from.panel.visualTree)
            {
                top = top.parent;
            }
            return top;
        }
    }
}
