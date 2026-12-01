using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using AbstractPixel.EditorModules.Documentation;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.GameManagement.Documentation
{
    /// <summary>
    /// Writes a stub page under Pages/api/ for every public type that has none: title, kind, header block, "Select the script" chip,
    /// a "Part of" link and the members table (read live from the code's /// comments). A page that exists is never touched,
    /// so the sentences written by hand stay. Small types are added to the page of the type that owns them.
    /// </summary>
    public static class GameManagementApiPageWriter
    {
        private const string MenuPath = "Tools/External Project Tools/Game Management/Write Missing API Pages";

        [MenuItem(MenuPath)]
        private static void WriteFromMenu()
        {
            Debug.Log(GameManagementDocsModule.LogPrefix + " Wrote " + WriteMissing() + " API page(s).");
        }

        /// <summary>Writes the missing pages and returns how many it wrote.</summary>
        public static int WriteMissing()
        {
            DocsSource source = GameManagementDocsModule.Instance.Source;
            Dictionary<Type, List<Type>> byOwner = new Dictionary<Type, List<Type>>();
            foreach (Type type in GameManagementApiTypes.AllTypes())
            {
                Type owner = GameManagementApiTypes.OwnerOf(type);
                if (!byOwner.ContainsKey(owner))
                {
                    byOwner[owner] = new List<Type>();
                }
                if (owner != type)
                {
                    byOwner[owner].Add(type);
                }
            }
            int written = 0;
            foreach (KeyValuePair<Type, List<Type>> pair in byOwner)
            {
                string path = DiskPath(GameManagementApiTypes.PagePathOf(pair.Key));
                if (!File.Exists(path))
                {
                    File.WriteAllText(path, PageText(pair.Key, pair.Value, source));
                    written++;
                }
            }
            AssetDatabase.Refresh();
            return written;
        }

        private static string PageText(Type _owner, List<Type> _hosted, DocsSource _source)
        {
            string file = _source.FileDeclaring(_owner.Name);
            StringBuilder page = new StringBuilder();
            page.Append("# ").Append(_owner.Name).Append("\n\n<!-- layout new -->\n\n");
            page.Append(Describe(_owner, _source)).Append("\n\n");
            page.Append("<!-- type-header ").Append(_owner.FullName).Append(" -->\n\n");
            if (file != null)
            {
                page.Append("<!-- action select \"").Append(file).Append("\" \"Select the script\" -->\n\n");
            }
            page.Append(PartOfLine(file)).Append("\n\n");
            page.Append("<!-- members ").Append(_owner.FullName).Append(" -->\n");
            _hosted.Sort((_a, _b) => string.CompareOrdinal(_a.Name, _b.Name));
            foreach (Type small in _hosted)
            {
                page.Append("\n## ").Append(small.Name).Append("\n\n");
                page.Append(Describe(small, _source)).Append("\n\n");
                page.Append("<!-- members ").Append(small.FullName).Append(" -->\n");
            }
            return page.ToString();
        }

        private static string Describe(Type _type, DocsSource _source)
        {
            string file = _source.FileDeclaring(_type.Name);
            string summary = file == null ? "" : DocsSource.FirstSentence(DocsSource.SummaryAbove(file, _type.Name));
            string kind = GameManagementApiTypes.KindOf(_type);
            string article = kind.StartsWith("e") || kind.StartsWith("i") || kind.StartsWith("a") ? "An " : "A ";
            return article + kind + ". " + summary;
        }

        // The guide page that explains the part of the module this file belongs to.
        private static string PartOfLine(string _file)
        {
            string path = (_file ?? "").Replace('\\', '/');
            if (path.Contains("/Requesters/"))
            {
                return "Part of [Requesters](../guide/requesters.md).";
            }
            if (path.Contains("/Reactors/") || path.Contains("/Audio/") || path.Contains("/UI/"))
            {
                return "Part of [Reactors](../guide/reactors.md).";
            }
            if (path.Contains("/Watchdog/") || path.Contains("/Journal/") || path.Contains("/Debugger/"))
            {
                return "Part of [Debugger](../guide/debugger.md).";
            }
            if (path.Contains("/Editor/"))
            {
                return "Part of [Set up a game](../guide/set-up-a-game.md).";
            }
            return "Part of [Concepts](../guide/concepts.md).";
        }

        private static string DiskPath(string _pagePath)
        {
            return DocsFiles.Physical(GameManagementDocsModule.Pages + _pagePath + ".md");
        }
    }
}
