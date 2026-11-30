using System;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>
    /// The group "Open and close": everything that triggers this state. Two lists, "Toggle with these actions" (open and close) and
    /// "Leave with" (close only). It is separate from the input maps group on purpose, so the two jobs are never mixed up.
    /// </summary>
    internal class StateOpenCloseGroup : Foldout
    {
        internal const string GroupTitle = "Open and close";
        internal const string ShortLine = "Which inputs open this state and which close it.";
        internal const string Explanation = "A Toggle action opens this state, and pressing it again closes it while this state is on top. "
            + "A Leave with action only closes it, never opens it (for example Back). "
            + "One action can have several bindings, for example Esc and a gamepad button. "
            + "This is separate from the input maps below, which only switch maps on or off.";

        private readonly StateActionRowsList toggles;
        private readonly StateActionRowsList leaves;

        public StateOpenCloseGroup(SerializedObject _data, Action _changed)
        {
            text = GroupTitle;
            value = false;
            viewDataKey = "gm-state-open-close";
            tooltip = Explanation;
            AddToClassList("si-section");

            Label shortLine = new Label(ShortLine);
            shortLine.AddToClassList("si-inherited");
            Add(shortLine);
            Add(new ClosableHelpBox("gm-help-open-close", Explanation));

            MoveOldAction((StateSO)_data.targetObject);
            _data.Update();
            toggles = new StateActionRowsList(_data, nameof(StateSO.ToggleActions), "Toggle with these actions",
                "No toggle action, so no key opens this state. Click Add action and pick an input action, for example Pause.", _changed);
            leaves = new StateActionRowsList(_data, nameof(StateSO.LeaveActions), "Leave with",
                "No leave action. Click Add action to close this state with a button that never opens it, for example Back.", _changed);
            Add(toggles);
            Add(leaves);
        }

        /// <summary>Rebuilds the rows when their number changed, for example after Undo.</summary>
        public void Refresh()
        {
            toggles.Refresh();
            leaves.Refresh();
        }

        /// <summary>
        /// A state saved before the list has one old action. It moves into the list (Undo brings it back) so the developer sees it
        /// and can add more. Returns whether it moved.
        /// </summary>
        internal static bool MoveOldAction(StateSO _state)
        {
            if (_state.ToggleAction == null)
            {
                return false;
            }
            Undo.RecordObject(_state, "Move toggle action into the list");
            if (!_state.ToggleActions.Contains(_state.ToggleAction))
            {
                _state.ToggleActions.Add(_state.ToggleAction);
            }
            _state.ToggleAction = null;
            EditorUtility.SetDirty(_state);
            return true;
        }
    }
}
