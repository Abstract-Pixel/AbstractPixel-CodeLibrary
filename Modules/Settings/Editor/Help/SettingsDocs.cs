using System;
using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.Settings.Editor
{
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    /// <summary>
    /// The one way Settings Editor code opens the documentation. The docs window lives in its own assembly, which
    /// references this one, so it sets <see cref="Handler"/> when the Editor loads. Pass a topic id from
    /// <see cref="SettingsDocTopics"/>.
    /// </summary>
    public static class SettingsDocs
    {
        private static readonly DocsHelpOpener Opener = new DocsHelpOpener("[Settings documentation]");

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
