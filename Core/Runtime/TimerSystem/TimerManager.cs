using System.Collections.Generic;

namespace AbstractPixel.Core
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public class TimerManager
    {
        static readonly HashSet<Timer> timersSet = new();

        // Timers are ticked from this copy, so a tick may start or stop timers (a finished timer starting the next one is common)
        // without breaking the loop. It is reused every frame, so ticking allocates nothing.
        static readonly List<Timer> timersToTick = new();

        // Domain reload may be off, so a new Play session must not see the last one. Old timers would keep ticking.
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            timersSet.Clear();
            timersToTick.Clear();
        }

        public static void RegisterTimer(Timer timer)
        {
            timersSet.Add(timer);
        }
        public static void UnregisterTimer(Timer timer)
        {
            timersSet.Remove(timer);
        }

        public static void UpdateTimers()
        {
            timersToTick.Clear();
            timersToTick.AddRange(timersSet);
            foreach (Timer timer in timersToTick)
            {
                // A timer stopped by an earlier tick this frame doesn't tick again. One started this frame first ticks next frame.
                bool stillRegistered = timersSet.Contains(timer);
                if (stillRegistered == false)
                {
                    continue;
                }

                timer.Tick();
            }

            timersToTick.Clear();
        }

        public static void ClearTimers()
        {
            timersSet.Clear();
            timersToTick.Clear();
        }

    }
}
