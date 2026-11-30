using System.Collections.Generic;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// The search index: page titles, headings, glossary terms and type names, each with the topic it opens and its
    /// category. Built once per domain load, on the first search.
    /// </summary>
    public class DocsSearch
    {
        public class Result
        {
            public string Text;
            public string Topic;
            public string Category;
        }

        private List<Result> index;
        private int builtAtVersion = -1;
        private readonly DocsModuleSettings settings;
        private readonly DocsContents contents;
        private readonly DocsGlossary glossary;
        private readonly DocsPageCache pages;

        public DocsSearch(DocsModuleSettings _settings, DocsContents _contents, DocsGlossary _glossary, DocsPageCache _pages)
        {
            settings = _settings;
            contents = _contents;
            glossary = _glossary;
            pages = _pages;
        }

        public List<Result> Index()
        {
            if (index != null && builtAtVersion == DocsAssetWatcher.Version)
            {
                return index;
            }
            index = new List<Result>();
            builtAtVersion = DocsAssetWatcher.Version;
            foreach (DocsContentsEntry entry in contents.Flatten())
            {
                AddPage(entry);
            }
            foreach (KeyValuePair<string, string> term in contents.TermTopics())
            {
                KeyValuePair<string, string> glossaryEntry;
                string name = glossary.Terms.TryGetValue(term.Key, out glossaryEntry) ? glossaryEntry.Key : term.Key;
                index.Add(new Result { Text = name, Topic = term.Value, Category = "Glossary" });
            }
            return index;
        }

        private void AddPage(DocsContentsEntry _entry)
        {
            string page;
            string anchor;
            DocsTopicId.Split(_entry.Topic, out page, out anchor);
            string category = CategoryOf(page);
            index.Add(new Result { Text = _entry.Title, Topic = _entry.Topic, Category = category });
            DocsPage parsed = pages.Get(page);
            if (parsed == null)
            {
                return;
            }
            foreach (DocsHeading heading in parsed.Headings)
            {
                index.Add(new Result { Text = heading.Text + " (" + _entry.Title + ")", Topic = page + "#" + heading.Id, Category = "Headings" });
            }
        }

        private string CategoryOf(string _page)
        {
            foreach (KeyValuePair<string, string> pair in settings.CategoryByPagePrefix)
            {
                if (_page.StartsWith(pair.Key))
                {
                    return pair.Value;
                }
            }
            return "Pages";
        }

        /// <summary>Results whose text has every word of the query, titles and types first.</summary>
        public List<Result> Find(string _query)
        {
            List<Result> found = new List<Result>();
            string[] words = (_query ?? "").ToLowerInvariant().Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
            {
                return found;
            }
            foreach (Result result in Index())
            {
                string text = result.Text.ToLowerInvariant();
                bool hasAll = true;
                foreach (string word in words)
                {
                    if (!text.Contains(word))
                    {
                        hasAll = false;
                        break;
                    }
                }
                if (hasAll)
                {
                    found.Add(result);
                }
            }
            found.Sort((_a, _b) => Rank(_a).CompareTo(Rank(_b)));
            return found;
        }

        private static int Rank(Result _result)
        {
            switch (_result.Category)
            {
                case "Pages": return 0;
                case "Types": return 1;
                case "Glossary": return 2;
                case "Samples": return 3;
                default: return 4;
            }
        }
    }
}
