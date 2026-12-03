using System.Collections.Generic;
using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Works out the Post Exposure a level was designed with, the way Unity blends global Volumes:
    /// lowest priority first, each one moving the value towards its own by its weight.
    /// </summary>
    internal static class LevelExposure
    {
        // Post Exposure's own default when no Volume overrides it.
        private const float NO_EXPOSURE = 0f;

        internal static float Resolve(IReadOnlyList<ExposureSource> globalVolumes)
        {
            List<ExposureSource> byPriority = new List<ExposureSource>(globalVolumes);
            byPriority.Sort((first, second) => first.Priority.CompareTo(second.Priority));

            float exposure = NO_EXPOSURE;
            foreach (ExposureSource volume in byPriority)
            {
                if (volume.OverridesExposure == false)
                {
                    continue;
                }
                float weight = Mathf.Clamp01(volume.Weight);
                exposure = Mathf.Lerp(exposure, volume.Exposure, weight);
            }
            return exposure;
        }

        internal static float WithOffset(float levelExposure, float brightnessOffset)
        {
            return levelExposure + brightnessOffset;
        }
    }
}
