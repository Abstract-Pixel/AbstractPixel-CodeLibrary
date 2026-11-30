using System.Linq;
using AbstractPixel.GameManagement.Debugging;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Takes the debugger's UI assets out of Preloaded Assets when no build is running.</summary>
    /// <remarks>
    /// Unity runs the build's post step only after a build that worked. A failed or cancelled build would leave the assets in
    /// Preloaded Assets, so the Project Settings file would stay changed. Three things clean up: the post step, a watcher that
    /// runs the moment the build is over (whatever its result), and the Editor's next load (a build run from the command line
    /// can end before the watcher gets a turn).
    /// </remarks>
    [InitializeOnLoad]
    internal static class DebuggerPreloadCleanup
    {
        static DebuggerPreloadCleanup()
        {
            RemoveLeftovers();
        }

        public static Object[] WithoutDebuggerAssets(Object[] _preloaded)
        {
            return _preloaded.Where(_item => !(_item is DebuggerOverlayAssets)).ToArray();
        }

        public static void RemoveLeftovers()
        {
            if (BuildPipeline.isBuildingPlayer)
            {
                return;
            }

            Object[] preloaded = PlayerSettings.GetPreloadedAssets();
            Object[] kept = WithoutDebuggerAssets(preloaded);
            if (kept.Length != preloaded.Length)
            {
                PlayerSettings.SetPreloadedAssets(kept);
            }
        }

        /// <summary>Called by the build's pre step: cleans up as soon as the build is over, whatever its result.</summary>
        public static void CleanWhenBuildEnds()
        {
            EditorApplication.update -= CleanIfBuildIsOver;
            EditorApplication.update += CleanIfBuildIsOver;
        }

        private static void CleanIfBuildIsOver()
        {
            if (BuildPipeline.isBuildingPlayer)
            {
                return;
            }
            EditorApplication.update -= CleanIfBuildIsOver;
            RemoveLeftovers();
        }
    }
}
