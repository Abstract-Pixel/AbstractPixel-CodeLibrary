using AbstractPixel.EditorModules.Documentation;
using AbstractPixel.SaveSystem.Editor;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>The MonoSaveActions inspector: Unity's default fields under a save documentation help row.</summary>
    [CustomEditor(typeof(MonoSaveActions))]
    public class MonoSaveActionsHelpEditor : DocsHelpEditor
    {
        protected override string Summary
        {
            get { return "Save, load and reset from a UnityEvent: point a button's On Click at SaveAll or LoadAll."; }
        }

        protected override string TopicId
        {
            get { return SaveSystemDocTopics.ApiPage("MonoSaveActions"); }
        }

        protected override VisualElement CreateHelpRow(string _summary, string _topicId)
        {
            return SaveSystemHelp.HelpRow(_summary, _topicId);
        }
    }
}
