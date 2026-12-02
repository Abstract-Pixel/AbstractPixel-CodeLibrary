using System;
using UnityEngine;

namespace AbstractPixel.Core
{
    /// <summary>
    /// A global utility to clear static variables when entering Play Mode,
    /// ensuring stability when Domain Reload is disabled in Unity.
    /// This is especially useful when you need to clear generic static classes
    /// </summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class StaticsResetter
    {
        public static event Action OnResetStatics;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            OnResetStatics?.Invoke();
        }
    }
}
