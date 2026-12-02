using AbstractPixel.EditorModules.Documentation;
using AbstractPixel.SaveSystem.Editor;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>The SaveActiveState inspector: Unity's default fields under a save documentation help row.</summary>
    [CustomEditor(typeof(SaveActiveState))]
    public class SaveActiveStateHelpEditor : DocsHelpEditor
    {
        protected override string Summary
        {
            get { return "Saves whether this object is switched on or off. No code."; }
        }

        protected override string TopicId
        {
            get { return SaveSystemDocTopics.ApiPage("SaveActiveState"); }
        }

        protected override VisualElement CreateHelpRow(string _summary, string _topicId)
        {
            return SaveSystemHelp.HelpRow(_summary, _topicId);
        }
    }
}
