using System;
using UnityEngine;

namespace AbstractPixel.GhostSystem
{
    /// <summary>
    /// The static bridge that allows game logic to request ghost data 
    /// without knowing anything about the GhostRecorder component.
    /// </summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class GhostActions
    {
        // Func returns the recorded GhostProfile. 
        public static Func<GhostProfile> RequestFinalGhostProfile = delegate { return null; };


        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetEvents()
        {
            GhostActions.RequestFinalGhostProfile = delegate { return null; };
        }
    }
}