using System;

namespace AbstractPixel.Settings
{
    // How the Graphics Preset is written to and read from the settings file.
    [Serializable]
    public partial class GraphicsPresetSetting
    {
        // Saved by tier name, so adding a tier later never moves a player's choice.
        protected override object ValueForSave()
        {
            if (OptionValues == null || CurrentValue < 0 || CurrentValue >= OptionValues.Length)
            {
                return CurrentValue;
            }
            return OptionValues[CurrentValue].TierName;
        }

        protected override bool TryReadSavedValue(object savedValue, out int loadedValue)
        {
            loadedValue = -1;
            bool hasTiers = OptionValues != null && OptionValues.Length > 0;
            if (savedValue is string savedTierName && hasTiers)
            {
                loadedValue = Array.FindIndex(OptionValues, _tier => _tier != null && _tier.TierName == savedTierName);
            }
            else if (savedValue is int oldListPosition)
            {
                loadedValue = PositionAfterUltra(oldListPosition);
            }
            // Without tiers yet (they are built at runtime) the position is kept as it was saved.
            return loadedValue >= 0 && (hasTiers == false || loadedValue < OptionValues.Length);
        }

        internal void MarkUltraAddedAt(int ultraIndex)
        {
            ultraAddedAtIndex = ultraIndex;
        }

        // A number save is from before tier names were saved: it never counted Ultra.
        private int PositionAfterUltra(int oldListPosition)
        {
            bool isAtOrAfterUltra = ultraAddedAtIndex >= 0 && oldListPosition >= ultraAddedAtIndex;
            return isAtOrAfterUltra ? oldListPosition + 1 : oldListPosition;
        }
    }
}
