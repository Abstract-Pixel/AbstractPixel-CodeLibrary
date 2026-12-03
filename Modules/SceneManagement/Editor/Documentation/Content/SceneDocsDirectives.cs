using AbstractPixel.EditorModules.Documentation;
using System.Collections.Generic;

namespace AbstractPixel.SceneManagement.Documentation
{
    /// <summary>The directive names the scene documentation knows. Any other name is reported where it is written.</summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class SceneDocsDirectives
    {
        /// <summary>The engine's core names, and the ones only the scene documentation draws.</summary>
        public static readonly HashSet<string> Known = new HashSet<string>(DocsCoreDirectives.Names)
        {
            "timeline", "your-project", "code-map", "diagram", "scene-status-demo", "scene-change-steps"
        };

        /// <summary>The action kinds an action directive may name.</summary>
        public static readonly HashSet<string> ActionKinds = new HashSet<string>
        {
            "open-sample", "select", "ping", "select-in-scene", "open-settings", "open-preferences", "open-picker", "play", "stop", "highlight"
        };

        /// <summary>The messages a done-when may name: scene messages, or "screen:" and a screen state.</summary>
        public static readonly HashSet<string> Messages = new HashSet<string>
        {
            "OnNewSceneGroupTransitionTo", "OnMainSceneLoaded", "OnSceneGroupPreloaded", "OnSceneGroupUnloaded",
            "OnPreloadedSceneGroupActivated", "OnGameStarted", "OnSceneChangeFailed", "OnLaunchSceneReleased",
            "screen:Visible", "screen:Hiding", "screen:Hidden", "screen:Showing"
        };
    }
}
