using System;
using System.Collections.Generic;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Picks the best upscaler for the graphics card. Each card maker's own upscaler runs best on its cards; STP and
    /// FSR 1 run on any card. Used for the first-start default and whenever a Graphics Preset is applied.
    /// </summary>
    internal static class UpscalerForCard
    {
        private const int NVIDIA_VENDOR_ID = 0x10DE;
        private const int AMD_VENDOR_ID = 0x1002;

        // Each list is tried in order; the first id this machine can run wins.
        private static readonly string[] NVIDIA_ORDER = { "nvidia.dlss4", "amd.fsr1", "unity.stp" };
        private static readonly string[] AMD_ORDER = { "amd.fsr4", "amd.fsr3", "amd.fsr2", "amd.fsr1", "unity.stp" };
        private static readonly string[] OTHER_ORDER = { "unity.stp", "amd.fsr1" };

        /// <summary>The upscaler id to use, from the ids this machine offers, or Off when none of them can run.</summary>
        internal static string Pick(int graphicsVendorId, IReadOnlyList<string> offeredIds)
        {
            foreach (string upscalerId in OrderFor(graphicsVendorId))
            {
                if (Contains(offeredIds, upscalerId))
                {
                    return upscalerId;
                }
            }
            return UpscalerChoices.OFF_ID;
        }

        private static string[] OrderFor(int graphicsVendorId)
        {
            if (graphicsVendorId == NVIDIA_VENDOR_ID)
            {
                return NVIDIA_ORDER;
            }
            if (graphicsVendorId == AMD_VENDOR_ID)
            {
                return AMD_ORDER;
            }
            return OTHER_ORDER;
        }

        private static bool Contains(IReadOnlyList<string> offeredIds, string upscalerId)
        {
            for (int i = 0; i < offeredIds.Count; i++)
            {
                if (string.Equals(offeredIds[i], upscalerId, StringComparison.Ordinal))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
