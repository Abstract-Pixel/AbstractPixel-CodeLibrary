using System.Collections.Generic;

namespace AbstractPixel.SceneManagement.Documentation
{
    /// <summary>The Scene System's GLOSSARY.md. The engine's glossary reader does the work.</summary>
    public static class SceneGlossary
    {
        /// <summary>Slug to (term, definition).</summary>
        public static Dictionary<string, KeyValuePair<string, string>> Terms
        {
            get { return SceneDocsModule.Instance.Glossary.Terms; }
        }

        /// <summary>"Scene group: An asset that..." for a slug, or null.</summary>
        public static string TooltipFor(string _slug)
        {
            return SceneDocsModule.Instance.Glossary.TooltipFor(_slug);
        }
    }
}
