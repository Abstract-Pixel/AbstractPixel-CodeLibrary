using AbstractPixel.EditorModules.Documentation;
using AbstractPixel.GameManagement.Editor;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.GameManagement.Documentation
{
    /// <summary>The Game Management documentation window. The shared window does the work (<see cref="DocsWindowBase"/>); this gives it the module's Home topic and host.</summary>
    public class GameManagementDocsWindow : DocsWindowBase
    {
        protected override DocsModule Module
        {
            get { return GameManagementDocsModule.Instance; }
        }

        protected override string HomeTopic
        {
            get { return GameManagementDocTopics.Home; }
        }

        protected override IDocsHost CreateHost(System.Action<string> _navigate)
        {
            return new GameManagementDocsHost(_navigate);
        }

        [MenuItem(GameManagementDocs.MenuPath, false, 1001)]
        public static void OpenHome()
        {
            OpenAt(GameManagementDocTopics.Home);
        }

        /// <summary>Opens (or focuses) the window at a topic id.</summary>
        public static GameManagementDocsWindow OpenAt(string _topicId)
        {
            GameManagementDocsWindow window = GetWindow<GameManagementDocsWindow>();
            window.OpenAtTopic(_topicId);
            return window;
        }

        // The "?" in the tab bar. Unity calls this by reflection, as for the Inspector's lock.
        private void ShowButton(Rect _position)
        {
            DrawHelpButton(_position, "Open the Game Management documentation Home page");
        }
    }
}
