#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Editor only. Shadow, MSAA, render scale and lighting Settings write into the project's URP assets. In a build
    /// that is fine; in the Editor those writes would outlive Play mode and could be saved into the project.
    /// So the values are recorded when Play starts and put back when Play ends.
    /// </summary>
    // Statics are reset by hand in ResetStatics (RecordWhenPlayStarts here), so Unity must not clear them too.
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class UrpAssetPlayModeGuard
    {
        private static readonly List<UrpAssetSnapshot> snapshots = new List<UrpAssetSnapshot>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void RecordWhenPlayStarts()
        {
            snapshots.Clear();
            foreach (UniversalRenderPipelineAsset asset in AllUrpAssets())
            {
                snapshots.Add(UrpAssetSnapshot.Record(asset));
            }
            EditorApplication.playModeStateChanged -= HandlePlayModeChanged;
            EditorApplication.playModeStateChanged += HandlePlayModeChanged;
        }

        private static void HandlePlayModeChanged(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.EnteredEditMode)
            {
                return;
            }
            EditorApplication.playModeStateChanged -= HandlePlayModeChanged;
            foreach (UrpAssetSnapshot snapshot in snapshots)
            {
                snapshot.Restore();
            }
            snapshots.Clear();
        }

        private static HashSet<UniversalRenderPipelineAsset> AllUrpAssets()
        {
            HashSet<UniversalRenderPipelineAsset> assets = new HashSet<UniversalRenderPipelineAsset>();
            AddIfUrp(assets, GraphicsSettings.defaultRenderPipeline);
            for (int level = 0; level < QualitySettings.count; level++)
            {
                AddIfUrp(assets, QualitySettings.GetRenderPipelineAssetAt(level));
            }
            return assets;
        }

        private static void AddIfUrp(HashSet<UniversalRenderPipelineAsset> assets, RenderPipelineAsset pipelineAsset)
        {
            if (pipelineAsset is UniversalRenderPipelineAsset urpAsset)
            {
                assets.Add(urpAsset);
            }
        }
    }
}
#endif
