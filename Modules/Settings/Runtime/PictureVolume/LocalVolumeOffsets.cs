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
    internal static class LocalVolumeOffsets
    {
        static readonly List<Volume> twins = new List<Volume>();
        static readonly List<VolumeProfile> twinProfiles = new List<VolumeProfile>();
        static readonly List<float> designedExposures = new List<float>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            twins.Clear();
            twinProfiles.Clear();
            designedExposures.Clear();
        }

        internal static void Rebuild(Volume[] sceneVolumes, float brightnessOffset)
        {
            RemoveAll();
            foreach (Volume volume in sceneVolumes)
            {
                if (volume.isGlobal || volume.enabled == false || SceneVolumes.IsMadeBySettings(volume))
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

        internal static void RemoveAll()
        {
            foreach (Volume twin in twins)
            {
                if (twin != null)
                {
                    Object.Destroy(twin);
                }
            }
            foreach (VolumeProfile twinProfile in twinProfiles)
            {
                if (twinProfile != null)
                {
                    Object.Destroy(twinProfile);
                }
            }
            twins.Clear();
            twinProfiles.Clear();
            designedExposures.Clear();
        }

        static void AddTwin(Volume localVolume, float designedExposure)
        {
            VolumeProfile twinProfile = ScriptableObject.CreateInstance<VolumeProfile>();
            twinProfile.name = localVolume.name + " (Settings brightness)";
            ColorAdjustments exposure = twinProfile.Add<ColorAdjustments>();
            exposure.postExposure.overrideState = true;

            Volume twin = localVolume.gameObject.AddComponent<Volume>();
            twin.hideFlags = HideFlags.DontSave;
            twin.isGlobal = false;
            twin.blendDistance = localVolume.blendDistance;
            twin.weight = localVolume.weight;
            // Keeps the local Volumes' order among themselves while all sit above the Settings Volume.
            twin.priority = SettingsVolume.Priority + 1f + Mathf.Max(0f, localVolume.priority);
            twin.sharedProfile = twinProfile;

            twins.Add(twin);
            twinProfiles.Add(twinProfile);
            designedExposures.Add(designedExposure);
        }
    }
}
