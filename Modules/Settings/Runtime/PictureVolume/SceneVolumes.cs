using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AbstractPixel.Settings
{
    /// <summary>Reads the Volumes the loaded scenes were designed with, leaving out the ones Settings made.</summary>
    internal static class SceneVolumes
    {
        internal static Volume[] FindAll()
        {
            // Unity's own list of active Volumes on every layer: no scene search needed.
            return VolumeManager.instance.GetVolumes(~0);
        }

        internal static bool IsMadeBySettings(Volume volume)
        {
            return volume.priority >= SettingsVolume.PRIORITY;
        }

        internal static List<ExposureSource> GlobalExposureSources(Volume[] volumes)
        {
            List<ExposureSource> sources = new List<ExposureSource>();
            foreach (Volume volume in volumes)
            {
                if (volume.isGlobal == false || volume.isActiveAndEnabled == false || IsMadeBySettings(volume))
                {
                    continue;
                }
                bool overridesExposure = TryGetDesignedExposure(volume, out float exposure);
                sources.Add(new ExposureSource(volume.priority, volume.weight, overridesExposure, exposure));
            }
            return sources;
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
