using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// The documentation window every module shares: a toolbar (Back, Forward, Home, sidebar toggle, crumbs, "On this
    /// page", search), the contents tree (or search results) and the page column. Dockable. The current topic, the
    /// history and the scroll position are serialized, so they survive a domain reload.
    /// </summary>
    /// <remarks>
    /// - A module derives once, keeping its own class name and namespace, because saved layouts name the window by type.
    /// - It says which <see cref="DocsModule"/> it shows, its Home topic and its host. It may react to the window
    ///   being built and to a page being drawn.
    /// - For the "?" button in the tab bar, the module adds a private ShowButton(Rect) that calls
    ///   <see cref="DrawHelpButton"/>. Unity finds that method by its name on the window's own type.
    /// </remarks>
    public abstract class DocsWindowBase : EditorWindow
    {
        private const float MinWidth = 275f;
        private const float MinHeight = 300f;
        private const float SidebarWidth = 220f;
        private const float NarrowWidth = 500f;

        [SerializeField] private DocsHistory history = new DocsHistory();
        [SerializeField] private float scrollY;
        [SerializeField] private bool sidebarHidden;

        private ToolbarButton backButton;
        private ToolbarButton forwardButton;
        private Label crumbs;
        private DocsTrail trail;
        private ToolbarMenu onThisPage;
        private ToolbarSearchField searchField;
        private TwoPaneSplitView split;
        private VisualElement sidebar;
        private DocsContentsTree tree;
        private DocsSearchResults results;
        private ScrollView pageScroll;
        private DocsPageRail rail;
        private VisualElement pageColumn;
        private IDocsHost host;
        private DocsRenderContext renderContext;
        private string shownPage;

        /// <summary>The services of the module this window shows.</summary>
        protected abstract DocsModule Module { get; }

        /// <summary>The topic the Home button opens.</summary>
        protected abstract string HomeTopic { get; }

        /// <summary>Makes the host that answers the renderer. It opens topics through the given action.</summary>
        protected abstract IDocsHost CreateHost(System.Action<string> _navigate);

        /// <summary>Called once the window is built, before its page is shown. A module subscribes to its own events here.</summary>
        protected virtual void OnWindowBuilt()
        {
        }

        /// <summary>Called after a page was drawn (not when the same page is shown again).</summary>
        protected virtual void OnPageDrawn()
        {
        }

        /// <summary>The topic shown now (null on a new window).</summary>
        public string CurrentTopic
        {
            get { return history.Current; }
        }

        /// <summary>The page drawn now, for probes.</summary>
        public DocsRenderContext RenderContext
        {
            get { return renderContext; }
        }

        public ScrollView PageScroll
        {
            get { return pageScroll; }
        }

        /// <summary>True while the search field has text (sample following waits then).</summary>
        public bool IsSearching
        {
            get { return searchField != null && !string.IsNullOrEmpty(searchField.value); }
        }

        /// <summary>Shows the window, sets its title and size, and opens a topic.</summary>
        public void OpenAtTopic(string _topicId)
        {
            ApplyTitle();
            minSize = new Vector2(MinWidth, MinHeight);
            Show();
            Navigate(_topicId);
        }

        private void ApplyTitle()
        {
            titleContent = new GUIContent(Module.Settings.Title, DocsIcons.Load(DocsIcons.Help));
        }

        public void CreateGUI()
        {
            ApplyTitle();
            host = CreateHost(Navigate);
            VisualElement root = rootVisualElement;
            root.Clear();
            DocsStyles.Apply(root);
            root.AddToClassList("docs-window");
            root.Add(BuildToolbar());
            root.Add(BuildBody());
            root.RegisterCallback<GeometryChangedEvent>(OnWindowResized);
            root.RegisterCallback<KeyDownEvent>(OnKeyDown, TrickleDown.TrickleDown);
            OnWindowBuilt();
            float savedScroll = scrollY;
            ShowTopic(history.Current, false);
            RestoreScroll(savedScroll);
        }

        /// <summary>Draws the "?" in the tab bar. A module's private ShowButton(Rect) calls this.</summary>
        protected void DrawHelpButton(Rect _position, string _tooltip)
        {
            GUIContent helpContent = new GUIContent(DocsIcons.Load(DocsIcons.Help), _tooltip);
            if (GUI.Button(_position, helpContent, GUIStyle.none))
            {
                Navigate(HomeTopic);
            }
        }

        /// <summary>Shows a topic and adds it to the history.</summary>
        public void Navigate(string _topicId)
        {
            if (string.IsNullOrEmpty(_topicId))
            {
                return;
            }
            history.Visit(_topicId);
            scrollY = 0f;
            ShowTopic(_topicId, true);
        }

        public void GoBack()
        {
            ShowTopic(history.Back(), true);
        }

        public void GoForward()
        {
            ShowTopic(history.Forward(), true);
        }

        private VisualElement BuildToolbar()
        {
            Toolbar toolbar = new Toolbar();
            toolbar.AddToClassList("docs-toolbar");
            if (Module.Settings.Accent.HasValue)
            {
                toolbar.style.borderBottomWidth = 2;
                toolbar.style.borderBottomColor = Module.Settings.Accent.Value;
            }
            backButton = IconButton(DocsIcons.GlyphBack, "Go back to the page you read before", GoBack);
            forwardButton = IconButton(DocsIcons.GlyphForward, "Go forward again", GoForward);
            ToolbarButton homeButton = new ToolbarButton(() => Navigate(HomeTopic));
            homeButton.text = "Home";
            homeButton.tooltip = "Open the Home page";
            ToolbarButton sidebarButton = IconButton(DocsIcons.GlyphSidebar, "Show or hide the contents", ToggleSidebar);
            sidebarButton.AddToClassList("docs-sidebar-toggle");
            toolbar.Add(backButton);
            toolbar.Add(forwardButton);
            toolbar.Add(homeButton);
            toolbar.Add(sidebarButton);

            // Left: the page and where it sits in the contents. Right: the history trail.
            crumbs = new Label();
            crumbs.AddToClassList("docs-crumbs");
            toolbar.Add(crumbs);
            trail = new DocsTrail(Navigate, Module.Pages.TitleOf);
            toolbar.Add(trail.Root);

            onThisPage = new ToolbarMenu();
            onThisPage.text = "On this page";
            onThisPage.tooltip = "Jump to a section of this page";
            onThisPage.AddToClassList("docs-on-this-page");
            toolbar.Add(onThisPage);

            searchField = new ToolbarSearchField();
            searchField.tooltip = "Search titles, headings, glossary terms and type names";
            searchField.AddToClassList("docs-search");
            searchField.RegisterValueChangedCallback(_change => ShowSearch(_change.newValue));
            searchField.RegisterCallback<KeyDownEvent>(OnSearchKey, TrickleDown.TrickleDown);
            toolbar.Add(searchField);
            return toolbar;
        }

        private static ToolbarButton IconButton(string _glyph, string _tooltip, System.Action _clicked)
        {
            ToolbarButton button = new ToolbarButton(_clicked);
            button.tooltip = _tooltip;
            button.text = _glyph;
            button.AddToClassList("docs-toolbar-icon");
            return button;
        }

        private VisualElement BuildBody()
        {
            string keyPrefix = Module.Settings.ViewKeyPrefix;
            split = new TwoPaneSplitView(0, SidebarWidth, TwoPaneSplitViewOrientation.Horizontal);
            split.viewDataKey = keyPrefix + "-split";
            split.AddToClassList("docs-split");

            sidebar = new VisualElement();
            sidebar.AddToClassList("docs-sidebar");
            tree = new DocsContentsTree(Module, OpenFromTree, keyPrefix + "-tree", sidebar);
            results = new DocsSearchResults(Module, Navigate);
            sidebar.Add(results.View);
            split.Add(sidebar);

            pageScroll = new ScrollView(ScrollViewMode.Vertical);
            pageScroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            pageScroll.AddToClassList("docs-page-scroll");
            pageScroll.verticalScroller.valueChanged += _value => scrollY = _value;
            pageColumn = new VisualElement();
            pageColumn.AddToClassList("docs-page");
            pageScroll.Add(pageColumn);
            // The page and, beside it, the "On this page" rail that stays put while the page scrolls.
            VisualElement pageArea = new VisualElement();
            pageArea.AddToClassList("docs-page-area");
            pageArea.Add(pageScroll);
            rail = new DocsPageRail(pageScroll, Module.Settings.PrefsKeyPrefix + "RailWidth");
            pageArea.Add(rail.Root);
            split.Add(pageArea);
            return split;
        }

        // A click on the row of the page already open does nothing.
        private void OpenFromTree(string _topic)
        {
            if (_topic != history.Current)
            {
                Navigate(_topic);
            }
        }

        private void ShowSearch(string _query)
        {
            bool searching = !string.IsNullOrEmpty(_query);
            tree.View.EnableInClassList("docs-hidden", searching);
            results.View.EnableInClassList("docs-hidden", !searching);
            results.Show(_query);
            if (searching && sidebarHidden)
            {
                sidebarHidden = false;
                ApplySidebar();
            }
        }

        private void OnSearchKey(KeyDownEvent _event)
        {
            bool isEnter = _event.keyCode == KeyCode.Return || _event.keyCode == KeyCode.KeypadEnter;
            if (isEnter && results.Count > 0)
            {
                results.OpenFirst();
                _event.StopPropagation();
            }
        }

        private void ShowTopic(string _topicId, bool _resetScroll)
        {
            if (pageColumn == null)
            {
                return;
            }
            if (tree.RebuildIfContentsChanged())
            {
                tree.View.EnableInClassList("docs-hidden", !string.IsNullOrEmpty(searchField.value));
            }
            RefreshHistoryButtons();
            if (string.IsNullOrEmpty(_topicId))
            {
                ShowEmpty();
                return;
            }
            string page;
            string anchor;
            DocsTopicId.Split(_topicId, out page, out anchor);
            bool samePage = page == shownPage && renderContext != null;
            if (!samePage)
            {
                DocsPage parsed = Module.Pages.Get(page);
                if (parsed == null)
                {
                    ShowEmpty();
                    crumbs.text = "No page for " + _topicId;
                    return;
                }
                RenderPage(page, parsed);
            }
            trail.Refresh(history.RecentPages(DocsTrail.MaxPages), crumbs.text);
            tree.Follow(_topicId);
            if (!string.IsNullOrEmpty(anchor))
            {
                ScrollToHeading(anchor);
                return;
            }
            if (_resetScroll)
            {
                pageScroll.scrollOffset = Vector2.zero;
            }
        }

        private void RenderPage(string _page, DocsPage _parsed)
        {
            pageColumn.Clear();
            shownPage = _page;
            renderContext = new DocsRenderContext(_parsed, host);
            pageColumn.AddToClassList("docs-layout-new");
            pageColumn.Add(DocsRenderer.Render(renderContext));
            pageColumn.Add(DocsPagerCards.Create(Module, _page, Navigate));
            rail.Build(pageColumn);
            rootVisualElement.AddToClassList("docs-has-rail");
            crumbs.text = CrumbsFor(_page, _parsed.Title);
            trail.Refresh(history.RecentPages(DocsTrail.MaxPages), crumbs.text);
            BuildOnThisPage(_parsed);
            OnPageDrawn();
        }

        private void ShowEmpty()
        {
            pageColumn.Clear();
            shownPage = null;
            renderContext = null;
            Label empty = new Label("Pick a page on the left");
            empty.AddToClassList("docs-empty");
            pageColumn.Add(empty);
            crumbs.text = "";
            onThisPage.menu.ClearItems();
        }

        private static string CrumbsFor(string _page, string _title)
        {
            int slash = _page.IndexOf('/');
            if (slash < 0)
            {
                return _title;
            }
            string section = _page.Substring(0, slash);
            string sectionTitle = char.ToUpperInvariant(section[0]) + section.Substring(1);
            return sectionTitle + " / " + _title;
        }

        private void BuildOnThisPage(DocsPage _parsed)
        {
            onThisPage.menu.ClearItems();
            foreach (DocsHeading heading in _parsed.Headings)
            {
                if (heading.Level > 2)
                {
                    continue;
                }
                string id = heading.Id;
                onThisPage.menu.AppendAction(heading.Text, _action => ScrollToHeading(id));
            }
            onThisPage.SetEnabled(_parsed.Headings.Count > 0);
        }

        /// <summary>Scrolls a heading into view and flashes its row. Returns false when the page has no such heading.</summary>
        public bool ScrollToHeading(string _anchor)
        {
            return DocsHeadingScroller.ScrollTo(renderContext, pageScroll, _anchor);
        }

        private void RestoreScroll(float _value)
        {
            if (_value <= 0f)
            {
                return;
            }
            pageScroll.schedule.Execute(() => pageScroll.scrollOffset = new Vector2(0f, _value)).StartingIn(50);
        }

        private void RefreshHistoryButtons()
        {
            backButton.SetEnabled(history.CanGoBack);
            forwardButton.SetEnabled(history.CanGoForward);
        }

        private void ToggleSidebar()
        {
            sidebarHidden = !sidebarHidden;
            ApplySidebar();
        }

        private void ApplySidebar()
        {
            if (sidebarHidden)
            {
                split.CollapseChild(0);
                return;
            }
            split.UnCollapse();
        }

        // Under about 500 px the sidebar collapses behind the toolbar toggle.
        private void OnWindowResized(GeometryChangedEvent _event)
        {
            bool isNarrow = _event.newRect.width < NarrowWidth;
            rootVisualElement.EnableInClassList("docs-narrow", isNarrow);
            rootVisualElement.EnableInClassList("docs-wide", _event.newRect.width >= DocsPageRail.MinWindowWidth);
            bool wasNarrow = _event.oldRect.width < NarrowWidth && _event.oldRect.width > 0f;
            if (isNarrow == wasNarrow)
            {
                return;
            }
            sidebarHidden = isNarrow;
            ApplySidebar();
        }

        private void OnKeyDown(KeyDownEvent _event)
        {
            bool isBack = _event.altKey && _event.keyCode == KeyCode.LeftArrow;
            bool isForward = _event.altKey && _event.keyCode == KeyCode.RightArrow;
            bool isFind = _event.actionKey && _event.keyCode == KeyCode.F;
            bool isEscape = _event.keyCode == KeyCode.Escape;
            if (isBack)
            {
                GoBack();
                _event.StopPropagation();
                return;
            }
            if (isForward)
            {
                GoForward();
                _event.StopPropagation();
                return;
            }
            if (isFind)
            {
                searchField.Focus();
                _event.StopPropagation();
                return;
            }
            if (isEscape && !string.IsNullOrEmpty(searchField.value))
            {
                searchField.value = "";
                _event.StopPropagation();
            }
        }
    }
}
