using UnityEditor;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// Counts the times a Markdown page is added, changed, moved or deleted. Caches that depend on the pages
    /// compare the number they saw last, so a changed page shows up without a domain reload.
    /// </summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public class DocsAssetWatcher : AssetPostprocessor
    {
        /// <summary>Goes up by one each time a .md file changes.</summary>
        public static int Version { get; private set; }

        /// <summary>For tests and for code that edits pages itself.</summary>
        public static void MarkChanged()
        {
            Version++;
        }

        private static void OnPostprocessAllAssets(string[] _imported, string[] _deleted, string[] _moved, string[] _movedFrom)
        {
            if (AnyMarkdown(_imported) || AnyMarkdown(_deleted) || AnyMarkdown(_moved) || AnyMarkdown(_movedFrom))
            {
                Version++;
            }
        }

        private static bool AnyMarkdown(string[] _paths)
        {
            foreach (string path in _paths)
            {
                if (path.EndsWith(".md", System.StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
