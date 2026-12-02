using System;
using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>
    /// The one way save system Editor code opens the documentation. The docs window lives in its own assembly,
    /// which references this one, so it sets <see cref="Handler"/> when the Editor loads. Pass a topic id from
    /// <see cref="SaveSystemDocTopics"/>.
    /// </summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class SaveSystemDocs
    {
        /// <summary>The menu item that opens the documentation at Home.</summary>
        public const string MenuPath = "Tools/External Project Tools/Save System/Open Save System Documentation";

        private static readonly DocsHelpOpener Opener = new DocsHelpOpener("[Save system documentation]");

        /// <summary>Opens the documentation at a topic id. Set by the docs assembly at load.</summary>
        public static Action<string> Handler
        {
            get { return Opener.Handler; }
            set { Opener.Handler = value; }
        }

        /// <summary>Opens the documentation at this topic (a page path, then "#" and a heading id).</summary>
        public static void Open(string _topicId)
        {
            Opener.Open(_topicId);
        }
    }
}
