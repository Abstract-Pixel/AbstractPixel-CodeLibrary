using AbstractPixel.EditorModules.Documentation;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>The help button ("?") and "Learn more" link of the Settings Page: the documentation engine's buttons, wired to the Settings documentation.</summary>
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class SettingsHelp
    {
        private static readonly DocsHelpButtons Buttons = new DocsHelpButtons(SettingsDocs.Open, "Settings documentation");

        internal static Button Button(string _topicId, string _tooltip)
        {
            return Buttons.Button(_topicId, _tooltip);
        }

        internal static Button LearnMore(string _topicId)
        {
            return Buttons.LearnMore(_topicId, new UnityEngine.Color(0.48f, 0.67f, 0.97f));
        }
    }
}
