using AbstractPixel.EditorModules.Documentation;
using AbstractPixel.SceneManagement.Editor;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.SceneManagement.Documentation
{
    /// <summary>
    /// The scene documentation window. The shared window does the work (<see cref="DocsWindowBase"/>); this keeps the
    /// class name and namespace that saved layouts use, and adds what is the scene module's own: the Home topic, the
    /// host, and the timeline that ticks the steps of the open page.
    /// </summary>
    public class SceneDocumentationWindow : DocsWindowBase
    {
        public const string WindowTitle = "Scene System documentation";

        protected override DocsModule Module
        {
            get { return SceneDocsModule.Instance; }
        }

        protected override string HomeTopic
        {
            get { return SceneSystemDocTopics.Home; }
        }

        protected override IDocsHost CreateHost(System.Action<string> _navigate)
        {
            return new SceneDocsHost(_navigate);
        }

        [MenuItem(SceneSystemDocs.MenuPath, false, 1001)]
        public static void OpenHome()
        {
            OpenAt(SceneSystemDocTopics.Home);
        }

        /// <summary>Opens (or focuses) the window at a topic id.</summary>
        public static SceneDocumentationWindow OpenAt(string _topicId)
        {
            SceneDocumentationWindow window = GetWindow<SceneDocumentationWindow>();
            window.OpenAtTopic(_topicId);
            return window;
        }

        protected override void OnWindowBuilt()
        {
            SceneDocsTimeline.RowAdded -= OnTimelineRow;
            SceneDocsTimeline.RowAdded += OnTimelineRow;
            SceneDocsTimeline.Cleared -= OnTimelineCleared;
            SceneDocsTimeline.Cleared += OnTimelineCleared;
        }

        private void OnDestroy()
        {
            SceneDocsTimeline.RowAdded -= OnTimelineRow;
            SceneDocsTimeline.Cleared -= OnTimelineCleared;
        }

        // The "?" in the tab bar. Unity calls this by reflection, as for the Inspector's lock.
        private void ShowButton(Rect _position)
        {
            DrawHelpButton(_position, "Open the scene documentation Home page");
        }

        private void OnTimelineRow(SceneDocsTimelineRow _row)
        {
            if (RenderContext == null)
            {
                return;
            }
            foreach (DocsStepList steps in RenderContext.StepLists)
            {
                steps.Report(_row.Message);
            }
        }

        private void OnTimelineCleared()
        {
            if (RenderContext == null)
            {
                return;
            }
            foreach (DocsStepList steps in RenderContext.StepLists)
            {
                steps.Reset();
            }
        }

        // A page opened during Play ticks the steps the rows so far already prove.
        protected override void OnPageDrawn()
        {
            foreach (SceneDocsTimelineRow row in SceneDocsTimeline.Rows)
            {
                OnTimelineRow(row);
            }
        }
    }
}
