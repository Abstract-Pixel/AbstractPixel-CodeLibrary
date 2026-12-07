using System;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// How a Graphics Preset is written to the settings file: by tier name, so adding a tier later never moves a
    /// player's choice. Saves from before held a list position, which is read once and shifted past Ultra.
    /// </summary>
    internal static class GraphicsPresetSaveForm
    {
        // The first release shipped the tier as "Meduim"; players saved that name.
        private const string MISSPELLED_MEDIUM = "Meduim";

        internal static object ValueFor(QualityPresetTier[] tiers, int currentValue)
        {
            if (tiers == null || currentValue < 0 || currentValue >= tiers.Length)
            {
                return currentValue;
            }
            return tiers[currentValue].TierName;
        }

        internal static bool TryRead(QualityPresetTier[] tiers, int ultraAddedAtIndex, object savedValue, out int loadedValue)
        {
            loadedValue = -1;
            bool hasTiers = tiers != null && tiers.Length > 0;
            if (savedValue is string savedTierName && hasTiers)
            {
                string currentName = savedTierName == MISSPELLED_MEDIUM ? "Medium" : savedTierName;
                loadedValue = Array.FindIndex(tiers, _tier => _tier != null && _tier.TierName == currentName);
            }
            else if (savedValue is int oldListPosition)
            {
                loadedValue = PositionAfterUltra(oldListPosition, ultraAddedAtIndex);
            }
            // Without tiers yet (they are built at runtime) the position is kept as it was saved.
            return loadedValue >= 0 && (hasTiers == false || loadedValue < tiers.Length);
        }

        // A number save never counted Ultra, so positions from Ultra on moved up by one.
        private static int PositionAfterUltra(int oldListPosition, int ultraAddedAtIndex)
        {
            bool isAtOrAfterUltra = ultraAddedAtIndex >= 0 && oldListPosition >= ultraAddedAtIndex;
            return isAtOrAfterUltra ? oldListPosition + 1 : oldListPosition;
        }
    }
}
