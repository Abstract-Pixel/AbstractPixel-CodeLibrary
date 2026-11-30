using System;
using AbstractPixel.Core.Editor.UI;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>
    /// The group "Open and close": everything that triggers this state. Two lists, "Toggle input actions" (open and close) and
    /// "Leave State input actions" (close only). It is separate from the input maps group on purpose, so the two jobs are never mixed up.
    /// </summary>
    internal class StateOpenCloseGroup : Foldout
    {
        internal const string GroupTitle = "Open and close";
        internal const string ShortLine = "Which inputs open this state and which close it.";
        internal const string ToggleHelp = "Pressing one of these opens this state. Pressing it again closes it, but only while this state is on top. "
            + "One action can have several bindings, for example Esc and a gamepad button.";
        internal const string LeaveHelp = "Pressing one of these closes this state and never opens it, for example Back. "
            + "Use it for a second button that should only close.";
        internal const string Explanation = "Toggle input actions open and close this state. Leave State input actions only close it. "
            + "This is separate from the input maps below, which only switch maps on or off.";

        private readonly StateActionRowsList toggles;
        private readonly StateActionRowsList leaves;
        private readonly SerializedObject data;
        private readonly Action changed;
        private readonly VisualElement hints = new VisualElement();

        public StateOpenCloseGroup(SerializedObject _data, Action _changed)
        {
            data = _data;
            changed = _changed;
            text = GroupTitle;
            value = false;
            viewDataKey = "gm-state-open-close";
            tooltip = Explanation;
            AddToClassList("si-section");

            Label shortLine = new Label(ShortLine);
            shortLine.AddToClassList("si-inherited");
            Add(shortLine);

            MoveOldAction((StateSO)_data.targetObject);
            _data.Update();
            toggles = new StateActionRowsList(_data, nameof(StateSO.ToggleActions), "Toggle input actions",
                "No toggle action, so no key opens this state. Click + and pick an input action, for example Pause.", _changed);
            leaves = new StateActionRowsList(_data, nameof(StateSO.LeaveActions), "Leave State input actions",
                "No leave action. Click + to close this state with a button that never opens it, for example Back.", _changed);
            Add(new ClosableHelpBox("gm-help-open-close-toggle", ToggleHelp));
            Add(toggles);
            Add(new ClosableHelpBox("gm-help-open-close-leave", LeaveHelp));
            Add(leaves);
            Add(hints);
            ShowHints();
            this.TrackSerializedObjectValue(_data, _change => ShowHints());
        }

        /// <summary>Rebuilds the rows when their number changed, for example after Undo.</summary>
        public void Refresh()
        {
            toggles.Refresh();
            leaves.Refresh();
            ShowHints();
        }

        // A Problems-style hint under the lists: one box per duplicate, and one button that removes the extra rows (Undo brings them back).
        private void ShowHints()
        {
            data.Update();
            hints.Clear();
            StateSO state = (StateSO)data.targetObject;
            foreach (string message in StateOpenCloseDuplicates.Find(state))
            {
                HelpBox box = EditorUI.HelpBoxWithButton(message, HelpBoxMessageType.Warning, "Remove duplicate", "Removes the extra row. Undo brings it back.", () =>
                {
                    StateOpenCloseDuplicates.Fix(state);
                    data.Update();
                    toggles.Refresh();
                    leaves.Refresh();
                    ShowHints();
                    changed();
                });
                box.AddToClassList("si-duplicate-hint");
                box.AddToClassList("gm-problem");
                hints.Add(box);
            }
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
