using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AbstractPixel.Settings
{
    /// <summary>Reads the Volumes the loaded scenes were designed with, leaving out the ones Settings made.</summary>
    internal static class SceneVolumes
    {
        /// <summary>
        /// Every Volume in the loaded scenes, switched off ones too: a tunnel Volume that a trigger turns on later
        /// still needs its twin. Searching allocates, so call it on scene changes only, never every frame.
        /// </summary>
        internal static List<Volume> FindAll()
        {
            return LoadedSceneObjects.CollectAll<Volume>();
        }

        internal static bool IsMadeBySettings(Volume volume)
        {
            return volume.priority >= SettingsVolume.PRIORITY;
        }

        /// <summary>Refills <paramref name="sources"/> (cleared first) so the per-frame read makes no garbage.</summary>
        internal static void FillGlobalExposureSources(List<Volume> volumes, List<ExposureSource> sources)
        {
            sources.Clear();
            foreach (Volume volume in volumes)
            {
                // The list was read on a scene change, so a Volume may have been destroyed since.
                if (volume == null || volume.isGlobal == false || volume.isActiveAndEnabled == false || IsMadeBySettings(volume))
                {
                    continue;
                }
                bool overridesExposure = TryGetDesignedExposure(volume, out float exposure);
                sources.Add(new ExposureSource(volume.priority, volume.weight, overridesExposure, exposure));
            }
        }

        /// <summary>Reads the shared profile, never Volume.profile: that would clone the level's profile.</summary>
        internal static bool TryGetDesignedExposure(Volume volume, out float exposure)
        {
            exposure = 0f;
            if (volume.sharedProfile == null || volume.sharedProfile.TryGet(out ColorAdjustments adjustments) == false)
            {
                return false;
            }
            if (adjustments.active == false || adjustments.postExposure.overrideState == false)
            {
                return false;
            }
            exposure = adjustments.postExposure.value;
            return true;
        }
    }
}
