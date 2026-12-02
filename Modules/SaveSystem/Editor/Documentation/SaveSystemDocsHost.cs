using System;
using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>
    /// The save system documentation's answers to the renderer. Links, terms, images and every directive the pages
    /// use come from <see cref="DocsHostBase"/>.
    /// </summary>
    public class SaveSystemDocsHost : DocsHostBase
    {
        public SaveSystemDocsHost(Action<string> _navigate) : base(_navigate)
        {
        }

        public override DocsModule Module
        {
            get { return SaveSystemDocsModule.Instance; }
        }
    }
}
