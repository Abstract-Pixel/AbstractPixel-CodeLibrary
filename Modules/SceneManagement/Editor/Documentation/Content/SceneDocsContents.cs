using AbstractPixel.EditorModules.Documentation;
using System.Collections.Generic;

namespace AbstractPixel.SceneManagement.Documentation
{
    /// <summary>Pages/Contents.md of the scene documentation. The engine's contents reader does the work.</summary>
    public static class SceneDocsContents
    {
        public const string TermsSection = DocsContents.TermsSection;

        /// <summary>The top-level tree: Home first, then one entry per section with its pages.</summary>
        public static List<DocsContentsEntry> Tree()
        {
            return SceneDocsModule.Instance.Contents.Tree();
        }

        /// <summary>Every link target in the tree, flattened (for tests and the pager).</summary>
        public static List<DocsContentsEntry> Flatten()
        {
            return SceneDocsModule.Instance.Contents.Flatten();
        }

        /// <summary>Term slug to the topic id its page section has.</summary>
        public static Dictionary<string, string> TermTopics()
        {
            return SceneDocsModule.Instance.Contents.TermTopics();
        }

        /// <summary>The topic id of a relative .md link written in a file ("../guide/preload.md#x"), or null.</summary>
        public static string TopicOfLink(string _link, string _fromAssetPath)
        {
            return SceneDocsModule.Instance.Contents.TopicOfLink(_link, _fromAssetPath);
        }
    }
}
