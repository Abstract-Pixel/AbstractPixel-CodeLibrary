using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>
    /// The wording rules of DOCS-QUALITY-BAR.md (1, 2, 3) in one place, as lists that are easy to extend.
    /// Each check takes the text of a page and returns what breaks the rule.
    /// </summary>
    public static class DocsQualityRules
    {
        public const int MaxWordsInSentence = 25;

        /// <summary>Rule 1: hard words the owner does not want. Each has a plain replacement in the Plain Colleague style.</summary>
        public static readonly string[] BannedWords =
        {
            "utilize", "utilise", "leverage", "facilitate", "seamless", "seamlessly", "robust", "comprehensive",
            "streamline", "delve", "weave", "myriad", "plethora", "synergy"
        };

        /// <summary>Rule 2: design words that do not belong on user pages.</summary>
        public static readonly string[] InternalWords =
        {
            "seam", "adapter", "sink", "reconciler", "deep module", "façade", "facade", "indirection"
        };

        /// <summary>Rule 3: old names. "Condition" is now Requester, "priority" is now rank, "register" is now request.</summary>
        public static readonly string[] OldWords =
        {
            "condition", "priority", "register", "unregister", "activate", "deactivate"
        };

        /// <summary>The prose of a page: no code, no tables, no directives, no headings, no list markers, link text kept.</summary>
        public static string Prose(string _page)
        {
            string text = Regex.Replace(_page ?? "", @"```[\s\S]*?```", " ");
            text = Regex.Replace(text, @"<!--.*?-->", " ");
            text = Regex.Replace(text, @"`[^`\n]*`", " ");
            text = Regex.Replace(text, @"\[([^\]]+)\]\([^)]*\)", "$1");
            List<string> kept = new List<string>();
            foreach (string line in text.Split('\n'))
            {
                string trimmed = line.Trim();
                bool skip = trimmed.StartsWith("#") || trimmed.StartsWith("|");
                if (!skip)
                {
                    kept.Add(Regex.Replace(trimmed, @"^[-*]\s+", "").Replace("**", ""));
                }
            }
            return string.Join("\n", kept);
        }

        /// <summary>Sentences with more than <see cref="MaxWordsInSentence"/> words.</summary>
        public static List<string> LongSentences(string _page)
        {
            List<string> found = new List<string>();
            foreach (string sentence in Regex.Split(Prose(_page), @"(?<=[.!?:])\s+|\n"))
            {
                int words = sentence.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Length;
                if (words > MaxWordsInSentence)
                {
                    found.Add(sentence.Trim());
                }
            }
            return found;
        }

        public static List<string> BannedIn(string _page)
        {
            return WordsIn(Prose(_page), BannedWords);
        }

        public static List<string> InternalIn(string _page)
        {
            return WordsIn(Prose(_page), InternalWords);
        }

        public static List<string> OldIn(string _page)
        {
            return WordsIn(Prose(_page), OldWords);
        }

        private static List<string> WordsIn(string _text, string[] _words)
        {
            List<string> found = new List<string>();
            foreach (string word in _words)
            {
                if (Regex.IsMatch(_text, @"\b" + Regex.Escape(word) + @"\b", RegexOptions.IgnoreCase))
                {
                    found.Add(word);
                }
            }
            return found;
        }
    }
}
