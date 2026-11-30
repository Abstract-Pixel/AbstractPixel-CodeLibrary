using System;
using System.Collections.Generic;
using System.IO;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>Parsed pages by topic, read again only when the file changes on disk.</summary>
    public class DocsPageCache
    {
        private class Entry
        {
            public DateTime WriteTime;
            public DocsPage Page;
        }

        private readonly Dictionary<string, Entry> pages = new Dictionary<string, Entry>();
        private readonly DocsTopics topics;
        private readonly DocsModuleSettings settings;

        public DocsPageCache(DocsTopics _topics, DocsModuleSettings _settings)
        {
            topics = _topics;
            settings = _settings;
        }

        /// <summary>The parsed page of a topic (no anchor), or null when it has no file.</summary>
        public DocsPage Get(string _page)
        {
            string assetPath = topics.FileFor(_page);
            if (assetPath == null)
            {
                return null;
            }
            string physical = DocsFiles.Physical(assetPath);
            DateTime writeTime = File.GetLastWriteTimeUtc(physical);
            Entry cached;
            bool isFresh = pages.TryGetValue(_page, out cached) && cached.WriteTime == writeTime;
            if (isFresh)
            {
                return cached.Page;
            }
            string text = File.ReadAllText(physical);
            DocsPage page = MarkdownParser.Parse(text, _page + ".md", settings.KnownDirectives);
            pages[_page] = new Entry { WriteTime = writeTime, Page = page };
            foreach (string problem in page.Problems)
            {
                UnityEngine.Debug.LogWarning(settings.LogPrefix + " " + problem);
            }
            return page;
        }

        /// <summary>The title of a topic's page, or null when it has no page or no title.</summary>
        public string TitleOf(string _topicId)
        {
            string page;
            string anchor;
            DocsTopicId.Split(_topicId, out page, out anchor);
            DocsPage parsed = Get(page);
            return parsed == null || string.IsNullOrEmpty(parsed.Title) ? null : parsed.Title;
        }

        /// <summary>The asset path behind a parsed page's path ("guide/preload.md").</summary>
        public string AssetPathOf(string _pagePath)
        {
            string topic = _pagePath.EndsWith(".md") ? _pagePath.Substring(0, _pagePath.Length - 3) : _pagePath;
            return topics.FileFor(topic);
        }
    }
}
