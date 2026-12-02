using System;
using System.ComponentModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AbstractPixel.SaveSystem
{
    /// <summary>One saved object's data inside a save file, stored under its save ID.</summary>
    [Serializable]
    internal sealed class SaveFileEntry
    {
        /// <summary>A readable name such as "Forest/Chest (2)/ChestLid", for humans reading the file. Matching uses only the save ID.</summary>
        [JsonProperty("name")]
        public string Name;

        /// <summary>The captured data, kept as JSON until the saved object's type is known.</summary>
        [JsonProperty("data")]
#pragma warning disable UAC1001 // Read and written by Newtonsoft JSON, never by Unity serialization; adding Unity attributes could change the save file
        public JToken Data;
#pragma warning restore UAC1001

        /// <summary>
        /// A gone marker: the object placed in a scene was forgotten during play, so it turns itself off the next time
        /// its scene loads. Left out of the file when false, and a missing field reads as false, so older files read as before.
        /// </summary>
        [JsonProperty("gone", DefaultValueHandling = DefaultValueHandling.Ignore)]
        public bool Gone;

        /// <summary>
        /// The data version of the saved data class when this entry was written. Left out of the file when 1, and a
        /// missing field reads as 1, so files written before data versions existed read as version 1.
        /// </summary>
        [JsonProperty("dataVersion", DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue(1)]
        public int DataVersion = 1;
    }
}
