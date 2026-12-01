using System;
using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>
    /// The one way Game Management Editor code opens the documentation. The docs window lives in its own assembly,
    /// which references this one, so it sets <see cref="Handler"/> when the Editor loads. Pass a topic id from
    /// <see cref="GameManagementDocTopics"/>.
    /// </summary>
    #if UNITY_7000_0_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    /// <summary>Opens the Game Management documentation window, at a page or at a heading of a page.</summary>
    public static class GameManagementDocs
    {
        /// <summary>The menu item that opens the documentation at Home.</summary>
        public const string MenuPath = "Tools/External Project Tools/Game Management/Open Game Management Documentation";

        private static readonly DocsHelpOpener Opener = new DocsHelpOpener("[Game management documentation]");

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
