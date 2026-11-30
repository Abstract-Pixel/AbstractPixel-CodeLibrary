using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>
    /// The group "Open and close": everything that triggers this state. It is separate from the
    /// input maps group on purpose, so the two jobs are never mixed up.
    /// </summary>
    internal class StateOpenCloseGroup : Foldout
    {
        internal const string GroupTitle = "Open and close";
        internal const string Explanation = "Press this action to open this state, and press it again to close it. "
            + "One action can have several bindings, for example Esc and a gamepad button. "
            + "This is separate from the input maps below, which only switch maps on or off.";

        public StateOpenCloseGroup(SerializedObject _data)
        {
            text = GroupTitle;
            value = false;
            viewDataKey = "gm-state-open-close";
            tooltip = Explanation;
            AddToClassList("si-section");

            Label explanation = new Label(Explanation);
            explanation.AddToClassList("si-inherited");
            Add(explanation);

            PropertyField toggleAction = new PropertyField(_data.FindProperty(nameof(StateSO.ToggleAction)), "Toggle with this action");
            toggleAction.AddToClassList("si-property");
            toggleAction.Bind(_data);
            Add(toggleAction);
        }
    }
}
