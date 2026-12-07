using AbstractPixel.EditorModules.Documentation;
using System;
using System.Collections.Generic;
using AbstractPixel.SceneManagement.Editor;
using UnityEngine.UIElements;

namespace AbstractPixel.SceneManagement.Documentation
{
    /// <summary>
    /// The scene documentation's answers to the renderer. Links, terms, images and the engine's own directives come from
    /// <see cref="DocsHostBase"/>; this adds the scene action kinds and the directives only these pages use: the
    /// timeline, "Your project", the code map, the design decisions list, the parts diagram and the locate bar.
    /// </summary>
    public class SceneDocsHost : DocsHostBase
    {
        public SceneDocsHost(Action<string> _navigate) : base(_navigate)
        {
        }

        public override DocsModule Module
        {
            get { return SceneDocsModule.Instance; }
        }

        protected override string DecisionPrefix
        {
            get { return SceneDocsTopics.AdrPrefix; }
        }

        protected override List<string> DecisionPaths()
        {
            return SceneDocsTopics.AdrPaths();
        }

        public override string SampleFolder(string _number)
        {
            return SceneDocsTopics.SampleFolder(_number);
        }

        protected override string ActionIcon(string _kind)
        {
            return SceneDocsActions.IconOf(_kind);
        }

        protected override string ActionTooltip(DocsDirective _directive)
        {
            return SceneDocsActions.TooltipOf(_directive);
        }

        protected override void RunAction(DocsDirective _directive)
        {
            SceneDocsActions.Run(_directive);
        }

        // Where a settings button opens, from the pages' own paths: "Project Settings › Abstract Pixel › Scene System ›
        // Scene Groups Debugger", or "Preferences › Abstract Pixel › Scenes". Null for other buttons.
        protected override string ActionPlace(DocsDirective _directive)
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

        // Scene's bar marks its clicks as the docs opening scenes, so the sample follower does not react.
        protected override VisualElement RenderLocate(DocsDirective _directive)
        {
            return SceneDocsLocate.Render(_directive.Argument(0), _directive.Argument(1), _directive.Argument(2));
        }

        protected override VisualElement RenderModuleDirective(DocsDirective _directive, DocsRenderContext _context)
        {
            switch (_directive.Name)
            {
                case "timeline": return new SceneDocsTimelineView(Navigate);
                case "your-project": return SceneDocsYourProject.Render(_directive.Argument(0));
                case "code-map": return SceneDocsDiagram.CodeMap();
                case "diagram": return SceneDocsDiagram.Parts(Navigate);
                case "scene-status-demo": return SceneDocsStatusDemo.Render();
                case "scene-change-steps": return DocsStepThroughBlock.Create(SceneDocsChangeSteps.All(), SceneDocsChangeSteps.Zones());
                default: return null;
            }
        }
    }
}
