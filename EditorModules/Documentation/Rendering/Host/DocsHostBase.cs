using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// The part of a module's answers to the renderer that is the same for every module: links open topics, terms show
    /// glossary definitions, type names link to type pages, images and source files are found beside the page, and the
    /// engine's own directives (action chips, members, type header, decisions) are drawn. A module derives from this,
    /// says which <see cref="DocsModule"/> it is, and adds only what is its own.
    /// </summary>
    public abstract class DocsHostBase : IDocsHost
    {
        private readonly Action<string> navigate;
        private Dictionary<string, string> termTopics;
        private int termTopicsVersion = -1;

        protected DocsHostBase(Action<string> _navigate)
        {
            navigate = _navigate;
        }

        /// <summary>The services of the module that owns the pages.</summary>
        public abstract DocsModule Module { get; }

        /// <summary>Opens a topic in the window. For a module's own directives, such as a parts diagram, that link to pages.</summary>
        protected Action<string> Navigate
        {
            get { return navigate; }
        }

        /// <summary>The topic prefix a decision page has ("adr/"). Decisions are off unless <see cref="DecisionPaths"/> gives some.</summary>
        protected virtual string DecisionPrefix
        {
            get { return "adr/"; }
        }

        /// <summary>The asset paths of the module's decision records (ADRs), for the decision list.</summary>
        protected virtual List<string> DecisionPaths()
        {
            return new List<string>();
        }

        public void OpenLink(string _target, string _fromPagePath)
        {
            string topic = TopicOfTarget(_target, _fromPagePath);
            if (topic == null)
            {
                Debug.LogWarning(Module.Settings.LogPrefix + " The link \"" + _target + "\" on " + _fromPagePath + " goes to no page.");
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
            string fromAsset = Module.Pages.AssetPathOf(_fromPagePath);
            if (fromAsset == null)
            {
                return null;
            }
            return Module.Contents.TopicOfLink(_target, fromAsset);
        }

        // "type:Inventory.Count" opens the Inventory page at the Count row.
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
            return Module.Types.TargetFor(_code, TypeOfPage(_fromPagePath));
        }

        // "types/inventory.md" is the Inventory page; any other page has no type of its own.
        private string TypeOfPage(string _pagePath)
        {
            if (_pagePath == null || !_pagePath.StartsWith("types/"))
            {
                return null;
            }
            string file = Module.Pages.AssetPathOf(_pagePath);
            return file == null ? null : System.IO.Path.GetFileNameWithoutExtension(file);
        }

        // The term list is read again when a Markdown file changed.
        private Dictionary<string, string> TermTopics()
        {
            if (termTopics == null || termTopicsVersion != DocsAssetWatcher.Version)
            {
                termTopics = Module.Contents.TermTopics();
                termTopicsVersion = DocsAssetWatcher.Version;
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
        private string PageTitleOf(string _topic)
        {
            string page = _topic;
            int hash = page.IndexOf('#');
            string section = hash >= 0 ? page.Substring(hash + 1) : "";
            if (hash >= 0)
            {
                page = page.Substring(0, hash);
            }
            string title = page;
            foreach (DocsContentsEntry entry in Module.Contents.Flatten())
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
                return Module.Glossary.TooltipFor(_target.Substring(5));
            }
            if (_target != null && _target.StartsWith(DocsTypeIndex.Scheme))
            {
                return TypeTooltip(_target);
            }
            return null;
        }

        // The member's one-line summary, or the type's first sentence.
        private string TypeTooltip(string _target)
        {
            string typeName;
            string memberName;
            DocsTypeIndex.Split(_target, out typeName, out memberName);
            Type type = Module.Types.TypeNamed(typeName);
            if (type == null)
            {
                return null;
            }
            if (memberName.Length == 0)
            {
                string file = Module.Source.FileDeclaring(type.Name);
                return file == null ? null : DocsSource.FirstSentence(DocsSource.SummaryAbove(file, type.Name));
            }
            DocsMember member = DocsMemberReader.Read(type, Module.Source).Find(_member => _member.Name == memberName);
            return member == null ? null : DocsInline.ToPlainText(member.Summary);
        }

        public Texture2D LoadImage(string _imagePath, string _fromPagePath)
        {
            string fromAsset = Module.Pages.AssetPathOf(_fromPagePath);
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
                return Module.Settings.LibraryRoot + _source.Substring(4);
            }
            string fromAsset = Module.Pages.AssetPathOf(_fromPagePath);
            if (fromAsset == null)
            {
                return null;
            }
            return DocsFiles.Combine(DocsFiles.FolderOf(fromAsset), _source);
        }

        public virtual string ActionLabel(DocsDirective _directive)
        {
            return DocsActions.LabelOf(_directive);
        }

        /// <summary>The asset path of a numbered sample's folder. A module with samples says where they are; the default has none.</summary>
        public virtual string SampleFolder(string _number)
        {
            return null;
        }

        /// <summary>The icon of an action kind. A module overrides this for its own kinds and asks the base for the rest.</summary>
        protected virtual string ActionIcon(string _kind)
        {
            return DocsActions.IconOf(_kind);
        }

        /// <summary>The tooltip of an action chip. A module overrides this for its own kinds and asks the base for the rest.</summary>
        protected virtual string ActionTooltip(DocsDirective _directive)
        {
            return DocsActions.TooltipOf(_directive) ?? "";
        }

        /// <summary>Runs an action chip. A module overrides this for its own kinds and asks the base for the rest.</summary>
        protected virtual void RunAction(DocsDirective _directive)
        {
            string result;
            bool wasRun = DocsActions.TryRun(_directive, out result);
            if (!wasRun)
            {
                Debug.LogWarning(Module.Settings.LogPrefix + " Unknown action kind '" + _directive.Argument(0) + "'.");
            }
        }

        /// <summary>Where an action chip opens, shown beside it ("Preferences › Abstract Pixel › Scenes"), or null for none.</summary>
        protected virtual string ActionPlace(DocsDirective _directive)
        {
            return null;
        }

        /// <summary>The "Find it in" bar of a sample page. The default selects the object in the sample scene.</summary>
        protected virtual VisualElement RenderLocate(DocsDirective _directive)
        {
            return DocsLocateInScene.Render(_directive.Argument(0), _directive.Argument(1), _directive.Argument(2), Module.Settings.LogPrefix);
        }

        /// <summary>Draws a directive that is the module's own. Return null to show nothing.</summary>
        protected virtual VisualElement RenderModuleDirective(DocsDirective _directive, DocsRenderContext _context)
        {
            return null;
        }

        public VisualElement RenderDirective(DocsDirective _directive, DocsRenderContext _context)
        {
            switch (_directive.Name)
            {
                case "action":
                    if (_directive.Argument(0) == "menu")
                    {
                        return DocsMenuRow.Create(_directive, Module.Settings.LogPrefix);
                    }
                    if (_directive.Argument(0) == "play-stop")
                    {
                        return DocsPlayStopRow.Create(_directive);
                    }
                    return DocsActionChips.Create(_directive, ActionIcon(_directive.Argument(0)), ActionTooltip(_directive), () => RunAction(_directive), ActionPlace(_directive));
                case "members": return DocsMemberTables.Render(_directive.Argument(0), _context);
                case "type-header": return DocsTypeHeader.Render(_directive.Argument(0), _context);
                case "decision": return DocsDecisions.DecisionHeader(_context.Page.Path, Module.Topics, DecisionPrefix);
                case "adr-list": return DocsDecisions.DecisionList(navigate, DecisionPaths(), Module.Topics, DecisionPrefix);
                case "locate": return RenderLocate(_directive);
                default: return RenderModuleDirective(_directive, _context);
            }
        }
    }
}
