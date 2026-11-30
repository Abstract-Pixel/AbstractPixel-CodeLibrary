using AbstractPixel.EditorModules.Documentation;
using System;
using AbstractPixel.SceneManagement.Editor;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.SceneManagement.Documentation
{
    /// <summary>
    /// The scene documentation's answers to the renderer: links open topics in the window, terms show glossary
    /// definitions, and directives become action chips, the timeline, "Your project", members, the code map, the
    /// design decisions list and the parts diagram.
    /// </summary>
    public class SceneDocsHost : IDocsHost
    {
        private readonly Action<string> navigate;
        private Dictionary<string, string> termTopics;

        public SceneDocsHost(Action<string> _navigate)
        {
            navigate = _navigate;
        }

        public void OpenLink(string _target, string _fromPagePath)
        {
            string topic = TopicOfTarget(_target, _fromPagePath);
            if (topic == null)
            {
                return;
            }
            if (topic.StartsWith("http"))
            {
                Application.OpenURL(topic);
                return;
            }
            navigate(topic);
        }

        /// <summary>The topic a link target goes to (or an http URL), or null when it goes nowhere.</summary>
        public string TopicOfTarget(string _target, string _fromPagePath)
        {
            if (string.IsNullOrEmpty(_target))
            {
                return null;
            }
            if (_target.StartsWith("http://") || _target.StartsWith("https://"))
            {
                return _target;
            }
            if (_target.StartsWith(DocsTypeIndex.Scheme))
            {
                return TypeTopic(_target);
            }
            if (_target.StartsWith("term:"))
            {
                string topic;
                bool known = TermTopics().TryGetValue(_target.Substring(5), out topic);
                return known ? topic : null;
            }
            string fromAsset = SceneDocsPageCache.AssetPathOf(_fromPagePath);
            if (fromAsset == null)
            {
                return null;
            }
            return SceneDocsContents.TopicOfLink(_target, fromAsset);
        }

        // "type:SceneActions.LoadingProgress" opens the SceneActions page at the LoadingProgress row.
        private static string TypeTopic(string _target)
        {
            string typeName;
            string memberName;
            DocsTypeIndex.Split(_target, out typeName, out memberName);
            string page = "types/" + typeName.ToLowerInvariant();
            return memberName.Length == 0 ? page : page + "#" + DocsMember.AnchorFor(memberName);
        }

        public string CodeLinkTarget(string _code, string _fromPagePath)
        {
            return SceneDocsModule.Instance.Types.TargetFor(_code, TypeOfPage(_fromPagePath));
        }

        // "types/sceneactions.md" is the SceneActions page; any other page has no type of its own.
        private static string TypeOfPage(string _pagePath)
        {
            if (_pagePath == null || !_pagePath.StartsWith("types/"))
            {
                return null;
            }
            string file = SceneDocsPageCache.AssetPathOf(_pagePath);
            return file == null ? null : System.IO.Path.GetFileNameWithoutExtension(file);
        }

        private Dictionary<string, string> TermTopics()
        {
            if (termTopics == null)
            {
                termTopics = SceneDocsContents.TermTopics();
            }
            return termTopics;
        }

        public string LinkTooltip(string _target, string _fromPagePath)
        {
            string what = TooltipFor(_target);
            string topic = TopicOfTarget(_target, _fromPagePath);
            if (topic == null)
            {
                return what ?? "";
            }
            string where = topic.StartsWith("http") ? "Opens " + topic + " in your browser." : "Opens " + PageTitleOf(topic) + " in the docs.";
            // A type link names the type page and the member by their real names.
            if (_target.StartsWith(DocsTypeIndex.Scheme))
            {
                string typeName;
                string memberName;
                DocsTypeIndex.Split(_target, out typeName, out memberName);
                where = memberName.Length > 0 ? "Opens the " + typeName + " page, at " + memberName + "." : "Opens the " + typeName + " page.";
            }
            return string.IsNullOrEmpty(what) ? where : what + "\n" + where;
        }

        // "guide/change-scene#read-the-result" becomes "Change scene"; a page not in the contents keeps its topic.
        private static string PageTitleOf(string _topic)
        {
            string page = _topic;
            int hash = page.IndexOf('#');
            string section = hash >= 0 ? page.Substring(hash + 1) : "";
            if (hash >= 0)
            {
                page = page.Substring(0, hash);
            }
            string title = page;
            foreach (DocsContentsEntry entry in SceneDocsContents.Flatten())
            {
                if (entry.Topic == page)
                {
                    title = entry.Title;
                    break;
                }
            }
            return section.Length > 0 ? title + ", at " + section.Replace('-', ' ') : title;
        }

        public string TooltipFor(string _target)
        {
            if (_target != null && _target.StartsWith("term:"))
            {
                return SceneGlossary.TooltipFor(_target.Substring(5));
            }
            if (_target != null && _target.StartsWith(DocsTypeIndex.Scheme))
            {
                return TypeTooltip(_target);
            }
            return null;
        }

        // The member's one-line summary, or the type's first sentence.
        private static string TypeTooltip(string _target)
        {
            string typeName;
            string memberName;
            DocsTypeIndex.Split(_target, out typeName, out memberName);
            Type type = SceneDocsModule.Instance.Types.TypeNamed(typeName);
            if (type == null)
            {
                return null;
            }
            if (memberName.Length == 0)
            {
                string file = SceneDocsModule.Instance.Source.FileDeclaring(type.Name);
                return file == null ? null : DocsSource.FirstSentence(DocsSource.SummaryAbove(file, type.Name));
            }
            DocsMember member = DocsMemberReader.Read(type, SceneDocsModule.Instance.Source).Find(_member => _member.Name == memberName);
            return member == null ? null : DocsInline.ToPlainText(member.Summary);
        }

        public DocsModule Module
        {
            get { return SceneDocsModule.Instance; }
        }

        public Texture2D LoadImage(string _imagePath, string _fromPagePath)
        {
            string fromAsset = SceneDocsPageCache.AssetPathOf(_fromPagePath);
            if (fromAsset == null)
            {
                return null;
            }
            string assetPath = DocsFiles.Combine(DocsFiles.FolderOf(fromAsset), _imagePath);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }

        public string ResolveSourcePath(string _source, string _fromPagePath)
        {
            if (_source.StartsWith("lib:"))
            {
                return SceneDocsPaths.Library + _source.Substring(4);
            }
            string fromAsset = SceneDocsPageCache.AssetPathOf(_fromPagePath);
            if (fromAsset == null)
            {
                return null;
            }
            return DocsFiles.Combine(DocsFiles.FolderOf(fromAsset), _source);
        }

        public string ActionLabel(DocsDirective _directive)
        {
            return SceneDocsActions.LabelOf(_directive);
        }

        public string SampleFolder(string _number)
        {
            return SceneDocsTopics.SampleFolder(_number);
        }

        // The engine colours type names; this tells it where the types these pages name live.
        [UnityEditor.InitializeOnLoadMethod]
        private static void SearchSceneSystemNamespaces()
        {
            DocsTypeColours.SearchNamespaces("AbstractPixel.SceneManagement.", "AbstractPixel.SceneManagement.SceneScreens.",
                "AbstractPixel.SceneManagement.Editor.", "AbstractPixel.SceneTransitions.");
        }

        public VisualElement RenderDirective(DocsDirective _directive, DocsRenderContext _context)
        {
            switch (_directive.Name)
            {
                case "action": return ActionChip(_directive);
                case "timeline": return new SceneDocsTimelineView(navigate);
                case "your-project": return SceneDocsYourProject.Render(_directive.Argument(0));
                case "members": return DocsMemberTables.Render(_directive.Argument(0), _context);
                case "type-header": return DocsTypeHeader.Render(_directive.Argument(0), _context);
                case "decision": return DocsDecisions.DecisionHeader(_context.Page.Path, SceneDocsModule.Instance.Topics, SceneDocsTopics.AdrPrefix);
                case "code-map": return SceneDocsDiagram.CodeMap();
                case "adr-list": return DocsDecisions.DecisionList(navigate, SceneDocsTopics.AdrPaths(), SceneDocsModule.Instance.Topics, SceneDocsTopics.AdrPrefix);
                case "diagram": return SceneDocsDiagram.Parts(navigate);
                case "scene-status-demo": return SceneDocsStatusDemo.Render();
                case "locate": return SceneDocsLocate.Render(_directive.Argument(0), _directive.Argument(1), _directive.Argument(2));
                default: return null;
            }
        }

        private static VisualElement ActionChip(DocsDirective _directive)
        {
            string kind = _directive.Argument(0);
            string label = SceneDocsActions.LabelOf(_directive);
            Button chip = DocsChip.Create(SceneDocsActions.IconOf(kind), label, SceneDocsActions.TooltipOf(_directive), () => SceneDocsActions.Run(_directive));
            chip.userData = _directive;
            chip.AddToClassList("docs-action");
            bool selectsAScript = kind == "select" && _directive.Argument(1).EndsWith(".cs", System.StringComparison.OrdinalIgnoreCase);
            if (selectsAScript)
            {
                return WithOpenScriptChip(chip, _directive);
            }
            string place = PlaceOf(_directive);
            if (place != null)
            {
                return WithPlace(chip, _directive, place);
            }
            return chip;
        }

        // Where a settings button opens, from the pages' own paths: "Project Settings › Abstract Pixel › Scene System ›
        // Scene Groups Debugger", or "Preferences › Abstract Pixel › Scenes". Null for other buttons.
        private static string PlaceOf(DocsDirective _directive)
        {
            string kind = _directive.Argument(0);
            if (kind == "open-settings")
            {
                return Readable(SceneSystemSettingsProvider.PagePath) + " › " + _directive.Argument(1);
            }
            if (kind == "open-preferences")
            {
                return Readable(SceneOpeningPreferencesProvider.PagePath);
            }
            return null;
        }

        // "Project/Abstract Pixel/Scene System" reads "Project Settings › Abstract Pixel › Scene System".
        private static string Readable(string _settingsPath)
        {
            string[] parts = _settingsPath.Split('/');
            if (parts.Length > 0 && parts[0] == "Project")
            {
                parts[0] = "Project Settings";
            }
            return string.Join(" › ", parts);
        }

        // The button, and beside it a small muted path saying where it opens.
        private static VisualElement WithPlace(Button _chip, DocsDirective _directive, string _place)
        {
            VisualElement row = new VisualElement();
            row.userData = _directive;
            row.AddToClassList("docs-action");
            row.AddToClassList("docs-action-row");
            _chip.RemoveFromClassList("docs-action");
            _chip.tooltip = "Opens " + _place.Replace(" › ", " > ");
            row.Add(_chip);
            Label place = new Label(_place);
            place.AddToClassList("docs-action-place");
            place.tooltip = _chip.tooltip;
            row.Add(place);
            return row;
        }

        // "Select the script" on a type page gets "Open script in IDE" beside it, in the same chip style.
        private static VisualElement WithOpenScriptChip(Button _selectChip, DocsDirective _directive)
        {
            string scriptPath = _directive.Argument(1);
            VisualElement row = new VisualElement();
            row.userData = _directive;
            row.AddToClassList("docs-action");
            row.AddToClassList("docs-action-row");
            _selectChip.RemoveFromClassList("docs-action");
            row.Add(_selectChip);

            Button openChip = DocsChip.Create(DocsIcons.GlyphOpen, "Open script in IDE", "Opens " + System.IO.Path.GetFileName(scriptPath) + " in your code editor", () => SceneDocsActions.OpenScript(scriptPath));
            // A missing script leaves the button greyed out, so a click never fails.
            bool scriptExists = SceneDocsActions.ScriptAt(scriptPath) != null;
            openChip.SetEnabled(scriptExists);
            row.Add(openChip);
            return row;
        }
    }
}
