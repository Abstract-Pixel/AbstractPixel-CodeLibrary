using AbstractPixel.EditorModules.Documentation;
using AbstractPixel.SaveSystem.Editor;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>The SaveTransform inspector: Unity's default fields under a save documentation help row.</summary>
    [CustomEditor(typeof(SaveTransform))]
    public class SaveTransformHelpEditor : DocsHelpEditor
    {
        protected override string Summary
        {
            get { return "Saves this object's position, rotation and scale. No code."; }
        }

        protected override string TopicId
        {
            get { return SaveSystemDocTopics.ApiPage("SaveTransform"); }
        }

        protected override VisualElement CreateHelpRow(string _summary, string _topicId)
        {
            return SaveSystemHelp.HelpRow(_summary, _topicId);
        }
    }
}
