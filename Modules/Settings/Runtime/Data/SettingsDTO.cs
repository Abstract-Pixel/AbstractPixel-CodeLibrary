using System;
using System.Collections.Generic;

namespace AbstractPixel.Settings
{
    /// <summary>
    ///  Various Settings Data values that is stored and written to this Object
    /// </summary>
    [Serializable]
    public class SettingsDTO
    {
#pragma warning disable UAC1015 // Read and written by Newtonsoft JSON, never by Unity serialization; adding Unity attributes could change the settings file
        public Dictionary<string, int> IntegerSettings;
        public Dictionary<string, float> FloatSettings;
        public Dictionary<string, string> StringSettings;
        public Dictionary<string, bool> BooleanSettings;
#pragma warning restore UAC1015

        public SettingsDTO()
        {
            IntegerSettings = new Dictionary<string, int>();
            FloatSettings = new Dictionary<string, float>();
            StringSettings = new Dictionary<string, string>();
            BooleanSettings = new Dictionary<string, bool>();
        }
    }
}