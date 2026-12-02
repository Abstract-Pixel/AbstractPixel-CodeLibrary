using AbstractPixel.EditorModules.Documentation;
using AbstractPixel.SaveSystem.Editor;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>The SaveDestroyed inspector: Unity's default fields under a save documentation help row.</summary>
    [CustomEditor(typeof(SaveDestroyed))]
    public class SaveDestroyedHelpEditor : DocsHelpEditor
    {
        protected override string Summary
        {
            get { return "Remembers that this object was destroyed, so it stays gone. No code."; }
        }

        protected override string TopicId
        {
            get { return SaveSystemDocTopics.ApiPage("SaveDestroyed"); }
        }

        protected override VisualElement CreateHelpRow(string _summary, string _topicId)
        {
            return SaveSystemHelp.HelpRow(_summary, _topicId);
        }
    }
}
