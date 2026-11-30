using System;
using System.Collections.Generic;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// Everything that makes one module's documentation different from another's: where its files are, which
    /// directives its pages may use, and what its log lines say. The engine holds no module names: each module
    /// fills this in once and passes it to <see cref="DocsModule"/>.
    /// </summary>
    public class DocsModuleSettings
    {
        /// <summary>The package root as an asset path, with a trailing slash. A script's path is shown relative to it.</summary>
        public string LibraryRoot = "Packages/com.abstractpixel.library/";

        /// <summary>The folder of the Markdown pages as an asset path, with a trailing slash.</summary>
        public string PagesRoot;

        /// <summary>The Contents.md file (the sidebar tree and the term pages).</summary>
        public string ContentsPath;

        /// <summary>The module's GLOSSARY.md.</summary>
        public string GlossaryPath;

        /// <summary>The folders whose .cs files the type pages read, as asset paths with a trailing slash.</summary>
        public string[] SourceFolders = new string[0];

        /// <summary>Starts every warning the engine logs for this module, for example "[Scene documentation]".</summary>
        public string LogPrefix = "[Documentation]";

        /// <summary>The directive names the module's pages may use. Any other name is reported where it is written.</summary>
        public HashSet<string> KnownDirectives = new HashSet<string>();

        /// <summary>Gives the file of a topic the module keeps outside the pages folder (its samples, say), or null.</summary>
        public Func<string, string> ExtraFileFor;

        /// <summary>Gives the topic of a file outside the pages folder, or null.</summary>
        public Func<string, string> ExtraTopicFor;

        /// <summary>The search category of a page that starts with a prefix, for example "types/" gives "Types". Other pages are "Pages".</summary>
        public Dictionary<string, string> CategoryByPagePrefix = new Dictionary<string, string>();
    }
}
