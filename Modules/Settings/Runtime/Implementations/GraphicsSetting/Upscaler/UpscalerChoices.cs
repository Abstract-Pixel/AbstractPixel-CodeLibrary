using System;
using System.Collections.Generic;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// The upscalers the player may pick on this machine, by URP id, with their menu names. Off is always first.
    /// </summary>
    internal sealed class UpscalerChoices
    {
        internal const string OFF_ID = "off";
        private const string STP_ID = "unity.stp";

        // Every upscaler the Setting knows, in menu order. Unity's other ids (auto, bilinear, point) are not a choice.
        private static readonly string[] KNOWN_IDS = { "amd.fsr1", "unity.stp", "amd.fsr2", "amd.fsr3", "amd.fsr4", "nvidia.dlss4", "apple.metalfx-spatial", "apple.metalfx-temporal" };
        private static readonly string[] KNOWN_NAMES = { "FSR 1", "STP", "FSR 2", "FSR 3", "FSR 4", "DLSS 4", "MetalFX Spatial", "MetalFX Temporal" };

        // Temporal upscalers reuse past frames, so URP needs MSAA off while they run.
        private static readonly string[] TEMPORAL_IDS = { "unity.stp", "amd.fsr2", "amd.fsr3", "amd.fsr4", "nvidia.dlss4", "apple.metalfx-temporal" };

        private UpscalerChoices(string[] ids, string[] displayNames)
        {
            Ids = ids;
            DisplayNames = displayNames;
        }

        internal string[] Ids { get; }

        internal string[] DisplayNames { get; }

        /// <summary>Unity 6.3 to 6.6: the three filters the URP asset's Upscaling Filter offers.</summary>
        internal static UpscalerChoices ForOldUnity(bool stpCanRun)
        {
            return FromRegistered(new[] { "amd.fsr1", "unity.stp" }, stpCanRun);
        }

        /// <summary>
        /// Unity 6.7 and later: only the upscalers URP registered, which needs their packages installed.
        /// <paramref name="stpCanRun"/> is false in a build that has no STP shaders: Unity strips them when no URP
        /// asset in the build picks STP, and STP then throws every frame.
        /// </summary>
        internal static UpscalerChoices FromRegistered(IEnumerable<string> registeredIds, bool stpCanRun)
        {
            HashSet<string> registered = new HashSet<string>(registeredIds);
            List<string> ids = new List<string> { OFF_ID };
            List<string> names = new List<string> { "Off" };

            for (int i = 0; i < KNOWN_IDS.Length; i++)
            {
                bool strippedStp = KNOWN_IDS[i] == STP_ID && stpCanRun == false;
                if (registered.Contains(KNOWN_IDS[i]) && strippedStp == false)
                {
                    ids.Add(KNOWN_IDS[i]);
                    names.Add(KNOWN_NAMES[i]);
                }
            }

            return new UpscalerChoices(ids.ToArray(), names.ToArray());
        }

        /// <summary>The list position of an id, or -1 when this machine cannot use it.</summary>
        internal int PositionOf(string upscalerId)
        {
            return Array.IndexOf(Ids, upscalerId);
        }

        internal static bool IsTemporal(string upscalerId)
        {
            return Array.IndexOf(TEMPORAL_IDS, upscalerId) >= 0;
        }
    }
}
