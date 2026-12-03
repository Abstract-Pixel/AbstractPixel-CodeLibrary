using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// Makes a "##" section box open and close from its header bar. Sections start closed, and the open or closed
    /// state is remembered for the rest of the editor session, per page. (New layout only.)
    /// </summary>
    public static class DocsSectionFold
    {
        private const string SectionClass = "docs-section";
        private const string ClosedClass = "docs-section-closed";
        private const string ArrowOpen = "▼";
        private const string ArrowClosed = "▶";

        /// <summary>Adds the arrow and the click to a section's header row.</summary>
        public static void Attach(VisualElement _section, VisualElement _headerRow, string _stateKey)
        {
            Label arrow = new Label();
            arrow.AddToClassList("docs-section-arrow");
            _headerRow.Insert(0, arrow);
            _headerRow.AddToClassList("docs-section-header");
            _headerRow.tooltip = "Click to open or close this section";
            _section.userData = new SectionState(arrow, _stateKey);
            SetOpen(_section, SessionState.GetBool(_stateKey, false));
            _headerRow.RegisterCallback<ClickEvent>(_click => SetOpen(_section, IsClosed(_section)));
        }

        public static bool IsSection(VisualElement _element)
        {
            return _element.ClassListContains(SectionClass) && _element.userData is SectionState;
        }

        /// <summary>Opens a section if the element is one. Used while walking up from a link target.</summary>
        public static void OpenIfSection(VisualElement _element)
        {
            if (IsSection(_element))
            {
                SetOpen(_element, true);
            }
        }

        /// <summary>Opens or closes every section, part and sub-part on a page.</summary>
        public static void SetAll(VisualElement _page, bool _open)
        {
            _page.Query<VisualElement>(null, SectionClass).ForEach(_section =>
            {
                if (IsSection(_section))
                {
                    SetOpen(_section, _open);
                }
            });
            _page.Query<Foldout>(null, "docs-part-fold").ForEach(_fold => _fold.value = _open);
            _page.Query<Foldout>(null, "docs-subpart-fold").ForEach(_fold => _fold.value = _open);
        }

        private static bool IsClosed(VisualElement _section)
        {
            return _section.ClassListContains(ClosedClass);
        }

        private static void SetOpen(VisualElement _section, bool _open)
        {
            SectionState state = (SectionState)_section.userData;
            _section.EnableInClassList(ClosedClass, !_open);
            state.Arrow.text = _open ? ArrowOpen : ArrowClosed;
            SessionState.SetBool(state.Key, _open);
        }

        private class SectionState
        {
            public readonly Label Arrow;
            public readonly string Key;

            public SectionState(Label _arrow, string _key)
            {
                Arrow = _arrow;
                Key = _key;
            }
        }
    }
}
