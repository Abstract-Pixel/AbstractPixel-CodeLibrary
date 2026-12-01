using UnityEngine;

namespace AbstractPixel.GameManagement
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    /// <summary>
    /// Remembers which key press a Back requester already used, so one press goes back one step only. Without it,
    /// Settings closing would hand the same press to Pause's own Back or to a Pause toggle on the same key.
    /// </summary>
    internal static class BackPressLedger
    {
        private const double NoPress = -1d;

        private static double lastHandledPressTime = NoPress;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ResetForNewPlaySession()
        {
            lastHandledPressTime = NoPress;
        }

        public static void RecordHandled(double _pressTime)
        {
            lastHandledPressTime = _pressTime;
        }

        public static bool WasHandled(double _pressTime)
        {
            return _pressTime == lastHandledPressTime;
        }
    }
}
