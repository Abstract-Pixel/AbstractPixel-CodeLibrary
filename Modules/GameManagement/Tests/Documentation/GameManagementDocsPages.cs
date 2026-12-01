using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using AbstractPixel.EditorModules.Documentation;
using AbstractPixel.GameManagement.Documentation;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>What the docs tests read: every page as a topic, its text, and the source text of the module's UI and messages.</summary>
    public static class GameManagementDocsPages
    {
        private const string ModuleFolder = "Packages/com.abstractpixel.library/Modules/GameManagement/";

        public static List<string> AllTopics()
        {
            List<string> topics = new List<string>();
            foreach (string path in GameManagementDocsModule.Instance.Topics.AllPagePaths())
            {
                topics.Add(GameManagementDocsModule.Instance.Topics.TopicFor(path));
            }
            return topics;
        }

        public static string TextOf(string _topic)
        {
            return DocsFiles.Read(GameManagementDocsModule.Instance.Topics.FileFor(_topic));
        }

        /// <summary>True when the page exists and, if the topic names a heading, the page has it.</summary>
        public static bool Resolves(string _topic)
        {
            string page;
            string anchor;
            DocsTopicId.Split(_topic, out page, out anchor);
            DocsPage parsed = GameManagementDocsModule.Instance.Pages.Get(page);
            if (parsed == null)
            {
                return false;
            }
            return anchor.Length == 0 || parsed.HasHeading(anchor);
        }

        /// <summary>All text of the module's scripts and UXML under the folders (Editor for labels, Runtime too for messages).</summary>
        public static string SourceText(bool _includeRuntime)
        {
            List<string> parts = new List<string>();
            AddFolder(parts, "Editor");
            if (_includeRuntime)
            {
                AddFolder(parts, "Runtime");
            }
            return string.Join("\n", parts);
        }

        private static void AddFolder(List<string> _parts, string _folder)
        {
            string root = DocsFiles.Physical(ModuleFolder + _folder);
            foreach (string file in Directory.GetFiles(root, "*.*", SearchOption.AllDirectories))
            {
                bool isSource = file.EndsWith(".cs") || file.EndsWith(".uxml");
                if (isSource && !file.Replace('\\', '/').Contains("/Editor/Documentation/"))
                {
                    _parts.Add(File.ReadAllText(file));
                }
            }
        }

        public static IEnumerable<DocsBlock> AllBlocks(List<DocsBlock> _blocks)
        {
            foreach (DocsBlock block in _blocks)
            {
                yield return block;
                foreach (DocsBlock child in AllBlocks(block.Children))
                {
                    yield return child;
                }
            }
        }

        /// <summary>The text between the markers, squeezed to single spaces, so a test can look for it in a source file.</summary>
        public static string Squeeze(string _text)
        {
            return Regex.Replace(_text, @"\s+", " ");
        }
    }
}
