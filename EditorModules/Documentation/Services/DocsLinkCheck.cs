using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// Finds links in a module's pages that open no page, so a test can fail on them before a reader clicks one.
    /// Web links, type links and images are left to their own checks.
    /// </summary>
    public static class DocsLinkCheck
    {
        private static readonly Regex CodePattern = new Regex(@"```[\s\S]*?```|`[^`\n]*`");
        private static readonly Regex LinkPattern = new Regex(@"(?<!!)\[[^\]]*\]\(([^)\s]+)\)");

        /// <summary>One line per dead link: "page file: link".</summary>
        public static List<string> DeadLinks(DocsModule _module)
        {
            List<string> dead = new List<string>();
            Dictionary<string, string> termTopics = _module.Contents.TermTopics();
            foreach (string pagePath in _module.Topics.AllPagePaths())
            {
                string text = CodePattern.Replace(File.ReadAllText(pagePath), "");
                foreach (Match link in LinkPattern.Matches(text))
                {
                    string target = link.Groups[1].Value;
                    if (!Opens(_module, termTopics, target, pagePath))
                    {
                        dead.Add(pagePath + ": " + target);
                    }
                }
            }
            return dead;
        }

        private static bool Opens(DocsModule _module, Dictionary<string, string> _termTopics, string _target, string _fromPath)
        {
            if (_target.StartsWith("http://") || _target.StartsWith("https://") || _target.StartsWith(DocsTypeIndex.Scheme))
            {
                return true;
            }
            if (_target.StartsWith("term:"))
            {
                return _termTopics.ContainsKey(_target.Substring(5));
            }
            string topic = _module.Contents.TopicOfLink(_target, _fromPath);
            if (topic == null)
            {
                return false;
            }
            int hash = topic.IndexOf('#');
            string page = hash < 0 ? topic : topic.Substring(0, hash);
            return _module.Pages.AssetPathOf(page) != null;
        }
    }
}
