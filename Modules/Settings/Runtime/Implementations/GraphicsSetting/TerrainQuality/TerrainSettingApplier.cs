using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>Applies Terrain Quality to the Terrain on this object, also when it turns on after a change.</summary>
    [RequireComponent(typeof(Terrain))]
    public class TerrainSettingApplier : SettingApplier<TerrainQualitySetting>
    {
        protected override void Apply(TerrainQualitySetting setting)
        {
            setting.ApplyTo(GetComponent<Terrain>());
        }
    }
}
