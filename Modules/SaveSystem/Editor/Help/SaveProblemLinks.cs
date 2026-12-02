using System;
using System.Text.RegularExpressions;
using AbstractPixel.EditorModules.Documentation;
using UnityEditor;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>
    /// A click on "Open the fix in the docs" under a save warning in the Console opens that message's entry on the
    /// Problems page. The entry is the one whose "The message." line starts like the clicked message.
    /// </summary>
    [InitializeOnLoad]
    public static class SaveProblemLinks
    {
        private const string LinkKey = "save";
        private const string MessageMarker = "**The message.**";
        private const int MinimumSharedLetters = 20;

        static SaveProblemLinks()
        {
            DocsConsoleLinks.Register(LinkKey, OpenEntryFor);
        }

        private static void OpenEntryFor(string _escapedMessageStart)
        {
            string messageStart = Uri.UnescapeDataString(_escapedMessageStart);
            string slug = FindEntrySlug(messageStart, ReadProblemsPage());
            string topic = slug == null ? SaveSystemDocTopics.Problems : SaveSystemDocTopics.Problems + "#" + slug;
            SaveSystemDocs.Open(topic);
        }

        private static string ReadProblemsPage()
        {
            string[] guids = AssetDatabase.FindAssets("problems t:TextAsset");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.EndsWith("Documentation/Pages/reference/problems.md", StringComparison.Ordinal))
                {
                    return System.IO.File.ReadAllText(path);
                }
            }
            return "";
        }

        /// <summary>The heading id of the entry whose message starts most like the given one, or null when none is close.</summary>
        public static string FindEntrySlug(string _messageStart, string _problemsPage)
        {
            string wanted = Plain(_messageStart);
            string bestSlug = null;
            int bestShared = MinimumSharedLetters - 1;
            string currentHeading = null;
            foreach (string line in _problemsPage.Replace("\r\n", "\n").Split('\n'))
            {
                if (line.StartsWith("### ", StringComparison.Ordinal))
                {
                    currentHeading = line.Substring(4).Trim();
                    continue;
                }
                bool isMessageLine = currentHeading != null && line.StartsWith(MessageMarker, StringComparison.Ordinal);
                if (!isMessageLine)
                {
                    continue;
                }
                int shared = SharedStart(wanted, Plain(line.Substring(MessageMarker.Length)));
                if (shared > bestShared)
                {
                    bestShared = shared;
                    bestSlug = DocsSlug.From(currentHeading);
                }
            }
            return bestSlug;
        }

        // Lower case letters only, with quoted values, numbers and markup removed, so "'Ghosts'" and "'Scene'" count the same.
        private static string Plain(string _text)
        {
            string withoutValues = Regex.Replace(_text, "'[^']*'|`|\\{[^}]*\\}|[0-9]+", "");
            return Regex.Replace(withoutValues, "[^a-zA-Z]", "").ToLowerInvariant();
        }

        private static int SharedStart(string _first, string _second)
        {
            int length = Math.Min(_first.Length, _second.Length);
            int shared = 0;
            while (shared < length && _first[shared] == _second[shared])
            {
                shared++;
            }
            return shared;
        }
    }
}
