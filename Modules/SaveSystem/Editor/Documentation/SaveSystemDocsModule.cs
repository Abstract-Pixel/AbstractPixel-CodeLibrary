using AbstractPixel.EditorModules.Documentation;
using AbstractPixel.SaveSystem.Editor;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>
    /// The save system documentation's settings for the shared docs engine, and the one set of engine services
    /// built from them. The other classes here are thin: they pass these values to the engine.
    /// </summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class SaveSystemDocsModule
    {
        // The floppy disk tab icon. It lives here, not in the docs engine, because the engine knows no module.
        private const string SaveDiskIconName = "SaveAs";

        public const string LogPrefix = "[Save system documentation]";
        public const string WindowTitle = "Save System documentation";

        private const string Library = "Packages/com.abstractpixel.library/";
        private const string Module = Library + "Modules/SaveSystem/";
        public const string Pages = Module + "Editor/Documentation/Pages/";

        public static readonly DocsModule Instance = new DocsModule(CreateSettings());

        private static DocsModuleSettings CreateSettings()
        {
            DocsModuleSettings settings = new DocsModuleSettings();
            settings.LibraryRoot = Library;
            settings.PagesRoot = Pages;
            settings.ContentsPath = Pages + "Contents.md";
            settings.GlossaryPath = Module + "GLOSSARY.md";
            settings.SourceFolders = new[] { Module };
            settings.LogPrefix = LogPrefix;
            settings.Title = WindowTitle;
            settings.IconName = SaveDiskIconName;
            settings.Accent = SaveSystemBranding.Accent;
            settings.PrefsKeyPrefix = "AbstractPixel.SaveSystemDocs.";
            settings.ViewKeyPrefix = "save-docs";
            settings.ReporterName = "Save System";
            settings.TypeNamespaces = new[] { "AbstractPixel.SaveSystem." };
            settings.CategoryByPagePrefix.Add("api/", "API");
            settings.KnownDirectives.Add(SaveSystemDocsHost.TryItDirective);
            settings.KnownDirectives.Add(SaveSystemDocsHost.SaveStepsDirective);
            settings.KnownDirectives.Add(SaveSystemDocsHost.StepsDirective);
            settings.KnownDirectives.Add(SaveSystemDocsHost.FormatPreviewDirective);
            return settings;
        }
    }
}
