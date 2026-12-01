using System.Collections.Generic;
using UnityEngine;

namespace AbstractPixel.GameManagement
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    /// <summary>
    /// Remembers which key press already toggled a state. An Input Toggle Requester and the state's own "Toggle input actions" and "Leave State input actions"
    /// can sit on the same key: whichever runs first takes the press, so one press sends one request.
    /// </summary>
    internal static class StateTogglePressLedger
    {
        private static readonly Dictionary<StateSO, double> lastPressByState = new Dictionary<StateSO, double>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ResetForNewPlaySession()
        {
            lastPressByState.Clear();
        }

        /// <summary>True the first time this press is claimed for this state, false for every later claim of the same press.</summary>
        public static bool TryClaim(StateSO _state, double _pressTime)
        {
            if (_state == null)
            {
                return true;
            }
            if (lastPressByState.TryGetValue(_state, out double lastTime) && lastTime == _pressTime)
            {
                return false;
            }
            lastPressByState[_state] = _pressTime;
            return true;
        }
    }
}
