using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// The contents tree of the sidebar, read from the module's Contents.md. It follows the page you open (selecting
    /// its row and opening the folders above it) and is built again in the same place when the contents file changes
    /// on disk, so a new page shows up without a reload.
    /// </summary>
    public class DocsContentsTree
    {
        private readonly DocsModule module;
        private readonly Action<string> open;
        private readonly string viewDataKey;
        private readonly VisualElement parent;
        private DateTime contentsWriteTime;

        // Each page's tree id and each id's parent, so the tree can follow the page you open.
        private readonly Dictionary<string, int> treeIdOfTopic = new Dictionary<string, int>();
        private readonly Dictionary<int, int> treeParentOf = new Dictionary<int, int>();

        public TreeView View { get; private set; }

        /// <param name="_open">Called with the topic of a row the reader clicked.</param>
        /// <param name="_viewDataKey">Where Unity keeps the tree's folder state between sessions.</param>
        /// <param name="_parent">The element the tree is added to; a rebuilt tree takes the old one's place in it.</param>
        public DocsContentsTree(DocsModule _module, Action<string> _open, string _viewDataKey, VisualElement _parent)
        {
            module = _module;
            open = _open;
            viewDataKey = _viewDataKey;
            parent = _parent;
            contentsWriteTime = ContentsWriteTime();
            View = Build();
            parent.Add(View);
        }

        private DateTime ContentsWriteTime()
        {
            return System.IO.File.GetLastWriteTimeUtc(DocsFiles.Physical(module.Settings.ContentsPath));
        }

        /// <summary>Builds the tree again when the contents file changed. Returns true when it did.</summary>
        public bool RebuildIfContentsChanged()
        {
            DateTime writeTime = ContentsWriteTime();
            if (writeTime == contentsWriteTime)
            {
                return false;
            }
            contentsWriteTime = writeTime;
            int index = parent.IndexOf(View);
            parent.Remove(View);
            View = Build();
            parent.Insert(index, View);
            return true;
        }

        private TreeView Build()
        {
            List<TreeViewItemData<DocsContentsEntry>> items = new List<TreeViewItemData<DocsContentsEntry>>();
            int nextId = 1;
            treeIdOfTopic.Clear();
            treeParentOf.Clear();
            foreach (DocsContentsEntry entry in module.Contents.Tree())
            {
                items.Add(Item(entry, 0, ref nextId));
            }
            TreeView view = new TreeView();
            view.AddToClassList("docs-tree");
            view.viewDataKey = viewDataKey;
            // Long titles wrap onto a second line instead of being cut.
            view.virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight;
            view.SetRootItems(items);
            view.makeItem = () =>
            {
                Label label = new Label();
                label.AddToClassList("docs-tree-label");
                return label;
            };
            view.bindItem = (_element, _index) =>
            {
                DocsContentsEntry entry = view.GetItemDataForIndex<DocsContentsEntry>(_index);
                Label label = (Label)_element;
                label.text = entry.Title;
                label.tooltip = string.IsNullOrEmpty(entry.Topic) ? "" : "Opens " + entry.Title;
            };
            // The width is only known after the first layout; measuring the wrapped rows again then keeps long titles whole.
            view.RegisterCallback<GeometryChangedEvent>(_event => view.schedule.Execute(view.RefreshItems).ExecuteLater(60));
            view.selectionChanged += _selection => OnSelection(_selection);
            view.Rebuild();
            return view;
        }

        private TreeViewItemData<DocsContentsEntry> Item(DocsContentsEntry _entry, int _parentId, ref int _nextId)
        {
            int id = _nextId++;
            treeParentOf[id] = _parentId;
            string page = PageOfTopic(_entry.Topic);
            if (page.Length > 0 && !treeIdOfTopic.ContainsKey(page))
            {
                treeIdOfTopic[page] = id;
            }
            List<TreeViewItemData<DocsContentsEntry>> children = new List<TreeViewItemData<DocsContentsEntry>>();
            foreach (DocsContentsEntry child in _entry.Children)
            {
                children.Add(Item(child, id, ref _nextId));
            }
            return new TreeViewItemData<DocsContentsEntry>(id, _entry, children);
        }

        private static string PageOfTopic(string _topic)
        {
            string topic = (_topic ?? "").ToLowerInvariant();
            int hash = topic.IndexOf('#');
            return hash < 0 ? topic : topic.Substring(0, hash);
        }

        /// <summary>Selects the open page in the tree, opening the folders above it, without opening the page again.</summary>
        public void Follow(string _topicId)
        {
            int id;
            if (View == null || !treeIdOfTopic.TryGetValue(PageOfTopic(_topicId), out id))
            {
                return;
            }
            for (int parentId = treeParentOf[id]; parentId > 0; parentId = treeParentOf[parentId])
            {
                View.ExpandItem(parentId);
            }
            View.SetSelectionByIdWithoutNotify(new[] { id });
            View.ScrollToItemById(id);
        }

        private void OnSelection(IEnumerable<object> _selection)
        {
            foreach (object item in _selection)
            {
                DocsContentsEntry entry = item as DocsContentsEntry;
                bool opensAPage = entry != null && !string.IsNullOrEmpty(entry.Topic);
                if (opensAPage)
                {
                    open(entry.Topic);
                }
                return;
            }
        }
    }
}
