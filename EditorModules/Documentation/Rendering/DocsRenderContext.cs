using System.Collections.Generic;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>One page being drawn: its parsed form, the host, the step lists that tick and each heading's row.</summary>
    public class DocsRenderContext
    {
        public DocsPage Page { get; private set; }
        public IDocsHost Host { get; private set; }

        /// <summary>The settings of the module that owns the page (log prefix, key prefixes and so on).</summary>
        public DocsModuleSettings Settings
        {
            get { return Host.Module.Settings; }
        }
        public List<DocsStepList> StepLists { get; private set; } = new List<DocsStepList>();
        public Dictionary<string, VisualElement> HeadingRows { get; private set; } = new Dictionary<string, VisualElement>();

        /// <summary>How many numbered sections the new layout has drawn so far, so sections from directives number on.</summary>
        public int SectionCount { get; set; }

        public DocsRenderContext(DocsPage _page, IDocsHost _host)
        {
            Page = _page;
            Host = _host;
        }
    }
}
