using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// What the renderer asks of the module that shows the pages: where links go, what a term means, how to draw a
    /// directive, and where an image or a script file is. Keeps the renderer free of any module's types.
    /// </summary>
    public interface IDocsHost
    {
        /// <summary>Follows a link written on a page (a relative .md path with an optional #anchor, term:slug or http).</summary>
        void OpenLink(string _target, string _fromPagePath);

        /// <summary>The tooltip for a link: a term's definition, or where a page link goes. Null for none.</summary>
        string TooltipFor(string _target);

        /// <summary>The tooltip for a link on a page: what it is, then where a click goes.</summary>
        string LinkTooltip(string _target, string _fromPagePath);

        /// <summary>The link target for a code span on a page ("type:SomeClass"), or null to leave it plain.</summary>
        string CodeLinkTarget(string _code, string _fromPagePath);

        /// <summary>The words on the button an action directive draws.</summary>
        string ActionLabel(DocsDirective _directive);

        /// <summary>The asset path of a numbered sample's folder, or null when there is none.</summary>
        string SampleFolder(string _number);

        /// <summary>The element for a directive line, or null to show nothing.</summary>
        VisualElement RenderDirective(DocsDirective _directive, DocsRenderContext _context);

        /// <summary>The image a page names, or null when it is missing.</summary>
        Texture2D LoadImage(string _imagePath, string _fromPagePath);

        /// <summary>The services of the module that owns the pages: topics, source reader, type index and so on.</summary>
        DocsModule Module { get; }

        /// <summary>The asset path of the script a code block names (source=...), or null.</summary>
        string ResolveSourcePath(string _source, string _fromPagePath);
    }
}
