using System;
using AbstractPixel.Core;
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
        /// <summary>The entries to pick from, in menu order.</summary>
        [field: SerializeField]
        [field: ListItemName("<OptionDisplayNames>k__BackingField")]
        public TOption[] OptionValues { get; protected set; } = Array.Empty<TOption>();

        /// <summary>The text the menu shows for each entry, in the same order as OptionValues.</summary>
        [field: SerializeField]
        public string[] OptionDisplayNames { get; protected set; } = Array.Empty<string>();

        /// <summary>True when CurrentValue points at a real entry.</summary>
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

        internal void AppendOption(TOption optionValue, string optionDisplayName)
        {
            TOption[] values = new TOption[OptionValues.Length + 1];
            OptionValues.CopyTo(values, 0);
            values[OptionValues.Length] = optionValue;
            string[] names = new string[OptionDisplayNames.Length + 1];
            OptionDisplayNames.CopyTo(names, 0);
            names[OptionDisplayNames.Length] = optionDisplayName;
            SetOptions(values, names);
        }

        /// <summary>Sets the entries and their menu text. Call it in your constructor. Both arrays need the same length.</summary>
        protected void SetOptions(TOption[] optionValues, string[] optionDisplayNames)
        {
            OptionValues = optionValues;
            OptionDisplayNames = optionDisplayNames;
        }

        protected override int MakeAllowed(int value)
        {
            bool listIsKnown = OptionValues != null && OptionValues.Length > 0;
            if (listIsKnown && (value < 0 || value >= OptionValues.Length))
            {
                SettingsLog.Warning($"[Settings] {GetType().Name} got option {value}, but the list has {OptionValues.Length} entries (0 to {OptionValues.Length - 1}). Using the Default instead.");
                return DefaultValue;
            }

            return value;
        }
    }
}
