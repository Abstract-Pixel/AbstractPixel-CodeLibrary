using System.Collections.Generic;

namespace AbstractPixel.Settings
{
    /// <summary>Makes saved Settings data safe to read, and copies it so values of removed Settings are kept.</summary>
    internal static class SettingsDataRepair
    {
        /// <summary>Replaces each missing part of the data with an empty one. True when anything was missing.</summary>
        internal static bool FillMissingParts(SettingsDTO _data)
        {
            bool anyMissing = _data.IntegerSettings == null || _data.FloatSettings == null || _data.StringSettings == null || _data.BooleanSettings == null;
            if (_data.IntegerSettings == null)
            {
                _data.IntegerSettings = new Dictionary<string, int>();
            }
            if (_data.FloatSettings == null)
            {
                _data.FloatSettings = new Dictionary<string, float>();
            }
            if (_data.StringSettings == null)
            {
                _data.StringSettings = new Dictionary<string, string>();
            }
            if (_data.BooleanSettings == null)
            {
                _data.BooleanSettings = new Dictionary<string, bool>();
            }
            return anyMissing;
        }

        /// <summary>A new data object holding every value of <paramref name="_source"/>; empty when it is null.</summary>
        internal static SettingsDTO CopyOf(SettingsDTO _source)
        {
            SettingsDTO copy = new SettingsDTO();
            if (_source == null)
            {
                return copy;
            }
            copy.IntegerSettings = new Dictionary<string, int>(_source.IntegerSettings);
            copy.FloatSettings = new Dictionary<string, float>(_source.FloatSettings);
            copy.StringSettings = new Dictionary<string, string>(_source.StringSettings);
            copy.BooleanSettings = new Dictionary<string, bool>(_source.BooleanSettings);
            return copy;
        }
    }
}
