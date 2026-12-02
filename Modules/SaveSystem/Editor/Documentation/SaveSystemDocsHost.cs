using System;
using AbstractPixel.EditorModules.Documentation;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>
    /// The save system documentation's answers to the renderer. Links, terms, images and the engine's own directives
    /// come from <see cref="DocsHostBase"/>. This class adds the save pages' blocks, which the engine draws from the
    /// content given here: try-it, the "press Save" step-through and the file format preview.
    /// </summary>
    public class SaveSystemDocsHost : DocsHostBase
    {
        public const string TryItDirective = "try-it";
        public const string SaveStepsDirective = "save-steps";
        public const string FormatPreviewDirective = "format-preview";
        public const string LocateDirective = "locate";
        public const string StepsDirective = "steps";

        public SaveSystemDocsHost(Action<string> _navigate) : base(_navigate)
        {
        }

        public override DocsModule Module
        {
            get { return SaveSystemDocsModule.Instance; }
        }

        protected override VisualElement RenderModuleDirective(DocsDirective _directive, DocsRenderContext _context)
        {
            switch (_directive.Name)
            {
                case TryItDirective: return DocsTryItBlock.Create(SaveSystemTryItLessons.All(), Module.Types.Colours);
                case SaveStepsDirective: return DocsStepThroughBlock.Create(SaveSystemSaveSteps.All(), SaveSystemSaveSteps.Zones());
                case StepsDirective: return SaveSystemStepSets.Create(_directive.Argument(0));
                case FormatPreviewDirective: return SaveSystemFormatPreview.Create();
                case LocateDirective: return SaveSystemDocsLocate.Render(_directive.Argument(0), _directive.Argument(1), _directive.Argument(2));
                default: return null;
            }
        }
    }
}
