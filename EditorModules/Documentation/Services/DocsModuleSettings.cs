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

        /// <summary>The window title and the name its "?" button opens, for example "Scene documentation".</summary>
        public string Title = "Documentation";

        /// <summary>Starts the EditorPrefs keys the engine saves for this module (the rail width). Keep a module's old prefix so saved values survive.</summary>
        public string PrefsKeyPrefix = "AbstractPixel.Docs.";

        /// <summary>Starts the view-data and session keys the engine uses (split position, tree state, open foldouts), for example "scene-docs".</summary>
        public string ViewKeyPrefix = "docs";

        /// <summary>The colour of a thin line under the window's toolbar. Null keeps the engine's neutral look.</summary>
        public UnityEngine.Color? Accent;

        /// <summary>The built-in Editor icon on the window's tab (a name from <see cref="DocsIcons"/>).</summary>
        public string IconName = DocsIcons.Help;

        /// <summary>Who reports the messages a "done-when" step waits for, said in a step's tooltip ("Ticks when the scene system reports ...").</summary>
        public string ReporterName = "the module";

        /// <summary>Namespaces (each ending in ".") searched first for the types the pages name, so a type name finds its kind colour.</summary>
        public string[] TypeNamespaces = new string[0];

        /// <summary>The directive names the module's pages may use: the engine's core names to start with, and the module adds its own. Any other name is reported where it is written.</summary>
        public HashSet<string> KnownDirectives = new HashSet<string>(DocsCoreDirectives.Names);

        /// <summary>Gives the file of a topic the module keeps outside the pages folder (its samples, say), or null.</summary>
        public Func<string, string> ExtraFileFor;

        /// <summary>Gives the topic of a file outside the pages folder, or null.</summary>
        public Func<string, string> ExtraTopicFor;

        /// <summary>The search category of a page that starts with a prefix, for example "types/" gives "Types". Other pages are "Pages".</summary>
        public Dictionary<string, string> CategoryByPagePrefix = new Dictionary<string, string>();
    }
}
