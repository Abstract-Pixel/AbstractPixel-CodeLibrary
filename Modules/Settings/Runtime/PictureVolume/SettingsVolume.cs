using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// The one hidden global Volume that Picture Settings write into. The Settings Manager creates it when Play starts;
    /// it lives across scenes and has the highest priority, so its overrides win in every level.
    /// Scenes need no setup and their profile assets are never changed.
    /// </summary>
    // Statics are reset by hand in ResetStatics, so Unity must not clear them too.
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class SettingsVolume
    {
        // High enough to sit above any Volume a level is likely to have.
        internal const float PRIORITY = 10000f;
        private const string OBJECT_NAME = "Settings Volume";

        private static GameObject volumeObject;
        private static VolumeProfile profile;
        private static float brightnessOffset;
        // Read on scene changes. The per-frame read walks this list and the sources list again: no garbage.
        private static readonly List<Volume> sceneVolumes = new List<Volume>();
        private static readonly List<ExposureSource> exposureSources = new List<ExposureSource>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            volumeObject = null;
            profile = null;
            brightnessOffset = 0f;
            sceneVolumes.Clear();
            exposureSources.Clear();
        }

        /// <summary>The Settings Volume's Motion Blur, or null when there is no Settings Volume (outside Play mode).</summary>
        internal static MotionBlur MotionBlur
        {
            get
            {
                if (profile == null)
                {
                    return null;
                }
                profile.TryGet(out MotionBlur motionBlur);
                return motionBlur;
            }
        }

        internal static void Create()
        {
            // Outside Play mode a new object would land in the open scene and be saved with it.
            if (Application.isPlaying == false || volumeObject != null)
            {
                return;
            }

            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = OBJECT_NAME;
            ColorAdjustments exposure = profile.Add<ColorAdjustments>();
            exposure.postExposure.overrideState = true;
            MotionBlur motionBlur = profile.Add<MotionBlur>();
            // Kept active even when off: an active override of 0 is what turns a level's own blur off.
            motionBlur.active = true;

            volumeObject = new GameObject(OBJECT_NAME);
            // Hidden but not DontSave: Unity must still remove it when Play mode ends.
            volumeObject.hideFlags = HideFlags.HideInHierarchy | HideFlags.HideInInspector;
            Object.DontDestroyOnLoad(volumeObject);
            Volume volume = volumeObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = PRIORITY;
            volume.sharedProfile = profile;

            SceneManager.sceneLoaded += HandleSceneLoaded;
            SceneManager.sceneUnloaded += HandleSceneUnloaded;
            RenderPipelineManager.beginContextRendering += HandleBeforeRendering;
            ReadLocalVolumes();
        }

        internal static void Destroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneUnloaded -= HandleSceneUnloaded;
            RenderPipelineManager.beginContextRendering -= HandleBeforeRendering;
            LocalVolumeOffsets.RemoveAll();
            if (volumeObject != null)
            {
                Object.Destroy(volumeObject);
            }
            if (profile != null)
            {
                Object.Destroy(profile);
            }
            volumeObject = null;
            profile = null;
        }

        internal static void SetBrightnessOffset(float offset)
        {
            brightnessOffset = offset;
            LocalVolumeOffsets.SetOffset(brightnessOffset);
        }

        private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ReadLocalVolumes();
        }

        private static void HandleSceneUnloaded(Scene scene)
        {
            ReadLocalVolumes();
        }

        private static void ReadLocalVolumes()
        {
            sceneVolumes.Clear();
            sceneVolumes.AddRange(SceneVolumes.FindAll());
            LocalVolumeOffsets.Rebuild(sceneVolumes, brightnessOffset);
        }

        // Read every frame, not once per scene: games fade Volumes in and out while playing (a death or win screen),
        // and the player must still see those exposure changes under the Brightness Offset.
        private static void HandleBeforeRendering(ScriptableRenderContext context, List<Camera> cameras)
        {
            if (profile == null || profile.TryGet(out ColorAdjustments exposure) == false)
            {
                return;
            }
            SceneVolumes.FillGlobalExposureSources(sceneVolumes, exposureSources);
            float levelExposure = LevelExposure.Resolve(exposureSources);
            exposure.postExposure.value = LevelExposure.WithOffset(levelExposure, brightnessOffset);
            LocalVolumeOffsets.FollowLocalVolumes();
        }
    }
}
