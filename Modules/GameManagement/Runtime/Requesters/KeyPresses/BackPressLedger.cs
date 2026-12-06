using AbstractPixel.Core;
using UnityEngine;

namespace AbstractPixel.GameManagement
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    /// <summary>
    /// Remembers which key press a Back requester already used, so one press goes back one step only. Without it,
    /// Settings closing would hand the same press to Pause's own Back or to a Pause toggle on the same key.
    /// A press that closes an open dropdown list counts as used too: it belongs to the list.
    /// </summary>
    internal static class BackPressLedger
    {
        private const double NO_PRESS = -1d;

        private static double lastHandledPressTime = NO_PRESS;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ResetForNewPlaySession()
        {
            lastHandledPressTime = NO_PRESS;
        }

        public static void RecordHandled(double _pressTime)
        {
            lastHandledPressTime = _pressTime;
        }

        public static bool WasHandled(double _pressTime)
        {
            return _pressTime == lastHandledPressTime || OpenDropdownCheck.IsListOpen();
        }
    }
}
