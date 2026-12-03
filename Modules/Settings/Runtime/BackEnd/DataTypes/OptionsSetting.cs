using System;
using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// A Setting that picks one entry from a list. CurrentValue is the position in the list;
    /// SelectedOption is the entry itself.
    /// </summary>
    /// <typeparam name="TOption">What each entry holds: a number, an enum, or a small data struct.</typeparam>
    [Serializable]
#pragma warning disable UAC1002 // Left as is on purpose: marking BaseSetting<T> Serializable could change what is stored in settings assets and prefabs
    public abstract class OptionsSetting<TOption> : BaseSetting<int>, IOptionsSetting
#pragma warning restore UAC1002
    {
        [field: SerializeField]
        public TOption[] OptionValues { get; protected set; } = Array.Empty<TOption>();

        [field: SerializeField]
        public string[] OptionDisplayNames { get; protected set; } = Array.Empty<string>();

        public bool HasSelectedOption
        {
            get
            {
                return OptionValues != null && CurrentValue >= 0 && CurrentValue < OptionValues.Length;
            }
        }

        /// <summary>The selected entry. Check HasSelectedOption first: a corrupt save can point past the list.</summary>
        public TOption SelectedOption
        {
            get
            {
                return OptionValues[CurrentValue];
            }
        }

        protected void SetOptions(TOption[] optionValues, string[] optionDisplayNames)
        {
            OptionValues = optionValues;
            OptionDisplayNames = optionDisplayNames;
        }
    }
}
