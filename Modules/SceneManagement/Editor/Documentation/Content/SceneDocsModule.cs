using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.SceneManagement.Documentation
{
    /// <summary>
    /// The scene documentation's settings for the shared docs engine, and the one set of engine services built from
    /// them. The other Scene docs classes are thin: they pass the Scene's own values to these services.
    /// </summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class SceneDocsModule
    {
        public const string LogPrefix = "[Scene documentation]";

        public static readonly DocsModule Instance = new DocsModule(CreateSettings());

        private static DocsModuleSettings CreateSettings()
        {
            DocsModuleSettings settings = new DocsModuleSettings();
            settings.LibraryRoot = SceneDocsPaths.Library;
            settings.PagesRoot = SceneDocsPaths.Pages;
            settings.ContentsPath = SceneDocsPaths.Contents;
            settings.GlossaryPath = SceneDocsPaths.Glossary;
            settings.SourceFolders = new[] { SceneDocsPaths.Module, SceneDocsPaths.Library + "Modules/SceneTransitionSystem/" };
            settings.LogPrefix = LogPrefix;
            settings.Title = SceneDocumentationWindow.WindowTitle;
            settings.IconName = DocsIcons.SceneFile;
            settings.Accent = AbstractPixel.SceneManagement.Editor.SceneSystemBranding.Accent;
            // The old keys, so a saved rail width, split position and open foldouts survive the move to the shared engine.
            settings.PrefsKeyPrefix = "AbstractPixel.SceneDocs.";
            settings.ViewKeyPrefix = "scene-docs";
            settings.ReporterName = "the scene system";
            settings.TypeNamespaces = new[]
            {
                "AbstractPixel.SceneManagement.", "AbstractPixel.SceneManagement.SceneScreens.",
                "AbstractPixel.SceneManagement.Editor.", "AbstractPixel.SceneTransitions."
            };
            settings.KnownDirectives = SceneDocsDirectives.Known;
            settings.ExtraFileFor = SceneDocsTopics.ExtraFileFor;
            settings.ExtraTopicFor = SceneDocsTopics.ExtraTopicFor;
            settings.CategoryByPagePrefix.Add("types/", "Types");
            settings.CategoryByPagePrefix.Add("samples", "Samples");
            return settings;
        }
    }
}
