using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.SceneManagement.Documentation
{
    /// <summary>Parsed scene documentation pages by topic. The engine's page cache does the work.</summary>
    public static class SceneDocsPageCache
    {
        /// <summary>The parsed page of a topic (no anchor), or null when it has no file.</summary>
        public static DocsPage Get(string _page)
        {
            return SceneDocsModule.Instance.Pages.Get(_page);
        }

        /// <summary>The title of a topic's page, or null when it has no page or no title.</summary>
        public static string TitleOf(string _topicId)
        {
            return SceneDocsModule.Instance.Pages.TitleOf(_topicId);
        }

        /// <summary>The asset path behind a parsed page's path ("guide/preload.md").</summary>
        public static string AssetPathOf(string _pagePath)
        {
            return SceneDocsModule.Instance.Pages.AssetPathOf(_pagePath);
        }
    }
}
