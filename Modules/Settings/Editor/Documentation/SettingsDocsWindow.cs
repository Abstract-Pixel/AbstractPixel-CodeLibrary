using AbstractPixel.EditorModules.Documentation;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Documentation
{
    /// <summary>The Settings documentation window. The shared window does the work (<see cref="DocsWindowBase"/>); this gives it the module's Home topic and host.</summary>
    public class SettingsDocsWindow : DocsWindowBase
    {
        protected override DocsModule Module
        {
            get { return SettingsDocsModule.Instance; }
        }

        protected override string HomeTopic
        {
            get { return SettingsDocsModule.HOME_TOPIC; }
        }

        protected override IDocsHost CreateHost(System.Action<string> _navigate)
        {
            return new SettingsDocsHost(_navigate);
        }

        [MenuItem(SettingsDocsModule.MENU_PATH, false, 1001)]
        public static void OpenHome()
        {
            OpenAt(SettingsDocsModule.HOME_TOPIC);
        }

        /// <summary>Opens (or focuses) the window at a topic id.</summary>
        public static SettingsDocsWindow OpenAt(string _topicId)
        {
            SettingsDocsWindow window = GetWindow<SettingsDocsWindow>();
            window.OpenAtTopic(_topicId);
            return window;
        }

        // The "?" in the tab bar. Unity calls this by reflection, as for the Inspector's lock.
        private void ShowButton(Rect _position)
        {
            DrawHelpButton(_position, "Open the Settings documentation Home page");
        }
    }
}
