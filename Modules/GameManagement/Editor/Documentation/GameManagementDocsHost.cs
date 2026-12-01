using System;
using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.GameManagement.Documentation
{
    /// <summary>
    /// The Game Management documentation's answers to the renderer. Links, terms, images and every directive the pages
    /// use today come from <see cref="DocsHostBase"/>.
    /// </summary>
    public class GameManagementDocsHost : DocsHostBase
    {
        public GameManagementDocsHost(Action<string> _navigate) : base(_navigate)
        {
        }

        public override DocsModule Module
        {
            get { return GameManagementDocsModule.Instance; }
        }
    }
}
