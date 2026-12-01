using AbstractPixel.Core.Editor.UI;
using AbstractPixel.EditorModules.Documentation;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>
    /// The help button ("?") and "Learn more" link every Game Management surface uses to open the documentation at the
    /// part about it: the documentation engine's buttons, wired to the Game Management documentation.
    /// </summary>
    #if UNITY_7000_0_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class GameManagementHelp
    {
        public const string ButtonClass = DocsHelpButtons.ButtonClass;
        public const string LinkClass = DocsHelpButtons.LinkClass;

        private static readonly DocsHelpButtons Buttons = new DocsHelpButtons(GameManagementDocs.Open, "Game Management documentation");

        public static Button Button(string _topicId, string _tooltip)
        {
            return Buttons.Button(_topicId, _tooltip);
        }

        public static Button LearnMore(string _topicId)
        {
            return Buttons.LearnMore(_topicId, EditorUI.LinkBlue);
        }

        public static VisualElement HelpRow(string _summary, string _topicId)
        {
            return Buttons.HelpRow(_summary, _topicId, EditorUI.TextColour);
        }

        public static void TitleBarButton(string _topicId)
        {
            Buttons.TitleBarButton(_topicId);
        }
    }
}
