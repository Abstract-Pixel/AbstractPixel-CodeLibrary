using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    /// <summary>
    /// A throwaway asset that holds one preset tier, so a test can edit its Mappings through a SerializedObject
    /// the same way the Preset table does.
    /// </summary>
    public class PresetTierHolder : ScriptableObject
    {
        public QualityPresetTier Tier = new QualityPresetTier();
    }
}
