using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    /// <summary>Tells which input action references in a state can be used, and warns once per state when none can.</summary>
    internal static class InputReferenceCheck
    {
        private static readonly HashSet<StateSO> warnedStates = new HashSet<StateSO>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetWarnings()
        {
            warnedStates.Clear();
        }

        /// <summary>A reference counts only when it still points at an action that belongs to a map.</summary>
        public static bool IsUsable(InputActionReference _reference)
        {
            return _reference != null && _reference.action != null && _reference.action.actionMap != null;
        }

        /// <summary>One warning per state, so a request that repeats does not flood the console.</summary>
        public static void WarnOnce(StateSO _state)
        {
            if (!warnedStates.Add(_state))
            {
                return;
            }
            string stateName = _state != null ? _state.name : "a state";
            Debug.LogWarning("[Game management] " + stateName + " lists input actions, but none of them can be used (empty slot or deleted action). "
                + "Input maps stay as they were. Open the state list page in Project Settings and press the fix on the Problems row, or assign the actions again.", _state);
        }
    }
}
