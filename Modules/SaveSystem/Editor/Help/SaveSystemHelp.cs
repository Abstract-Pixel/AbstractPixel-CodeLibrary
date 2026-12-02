using AbstractPixel.Core.Editor.UI;
using AbstractPixel.EditorModules.Documentation;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>The help row every save system inspector shows: the documentation engine's help buttons, wired to the save documentation.</summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class SaveSystemHelp
    {
        private static readonly DocsHelpButtons Buttons = new DocsHelpButtons(SaveSystemDocs.Open, "save system documentation");

        public static VisualElement HelpRow(string _summary, string _topicId)
        {
            return Buttons.HelpRow(_summary, _topicId, EditorUI.TextColour);
        }
    }
}
