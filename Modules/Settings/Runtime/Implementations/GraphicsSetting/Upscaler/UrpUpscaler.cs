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
    /// 6000.7.0b4 hid that list behind an ENABLE_UPSCALER_FRAMEWORK define; from 6000.7.0b11 the define is gone and
    /// the list is always there, so every 6.7 and later uses it.
    /// </summary>
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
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

#if UNITY_6000_7_OR_NEWER
        private const string UNITY_AUTO_ID = "unity.auto";

        private static readonly Dictionary<string, bool> deviceSupport = new Dictionary<string, bool>();

        /// <summary>False before the first frame renders: URP makes the pipeline and its upscaler list then.</summary>
        internal static bool TryReadRegistered(out IReadOnlyList<string> registeredIds)
        {
            UniversalRenderPipeline pipeline = RenderPipelineManager.currentPipeline as UniversalRenderPipeline;
            registeredIds = pipeline == null ? null : pipeline.availableUpscalerIds;
            // b11 gives an empty list, not null, until URP's upscaling has started: not ready yet, so ask again later.
            if (registeredIds == null || registeredIds.Count == 0)
            {
                return false;
            }

            registeredIds = OnlyThoseThatRun(registeredIds);
            return true;
        }

        // Unity lists every registered upscaler and leaves it to us to skip the ones this card cannot run. Picking FSR 4
        // on an NVIDIA card is accepted by Unity, then logs "returned null context" every frame and does not upscale.
        private static IReadOnlyList<string> OnlyThoseThatRun(IReadOnlyList<string> registeredIds)
        {
            List<string> supportedIds = new List<string>();
            for (int i = 0; i < registeredIds.Count; i++)
            {
                if (RunsOnThisDevice(registeredIds[i]))
                {
                    supportedIds.Add(registeredIds[i]);
                }
            }
            return supportedIds;
        }

        private static bool RunsOnThisDevice(string upscalerId)
        {
            bool alreadyChecked = deviceSupport.TryGetValue(upscalerId, out bool supported);
            if (alreadyChecked)
            {
                return supported;
            }

            bool runs = AskDevice(upscalerId);
            deviceSupport[upscalerId] = runs;
            return runs;
        }

        // Unity logs a warning each time an unsupported upscaler is asked (FSR 4 on NVIDIA), so each is asked once.
        private static bool AskDevice(string upscalerId)
        {
            (Type UpscalerType, Type OptionsType, string DisplayName) entry;
            if (UpscalerRegistry.s_RegisteredUpscalers.TryGetValue(upscalerId, out entry) == false)
            {
                return true;
            }

            IUpscaler upscaler = Activator.CreateInstance(entry.UpscalerType) as IUpscaler;
            return upscaler == null || upscaler.isSupportedOnDevice;
        }

        /// <summary>
        /// A Graphics Preset can make URP build a new pipeline, which starts with no upscaler. Unity then reports an
        /// empty name and renders without upscaling while the Setting still says DLSS, so the pick is applied again.
        /// </summary>
        internal static void ApplyAgainIfLost(string upscalerId)
        {
            UniversalRenderPipeline pipeline = RenderPipelineManager.currentPipeline as UniversalRenderPipeline;
            if (pipeline == null || pipeline.availableUpscalerIds.Count == 0)
            {
                return;
            }

            if (pipeline.activeUpscalerName.Length == 0)
            {
                Use(upscalerId);
            }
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
        internal static void ApplyAgainIfLost(string upscalerId)
        {
            // The URP asset's Upscaling Filter belongs to the asset, so a new pipeline keeps it.
        }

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
