#if UNITY_EDITOR
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AbstractPixel.Settings
{
    /// <summary>Editor only. The URP asset values Settings may change during Play, as they were before Play.</summary>
    internal sealed class UrpAssetSnapshot
    {
        UniversalRenderPipelineAsset asset;
        float renderScale;
        float shadowDistance;
        int shadowCascadeCount;
        int mainLightShadowmapResolution;
        int additionalLightsShadowmapResolution;
        int msaaSampleCount;
        int maxAdditionalLightsCount;

        internal static UrpAssetSnapshot Record(UniversalRenderPipelineAsset asset)
        {
            UrpAssetSnapshot snapshot = new UrpAssetSnapshot();
            snapshot.asset = asset;
            snapshot.renderScale = asset.renderScale;
            snapshot.shadowDistance = asset.shadowDistance;
            snapshot.shadowCascadeCount = asset.shadowCascadeCount;
            snapshot.mainLightShadowmapResolution = asset.mainLightShadowmapResolution;
            snapshot.additionalLightsShadowmapResolution = asset.additionalLightsShadowmapResolution;
            snapshot.msaaSampleCount = asset.msaaSampleCount;
            snapshot.maxAdditionalLightsCount = asset.maxAdditionalLightsCount;
            return snapshot;
        }

        internal void Restore()
        {
            if (asset == null)
            {
                return;
            }
            asset.renderScale = renderScale;
            asset.shadowDistance = shadowDistance;
            asset.shadowCascadeCount = shadowCascadeCount;
            asset.mainLightShadowmapResolution = mainLightShadowmapResolution;
            asset.additionalLightsShadowmapResolution = additionalLightsShadowmapResolution;
            asset.msaaSampleCount = msaaSampleCount;
            asset.maxAdditionalLightsCount = maxAdditionalLightsCount;
        }
    }
}
#endif
