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
    internal static class SettingsVolume
    {
        // High enough to sit above any Volume a level is likely to have.
        internal const float Priority = 10000f;
        const string ObjectName = "Settings Volume";

        static GameObject volumeObject;
        static VolumeProfile profile;
        static float brightnessOffset;
        static float levelExposure;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            volumeObject = null;
            profile = null;
            brightnessOffset = 0f;
            levelExposure = 0f;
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
            profile.name = ObjectName;
            ColorAdjustments exposure = profile.Add<ColorAdjustments>();
            exposure.postExposure.overrideState = true;
            MotionBlur motionBlur = profile.Add<MotionBlur>();
            // Kept active even when off: an active override of 0 is what turns a level's own blur off.
            motionBlur.active = true;

            volumeObject = new GameObject(ObjectName);
            volumeObject.hideFlags = HideFlags.HideAndDontSave;
            Object.DontDestroyOnLoad(volumeObject);
            Volume volume = volumeObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = Priority;
            volume.sharedProfile = profile;

            SceneManager.sceneLoaded += HandleSceneLoaded;
            SceneManager.sceneUnloaded += HandleSceneUnloaded;
            ReadLoadedScenes();
        }

        internal static void Destroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneUnloaded -= HandleSceneUnloaded;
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
            WriteExposure();
            LocalVolumeOffsets.SetOffset(brightnessOffset);
        }

        static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ReadLoadedScenes();
        }

        static void HandleSceneUnloaded(Scene scene)
        {
            ReadLoadedScenes();
        }

        // The scenes' Volumes are read only when scenes change, so dragging the brightness slider stays cheap.
        static void ReadLoadedScenes()
        {
            Volume[] sceneVolumes = SceneVolumes.FindAll();
            levelExposure = LevelExposure.Resolve(SceneVolumes.GlobalExposureSources(sceneVolumes));
            WriteExposure();
            LocalVolumeOffsets.Rebuild(sceneVolumes, brightnessOffset);
        }

        static void WriteExposure()
        {
            if (profile == null || profile.TryGet(out ColorAdjustments exposure) == false)
            {
                return;
            }
            exposure.postExposure.value = LevelExposure.WithOffset(levelExposure, brightnessOffset);
        }
    }
}
