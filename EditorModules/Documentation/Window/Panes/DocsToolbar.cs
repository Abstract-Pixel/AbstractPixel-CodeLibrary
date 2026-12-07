using System;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// The window's toolbar: Back, Forward, Home, the sidebar toggle, the crumbs and history trail, "On this page" and
    /// the search field. It only draws the controls; the window says what each one does.
    /// </summary>
    public class DocsToolbar
    {
        public Toolbar Root { get; private set; }
        public ToolbarButton BackButton { get; private set; }
        public ToolbarButton ForwardButton { get; private set; }
        public Label Crumbs { get; private set; }
        public DocsTrail Trail { get; private set; }
        public ToolbarMenu OnThisPage { get; private set; }
        public ToolbarSearchField SearchField { get; private set; }
        private ToolbarButton homeButton;
        private bool isCollapsed;

        /// <param name="_navigate">Opens a topic (the Home button and the trail use it).</param>
        /// <param name="_titleOf">The title of a topic's page, for the trail.</param>
        public DocsToolbar(DocsModuleSettings _settings, string _homeTopic, Action<string> _navigate, Func<string, string> _titleOf,
            Action _goBack, Action _goForward, Action _toggleSidebar, Action<string> _searchChanged, Action<KeyDownEvent> _searchKey)
        {
            Root = new Toolbar();
            Root.AddToClassList("docs-toolbar");
            if (_settings.Accent.HasValue)
            {
                Root.style.borderBottomWidth = 2;
                Root.style.borderBottomColor = _settings.Accent.Value;
            }
            BackButton = IconButton(DocsIcons.GlyphBack, "Go back to the page you read before", _goBack);
            ForwardButton = IconButton(DocsIcons.GlyphForward, "Go forward again", _goForward);
            homeButton = new ToolbarButton(() => _navigate(_homeTopic));
            homeButton.text = "Home";
            homeButton.tooltip = "Open the Home page";
            ToolbarButton sidebarButton = IconButton(DocsIcons.GlyphSidebar, "Show or hide the contents", _toggleSidebar);
            sidebarButton.AddToClassList("docs-sidebar-toggle");
            Root.Add(BackButton);
            Root.Add(ForwardButton);
            Root.Add(homeButton);
            Root.Add(sidebarButton);

            // Left: the page and where it sits in the contents. Right: the history trail.
            Crumbs = new Label();
            Crumbs.AddToClassList("docs-crumbs");
            Root.Add(Crumbs);
            // The trail and the search box share one group with its own width and drag handle.
            VisualElement trailGroup = new VisualElement();
            trailGroup.AddToClassList("docs-trail-group");
            Trail = new DocsTrail(_navigate, _titleOf);
            trailGroup.Add(Trail.Root);
            Root.Add(trailGroup);

            OnThisPage = new ToolbarMenu();
            OnThisPage.text = "On this page";
            OnThisPage.tooltip = "Jump to a section of this page";
            OnThisPage.AddToClassList("docs-on-this-page");
            Root.Add(OnThisPage);

            SearchField = new ToolbarSearchField();
            SearchField.tooltip = "Search titles, headings, glossary terms and type names";
            SearchField.AddToClassList("docs-search");
            SearchField.RegisterValueChangedCallback(_change => _searchChanged(_change.newValue));
            SearchField.RegisterCallback<KeyDownEvent>(_event => _searchKey(_event), TrickleDown.TrickleDown);
            trailGroup.Add(SearchField);
            // Added last, so the search box does not sit on top of the handle and swallow the drag.
            new DocsRailResizer(trailGroup, DocsPanelWidth.History, "docs-trail-handle", "docs-trail-handle-dragging");
            ApplySearchWidth();
            SearchField.RegisterCallback<AttachToPanelEvent>(_event => DocsPanelWidth.History.Changed += ApplySearchWidth);
            SearchField.RegisterCallback<DetachFromPanelEvent>(_event => DocsPanelWidth.History.Changed -= ApplySearchWidth);
        }

        /// <summary>Swaps the words on the Home and "On this page" buttons for icons, or back.</summary>
        public void SetCollapsed(bool _collapsed)
        {
            homeButton.text = _collapsed ? DocsIcons.GlyphHome : "Home";
            OnThisPage.text = _collapsed ? DocsIcons.GlyphSections : "On this page";
            isCollapsed = _collapsed;
            ApplySearchWidth();
        }

        // The icon-only toolbar leaves the width to the stylesheet's small fixed sizes.
        private void ApplySearchWidth()
        {
            if (isCollapsed)
            {
                SearchField.style.width = StyleKeyword.Null;
                return;
            }
            SearchField.style.width = DocsToolbarLayout.SearchWidth(DocsPanelWidth.History.Current);
        }

        private static ToolbarButton IconButton(string _glyph, string _tooltip, Action _clicked)
        {
            ToolbarButton button = new ToolbarButton(_clicked);
            button.tooltip = _tooltip;
            button.text = _glyph;
            button.AddToClassList("docs-toolbar-icon");
            return button;
        }
    }
}
