using System;
using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.Settings.Documentation
{
    /// <summary>The Settings documentation's answers to the renderer. Links, terms and images come from <see cref="DocsHostBase"/>.</summary>
    public class SettingsDocsHost : DocsHostBase
    {
        public SettingsDocsHost(Action<string> _navigate) : base(_navigate)
        {
        }

        public override DocsModule Module
        {
            get { return SettingsDocsModule.Instance; }
        }
    }
}
