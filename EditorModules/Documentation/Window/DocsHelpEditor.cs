using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// A UI Toolkit inspector for a component or asset that has none of its own: a help row (a one-line summary and
    /// the help button) above Unity's default inspector, which is drawn unchanged. A module derives once, saying how
    /// its help row is built, and each help editor then gives only a summary and a topic.
    /// </summary>
    public abstract class DocsHelpEditor : UnityEditor.Editor
    {
        protected abstract string Summary { get; }
        protected abstract string TopicId { get; }

        /// <summary>Builds the help row: the module's help buttons, with its colours.</summary>
        protected abstract VisualElement CreateHelpRow(string _summary, string _topicId);

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();
            root.Add(CreateHelpRow(Summary, TopicId));
            InspectorElement.FillDefaultInspector(root, serializedObject, this);
            return root;
        }
    }
}
