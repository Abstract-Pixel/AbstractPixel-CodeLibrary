using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Talks to URP for the Upscaler Setting. Unity 6.7 added a list of registered upscalers that packages (DLSS,
    /// FSR 2 to 4) add to, and made the URP asset's Upscaling Filter obsolete; older versions only have that filter.
    /// URP 17.7 on Unity 6.7 (seen in 6000.7.0b4) has that list only when Unity defines ENABLE_UPSCALER_FRAMEWORK;
    /// without it the old filter is used there too. Unity 7's URP always has the list.
    /// </summary>
    internal static class UrpUpscaler
    {
        /// <summary>
        /// False in a build without STP's shaders. Unity strips them when no URP asset in the build picks STP.
        /// Unity keeps STP's resource type internal, so it is found by name; if Unity renames it, STP stays offered.
        /// </summary>
        internal static bool StpCanRun()
        {
            Type resourcesType = typeof(STP).GetNestedType("RuntimeResources", BindingFlags.Public | BindingFlags.NonPublic);
            MethodInfo tryGetSettings = typeof(GraphicsSettings).GetMethod(nameof(GraphicsSettings.TryGetRenderPipelineSettings));
            if (resourcesType == null || tryGetSettings == null)
            {
                return true;
            }

            object[] arguments = { null };
            bool found = (bool)tryGetSettings.MakeGenericMethod(resourcesType).Invoke(null, arguments);
            return found && arguments[0] != null;
        }

#if UNITY_7000_0_OR_NEWER || (UNITY_6000_7_OR_NEWER && ENABLE_UPSCALER_FRAMEWORK)
        private const string UNITY_AUTO_ID = "unity.auto";

        /// <summary>The running URP pipeline, or null before the first frame renders (URP makes it then).</summary>
        internal static bool TryReadRegistered(out IReadOnlyList<string> registeredIds)
        {
            UniversalRenderPipeline pipeline = RenderPipelineManager.currentPipeline as UniversalRenderPipeline;
            registeredIds = pipeline == null ? null : pipeline.availableUpscalerIds;
            return registeredIds != null;
        }

        internal static void Use(string upscalerId)
        {
            UniversalRenderPipeline pipeline = RenderPipelineManager.currentPipeline as UniversalRenderPipeline;
            if (pipeline == null)
            {
                return;
            }

            string urpId = upscalerId == UpscalerChoices.OFF_ID ? UNITY_AUTO_ID : upscalerId;
            if (pipeline.SetUpscaler(urpId) == false)
            {
                SettingsLog.Error($"[Settings] URP has no upscaler '{urpId}' registered. Install its package, or pick another Upscaler.");
            }
        }
#else
        internal static bool TryReadRegistered(out IReadOnlyList<string> registeredIds)
        {
            // STP is removed later by UpscalerChoices when its shaders are not in this build.
            registeredIds = UpscalerChoices.ForOldUnity(true).Ids;
            return true;
        }

        internal static void Use(string upscalerId)
        {
            UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (urpAsset == null)
            {
                return;
            }
            urpAsset.upscalingFilter = FilterFor(upscalerId);
        }

        private static UpscalingFilterSelection FilterFor(string upscalerId)
        {
            switch (upscalerId)
            {
                case "amd.fsr1":
                    return UpscalingFilterSelection.FSR;
                case "unity.stp":
                    return UpscalingFilterSelection.STP;
                default:
                    return UpscalingFilterSelection.Auto;
            }
        }
#endif
    }
}
