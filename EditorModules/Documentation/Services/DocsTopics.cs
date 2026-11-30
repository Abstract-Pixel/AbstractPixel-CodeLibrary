using System;
using System.Collections.Generic;
using System.IO;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// Topic ids and the files behind them. A topic is a page path under the pages folder without ".md", lowercase
    /// ("guide/preload", "types/sceneactions", "home"). An id may end in "#" and a heading id. A module can add topics
    /// from other folders through <see cref="DocsModuleSettings.ExtraFileFor"/>. The list of pages is read from disk
    /// again only after a Markdown file changed.
    /// </summary>
    public class DocsTopics
    {
        private readonly DocsModuleSettings settings;
        private Dictionary<string, string> fileByTopic = new Dictionary<string, string>();
        private List<string> pagePaths = new List<string>();
        private int builtAtVersion = -1;

        public DocsTopics(DocsModuleSettings _settings)
        {
            settings = _settings;
        }

        /// <summary>The asset path of a page topic (no anchor), or null when no file has it.</summary>
        public string FileFor(string _page)
        {
            if (string.IsNullOrEmpty(_page))
            {
                return null;
            }
            string extra = settings.ExtraFileFor == null ? null : settings.ExtraFileFor(_page);
            if (extra != null)
            {
                return extra;
            }
            Refresh();
            string path;
            return fileByTopic.TryGetValue(_page, out path) ? path : null;
        }

        /// <summary>The topic of a file, or null when the file is not part of the documentation.</summary>
        public string TopicFor(string _assetPath)
        {
            string path = _assetPath.Replace('\\', '/');
            if (path.StartsWith(settings.PagesRoot) && path.EndsWith(".md"))
            {
                string relative = path.Substring(settings.PagesRoot.Length);
                return relative.Substring(0, relative.Length - 3).ToLowerInvariant();
            }
            return settings.ExtraTopicFor == null ? null : settings.ExtraTopicFor(path);
        }

        /// <summary>Every Markdown page under the pages folder, as asset paths (pages starting with "_" included).</summary>
        public List<string> AllPagePaths()
        {
            Refresh();
            return new List<string>(pagePaths);
        }

        private void Refresh()
        {
            if (builtAtVersion == DocsAssetWatcher.Version)
            {
                return;
            }
            builtAtVersion = DocsAssetWatcher.Version;
            pagePaths = ReadPagePaths();
            fileByTopic = new Dictionary<string, string>();
            foreach (string pagePath in pagePaths)
            {
                fileByTopic[TopicFor(pagePath)] = pagePath;
            }
        }

        private List<string> ReadPagePaths()
        {
            List<string> paths = new List<string>();
            string root = DocsFiles.Physical(settings.PagesRoot);
            if (!Directory.Exists(root))
            {
                return paths;
            }
            foreach (string file in Directory.GetFiles(root, "*.md", SearchOption.AllDirectories))
            {
                string relative = file.Substring(root.Length).Replace('\\', '/').TrimStart('/');
                paths.Add(settings.PagesRoot + relative);
            }
            paths.Sort(StringComparer.Ordinal);
            return paths;
        }
    }
}
