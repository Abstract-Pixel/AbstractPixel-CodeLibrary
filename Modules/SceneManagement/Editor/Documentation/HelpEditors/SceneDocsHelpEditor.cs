using AbstractPixel.EditorModules.Documentation;
using AbstractPixel.SceneManagement.Editor;
using UnityEngine.UIElements;

namespace AbstractPixel.SceneManagement.Documentation
{
    /// <summary>
    /// A UI Toolkit inspector for a scene system component or asset that has none of its own: a help row (a one-line
    /// summary and the help button) above Unity's default inspector, which is drawn unchanged.
    /// </summary>
    public abstract class SceneDocsHelpEditor : DocsHelpEditor
    {
        protected override VisualElement CreateHelpRow(string _summary, string _topicId)
        {
            return SceneSystemHelp.HelpRow(_summary, _topicId);
        }
    }
}
