using AbstractPixel.Settings.Editor;
using UnityEditor;

namespace AbstractPixel.Settings.Documentation
{
    /// <summary>
    /// Connects the Settings Page's "?" buttons to the docs window. The Settings Editor assembly cannot see the docs
    /// window, so this class hands it the way to open one when the Editor loads.
    /// </summary>
    [InitializeOnLoad]
    internal static class SettingsDocsRegistration
    {
        static SettingsDocsRegistration()
        {
            SettingsDocs.Handler = OpenTopic;
        }

        private static void OpenTopic(string _topicId)
        {
            SettingsDocsWindow.OpenAt(_topicId);
        }
    }
}
