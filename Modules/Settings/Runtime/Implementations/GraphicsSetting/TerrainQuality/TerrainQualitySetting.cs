using System;
using UnityEngine;

namespace AbstractPixel.Settings
{
    [Serializable]
    [NeedsApplier(typeof(TerrainSettingApplier), "each Terrain that turns on after the scene loads")]
    [SettingSubheading("Quality")]
    public class TerrainQualitySetting : OptionsSetting<TerrainOptionData>
    {
        public TerrainQualitySetting()
        {
            GenerateDefaultOptions();
        }

        private void GenerateDefaultOptions()
        {
            OptionDisplayNames = new string[] { "Low", "Medium", "High", "Ultra" };
            DefaultValue = 1; // Medium
            OptionValues = TerrainQualityPresets.LowToUltra();
        }

        // Unity's own list of active Terrains: the Setting keeps no list. A Terrain that turns on later needs a
        // Terrain Setting Applier.
        protected override void Apply()
        {
            foreach (Terrain activeTerrain in Terrain.activeTerrains)
            {
                ApplyTo(activeTerrain);
            }
        }

        internal void ApplyTo(Terrain terrain)
        {
            if (terrain == null || OptionValues == null || CurrentValue < 0 || CurrentValue >= OptionValues.Length)
            {
                return;
            }
            TerrainOptionData data = OptionValues[CurrentValue];
            terrain.heightmapPixelError = data.PixelError;
            terrain.basemapDistance = data.BaseMapDistance;
            terrain.detailObjectDensity = data.DetailDensityScale;
            terrain.detailObjectDistance = data.DetailDistance;
            terrain.treeDistance = data.TreeDistance;
            terrain.treeBillboardDistance = data.BillboardStart;
            terrain.treeCrossFadeLength = data.FadeLength;
            terrain.treeMaximumFullLODCount = data.MaxMeshTrees;
        }
    }
}