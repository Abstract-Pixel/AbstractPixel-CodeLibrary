using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement
{
    /// <summary>Reads the input actions a state listens to: the ones that toggle it and the ones that only close it.</summary>
    internal static class StateInputActions
    {
        /// <summary>The "Toggle with these actions" list, then the old single action of a state saved before the list existed.</summary>
        public static List<InputActionReference> TogglesOf(StateSO _state)
        {
            List<InputActionReference> toggles = new List<InputActionReference>();
            if (_state == null)
            {
                return toggles;
            }
            toggles.AddRange(_state.ToggleActions);
            if (_state.ToggleAction != null && !toggles.Contains(_state.ToggleAction))
            {
                toggles.Add(_state.ToggleAction);
            }
            return toggles;
        }

        public static List<InputActionReference> LeavesOf(StateSO _state)
        {
            List<InputActionReference> leaves = new List<InputActionReference>();
            if (_state != null)
            {
                leaves.AddRange(_state.LeaveActions);
            }
            return leaves;
        }
    }
}
