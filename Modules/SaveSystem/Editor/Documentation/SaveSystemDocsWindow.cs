using AbstractPixel.EditorModules.Documentation;
using AbstractPixel.SaveSystem.Editor;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>The save system documentation window. The shared window does the work (<see cref="DocsWindowBase"/>); this gives it the module's Home topic and host.</summary>
    public class SaveSystemDocsWindow : DocsWindowBase
    {
        protected override DocsModule Module
        {
            get { return SaveSystemDocsModule.Instance; }
        }

        protected override string HomeTopic
        {
            get { return SaveSystemDocTopics.Home; }
        }

        protected override IDocsHost CreateHost(System.Action<string> _navigate)
        {
            return new SaveSystemDocsHost(_navigate);
        }

        [MenuItem(SaveSystemDocs.MenuPath, false, 1)]
        public static void OpenHome()
        {
            OpenAt(SaveSystemDocTopics.Home);
        }

        /// <summary>Opens (or focuses) the window at a topic id.</summary>
        public static SaveSystemDocsWindow OpenAt(string _topicId)
        {
            SaveSystemDocsWindow window = GetWindow<SaveSystemDocsWindow>();
            window.OpenAtTopic(_topicId);
            return window;
        }

        // The "?" in the tab bar. Unity calls this by reflection, as for the Inspector's lock.
        private void ShowButton(Rect _position)
        {
            DrawHelpButton(_position, "Open the Save System documentation Home page");
        }
    }
}
