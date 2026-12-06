using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// A local Volume (a tunnel, a cave) sets its own exposure. The global Settings Volume would hide it, so each such
    /// Volume gets a twin on the same object: same shape, blend distance and weight, above the Settings Volume, holding
    /// the local exposure plus the Brightness Offset. The twins are made at runtime and go away with their scene.
    /// </summary>
    // Statics are reset by hand in ResetStatics, so Unity must not clear them too.
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class LocalVolumeOffsets
    {
        private static readonly List<Volume> twins = new List<Volume>();
        private static readonly List<Volume> localVolumes = new List<Volume>();
        private static readonly List<VolumeProfile> twinProfiles = new List<VolumeProfile>();
        private static readonly List<float> designedExposures = new List<float>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            twins.Clear();
            localVolumes.Clear();
            twinProfiles.Clear();
            designedExposures.Clear();
        }

        internal static void Rebuild(List<Volume> sceneVolumes, float brightnessOffset)
        {
            RemoveAll();
            foreach (Volume volume in sceneVolumes)
            {
                // Switched-off Volumes get a twin too; FollowLocalVolumes turns it on when the Volume turns on.
                if (volume.isGlobal || SceneVolumes.IsMadeBySettings(volume))
                {
                    continue;
                }
                if (SceneVolumes.TryGetDesignedExposure(volume, out float localExposure))
                {
                    AddTwin(volume, localExposure);
                }
            }
            SetOffset(brightnessOffset);
        }

        internal static void SetOffset(float brightnessOffset)
        {
            for (int index = 0; index < twinProfiles.Count; index++)
            {
                if (twinProfiles[index] != null && twinProfiles[index].TryGet(out ColorAdjustments exposure))
                {
                    exposure.postExposure.value = LevelExposure.WithOffset(designedExposures[index], brightnessOffset);
                }
            }
        }

        // A game may switch a local Volume off or fade it while playing; its twin must do the same.
        internal static void FollowLocalVolumes()
        {
            for (int index = 0; index < twins.Count; index++)
            {
                Volume twin = twins[index];
                Volume localVolume = localVolumes[index];
                if (twin == null || localVolume == null)
                {
                    continue;
                }
                twin.enabled = localVolume.isActiveAndEnabled;
                twin.weight = localVolume.weight;
            }
        }

        internal static void RemoveAll()
        {
            foreach (Volume twin in twins)
            {
                if (twin != null)
                {
                    DestroyObject(twin);
                }
            }
            foreach (VolumeProfile twinProfile in twinProfiles)
            {
                if (twinProfile != null)
                {
                    DestroyObject(twinProfile);
                }
            }
            twins.Clear();
            localVolumes.Clear();
            twinProfiles.Clear();
            designedExposures.Clear();
        }

        // Destroy is refused outside Play mode (the Settings tests run there), where only DestroyImmediate works.
        private static void DestroyObject(Object target)
        {
            if (Application.isPlaying)
            {
                Object.Destroy(target);
                return;
            }

            Object.DestroyImmediate(target);
        }

        private static void AddTwin(Volume localVolume, float designedExposure)
        {
            VolumeProfile twinProfile = ScriptableObject.CreateInstance<VolumeProfile>();
            twinProfile.name = localVolume.name + " (Settings brightness)";
            ColorAdjustments exposure = twinProfile.Add<ColorAdjustments>();
            exposure.postExposure.overrideState = true;

            Volume twin = localVolume.gameObject.AddComponent<Volume>();
            twin.isGlobal = false;
            twin.blendDistance = localVolume.blendDistance;
            twin.weight = localVolume.weight;
            // Keeps the local Volumes' order among themselves while all sit above the Settings Volume.
            twin.priority = SettingsVolume.PRIORITY + 1f + Mathf.Max(0f, localVolume.priority);
            twin.sharedProfile = twinProfile;

            twins.Add(twin);
            localVolumes.Add(localVolume);
            twinProfiles.Add(twinProfile);
            designedExposures.Add(designedExposure);
        }
    }
}
