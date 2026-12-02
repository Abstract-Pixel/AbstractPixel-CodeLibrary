using AbstractPixel.Core;
using System;
using UnityEngine;

namespace AbstractPixel.SceneManagement
{
    /// <summary>The scene messages: what a scene change tells listeners, and when.</summary>
    /// <remarks>
    /// - Only the scene system raises them; the Raise methods and ResetStatics are internal.
    /// - Subscribe in OnEnable and unsubscribe in OnDisable.
    /// </remarks>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class SceneEventBus
    {
        /// <summary>Raised once when a change is done: every scene of the new group is open and it is the active group.</summary>
        public static event Action<SceneGroup> OnNewSceneGroupTransitionTo = delegate { };
        /// <summary>Raised when the loader activated a main scene and made it Unity's active scene.</summary>
        public static event Action<SceneReference> OnMainSceneLoaded = delegate { };
        /// <summary>Raised when a preload finished.</summary>
        public static event Action<SceneGroup> OnSceneGroupPreloaded= delegate { };
        /// <summary>Raised with the group that closed, during a change, Retry or a switch to a preloaded group.</summary>
        public static event Action<SceneGroup> OnSceneGroupUnloaded = delegate { };
        /// <summary>Raised on a change to the preloaded group, after OnNewSceneGroupTransitionTo.</summary>
        public static event Action<SceneGroup> OnPreloadedSceneGroupActivated= delegate { };

        /// <summary>Raised once per session, right after start-up's <see cref="OnNewSceneGroupTransitionTo"/>, when every scene of the first scene group has loaded.</summary>
        public static event Action<SceneGroup> OnGameStarted = delegate { };

        /// <summary>Raised once when a scene change fails: a scene of the group did not load.</summary>
        /// <remarks>
        /// - Passes the group asked for and the scene that failed.
        /// - No "new level" is raised for it; the scene system then goes to the fallback scene group.
        /// </remarks>
        public static event Action<SceneGroup, SceneReference> OnSceneChangeFailed = delegate { };

        /// <summary>Raised once, when the launch scene hands over to the start scene group (SceneActions.ReleaseLaunchScene).</summary>
        public static event Action OnLaunchSceneReleased = delegate { };


        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ResetStatics()
        {
            OnNewSceneGroupTransitionTo = delegate { };
            OnSceneGroupPreloaded = delegate { };
            OnSceneGroupUnloaded = delegate { };
            OnPreloadedSceneGroupActivated = delegate { };
            OnMainSceneLoaded = delegate { };
            OnGameStarted = delegate { };
            OnLaunchSceneReleased = delegate { };
            OnSceneChangeFailed = delegate { };
        }

        internal static void RaiseOnSceneGroupUnloaded(SceneGroup newSceneGroup)
        {
            SafeInvoke.Each(OnSceneGroupUnloaded, newSceneGroup);
        }

        internal static void RaiseOnPreloadedSceneGroupActivated(SceneGroup newSceneGroup)
        {
            SafeInvoke.Each(OnPreloadedSceneGroupActivated, newSceneGroup);
        }

        internal static void RaiseOnSceneGroupPreloaded(SceneGroup newSceneGroup)
        {
            SafeInvoke.Each(OnSceneGroupPreloaded, newSceneGroup);
        }

        internal static void RaiseOnNewSceneTransitionedTo(SceneGroup newSceneGroup)
        {
            SafeInvoke.Each(OnNewSceneGroupTransitionTo, newSceneGroup);
        }

        internal static void RaiseOnGameStarted(SceneGroup _startedGroup)
        {
            SafeInvoke.Each(OnGameStarted, _startedGroup);
        }

        internal static void RaiseOnLaunchSceneReleased()
        {
            SafeInvoke.Each(OnLaunchSceneReleased);
        }

        internal static void RaiseOnSceneChangeFailed(SceneGroup _group, SceneReference _failedScene)
        {
            SafeInvoke.Each(OnSceneChangeFailed, _group, _failedScene);
        }

        internal static void RaiseOnMainSceneLoaded(SceneReference mainScene)
        {
            SafeInvoke.Each(OnMainSceneLoaded, mainScene);
        }

    }
}
