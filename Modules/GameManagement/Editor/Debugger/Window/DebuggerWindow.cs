using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>The Game State Debugger window: the machine's journal as a list, with the selected row's changes underneath. Dockable; follows Play mode live.</summary>
    public class DebuggerWindow : EditorWindow
    {
        /// <summary>The menu item that opens the debugger window.</summary>
        public const string MenuPath = "Tools/External Project Tools/Game Management/Game State Debugger";
        private const float PollSeconds = 0.1f;

        // Kept in the window so the filter and the order survive a script recompile.
        [SerializeField] private JournalOutcomes shownOutcomes = JournalOutcomes.All;
        [SerializeField] private bool newestFirst = true;

        private DebuggerWindowView view;

        /// <summary>Opens the debugger window.</summary>
        [MenuItem(MenuPath)]
        public static void Open()
        {
            DebuggerWindow window = GetWindow<DebuggerWindow>(false, "Game State Debugger", true);
            window.minSize = new Vector2(300, 200);
            window.Show();
        }

        private void CreateGUI()
        {
            view = new DebuggerWindowView(rootVisualElement, shownOutcomes, newestFirst);
            view.ViewChanged = RememberView;
            view.Refresh();
            // Cheap: it compares the machine and the journal's version, and redraws only when one moved.
            rootVisualElement.schedule.Execute(view.RefreshIfJournalMoved).Every((long)(PollSeconds * 1000f));
        }

        private void RememberView(JournalOutcomes _shown, bool _newestFirst)
        {
            shownOutcomes = _shown;
            newestFirst = _newestFirst;
        }
    }
}
