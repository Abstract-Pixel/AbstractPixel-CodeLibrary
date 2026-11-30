using AbstractPixel.EditorModules.Documentation;
using System;
using System.Collections.Generic;
using System.IO;

namespace AbstractPixel.SceneManagement.Documentation
{
    /// <summary>
    /// The scene documentation's topics. Pages under Pages/ are the engine's; this adds "samples" and "samples/05" (the
    /// sample READMEs) and "adr/0003" (a design decision). An id may end in "#" and a heading id.
    /// </summary>
    public static class SceneDocsTopics
    {
        public const string SamplesTopic = "samples";
        public const string SamplePrefix = "samples/";
        public const string AdrPrefix = "adr/";

        /// <summary>The asset path of a page topic (no anchor), or null when no file has it.</summary>
        public static string FileFor(string _page)
        {
            return SceneDocsModule.Instance.Topics.FileFor(_page);
        }

        /// <summary>The topic of a file, or null when the file is not part of the documentation.</summary>
        public static string TopicFor(string _assetPath)
        {
            return SceneDocsModule.Instance.Topics.TopicFor(_assetPath);
        }

        /// <summary>Every Markdown page under Pages/, as asset paths (pages starting with "_" included).</summary>
        public static List<string> AllPagePaths()
        {
            return SceneDocsModule.Instance.Topics.AllPagePaths();
        }

        // The engine asks this first, for the topics that do not live under Pages/.
        internal static string ExtraFileFor(string _page)
        {
            if (_page == SamplesTopic)
            {
                return SceneDocsPaths.Samples + "README.md";
            }
            if (_page.StartsWith(SamplePrefix))
            {
                return SampleReadme(_page.Substring(SamplePrefix.Length));
            }
            if (_page.StartsWith(AdrPrefix))
            {
                return AdrFile(_page.Substring(AdrPrefix.Length));
            }
            return null;
        }

        internal static string ExtraTopicFor(string _path)
        {
            if (_path == SceneDocsPaths.Samples + "README.md")
            {
                return SamplesTopic;
            }
            if (_path.StartsWith(SceneDocsPaths.Samples) && _path.EndsWith("/README.md"))
            {
                string folder = _path.Substring(SceneDocsPaths.Samples.Length).Split('/')[0];
                return SamplePrefix + folder.Split(' ')[0];
            }
            if (_path.StartsWith(SceneDocsPaths.Adr) && _path.EndsWith(".md"))
            {
                string name = Path.GetFileName(_path);
                return AdrPrefix + name.Split('-')[0];
            }
            return null;
        }

        /// <summary>Every sample folder number ("01" to "10") with a README.</summary>
        public static List<string> SampleNumbers()
        {
            List<string> numbers = new List<string>();
            foreach (string folder in SampleFolders())
            {
                numbers.Add(Path.GetFileName(folder).Split(' ')[0]);
            }
            return numbers;
        }

        /// <summary>The asset path of a sample's folder ("Samples/05 Persistent Player And Spawn Points"), or null.</summary>
        public static string SampleFolder(string _number)
        {
            foreach (string folder in SampleFolders())
            {
                if (Path.GetFileName(folder).StartsWith(_number + " "))
                {
                    return SceneDocsPaths.Samples + Path.GetFileName(folder);
                }
            }
            return null;
        }

        private static List<string> SampleFolders()
        {
            List<string> folders = new List<string>();
            string root = DocsFiles.Physical(SceneDocsPaths.Samples);
            if (!Directory.Exists(root))
            {
                return folders;
            }
            foreach (string folder in Directory.GetDirectories(root))
            {
                string name = Path.GetFileName(folder);
                bool isNumbered = name.Length > 3 && char.IsDigit(name[0]) && char.IsDigit(name[1]) && name[2] == ' ';
                if (isNumbered && File.Exists(Path.Combine(folder, "README.md")))
                {
                    folders.Add(folder);
                }
            }
            folders.Sort(StringComparer.Ordinal);
            return folders;
        }

        private static string SampleReadme(string _number)
        {
            string folder = SampleFolder(_number);
            return folder == null ? null : folder + "/README.md";
        }

        /// <summary>Every design decision file, in order.</summary>
        public static List<string> AdrPaths()
        {
            List<string> paths = new List<string>();
            string root = DocsFiles.Physical(SceneDocsPaths.Adr);
            if (!Directory.Exists(root))
            {
                return paths;
            }
            foreach (string file in Directory.GetFiles(root, "*.md"))
            {
                paths.Add(SceneDocsPaths.Adr + Path.GetFileName(file));
            }
            paths.Sort(StringComparer.Ordinal);
            return paths;
        }

        private static string AdrFile(string _number)
        {
            foreach (string path in AdrPaths())
            {
                if (Path.GetFileName(path).StartsWith(_number + "-"))
                {
                    return path;
                }
            }
            return null;
        }
    }
}
