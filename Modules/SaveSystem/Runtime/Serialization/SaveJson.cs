using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using UnityEngine;

namespace AbstractPixel.SaveSystem
{
    /// <summary>Turns save data into JSON text and back. The only serializer; the save system always writes JSON.</summary>
    internal sealed class SaveJson
    {
        JsonSerializerSettings settings;
        // The same settings as a Newtonsoft serializer, for converting to and from JToken.
        JsonSerializer tokenSerializer;

        /// <summary>Readable text. Editor tools that only read saves use this one.</summary>
        public SaveJson() : this(SaveFileFormat.AlwaysReadable, true)
        {
        }

        public SaveJson(SaveFileFormat format, bool isDevelopmentBuild)
        {
            bool isReadable = format == SaveFileFormat.AlwaysReadable || (format == SaveFileFormat.Auto && isDevelopmentBuild);
            settings = new JsonSerializerSettings()
            {
                // READABILITY: the "Save file format" setting in the config
                Formatting = isReadable ? Formatting.Indented : Formatting.None,

                // SAFETY (Prevents Unity Crashes)
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,

                // OPTIMIZATION (Disk Space)
                NullValueHandling = NullValueHandling.Ignore,

                // LIST LOGIC (Prevents Duplicate Items)
                ObjectCreationHandling = ObjectCreationHandling.Replace,

                // TYPE HANDLING (The "Bridge" Strategy)
                // NONE: each saved object restores into its own known type (see FromToken)
                TypeNameHandling = TypeNameHandling.None,

                // A field renamed or removed between builds is skipped, so older save files still load.
                MissingMemberHandling = MissingMemberHandling.Ignore
            };

            // Each Unity value type is written as its plain numbers, not Unity's extra computed properties
            // (normalized, magnitude, and the like, which can also loop forever without ReferenceLoopHandling).
            // The converters live in these settings only, never in JsonConvert.DefaultSettings, so nothing global
            // changes when the save system runs.
            settings.Converters.Add(new UnityVector2Converter());
            settings.Converters.Add(new UnityVector2IntConverter());
            settings.Converters.Add(new UnityVector3Converter());
            settings.Converters.Add(new UnityVector3IntConverter());
            settings.Converters.Add(new UnityQuaternionConverter());
            settings.Converters.Add(new UnityColorConverter());
            settings.Converters.Add(new UnityRectConverter());
            tokenSerializer = JsonSerializer.Create(settings);
        }
        public bool TrySerialize<T>(T _data, out string _output)
        {
            if (_data == null)
            {
                SaveLog.Error($"[SaveSystem] Could not turn null into a {typeof(T).Name} save file, so nothing was written. Pass an object with saved fields.");
                _output = null;
                return false;
            }
            if (_data is UnityEngine.Object)
            {
                SaveLog.Error($"[SaveSystem] Could not turn {typeof(T).Name}, a UnityEngine.Object, into a save file, so nothing was written. Save plain data instead: a class or struct with serializable fields.");
                _output = null;
                return false;
            }

            try
            {
                _output = JsonConvert.SerializeObject(_data, settings);
                return true;

            }
            catch (Exception e)
            {
                SaveLog.Error($"[SaveSystem] Could not turn {typeof(T).Name} into a save file, so nothing was written: {e.Message} Check that every saved field of {typeof(T).Name} is a serializable type. {e.StackTrace}");
                _output = null;
                return false;
            }

        }
        /// <summary>Turns captured data into a detached JSON value, so later changes to the object don't change it.</summary>
        public JToken ToToken(object data)
        {
            return JToken.FromObject(data, tokenSerializer);
        }

        /// <summary>Turns a stored JSON value back into the given type. Throws if the data doesn't fit the type.</summary>
        public object FromToken(JToken token, Type type)
        {
            return token.ToObject(type, tokenSerializer);
        }

        // Returns false without logging: only the caller knows which save key the text came from, so it logs.
        /// <summary>Returns false for empty, corrupt or "null" text. It doesn't log, so the caller can name the save key.</summary>
        public bool TryDeserialize<T>(string _data, out T _output)
        {
            _output = default;
            if (string.IsNullOrEmpty(_data))
            {
                return false;
            }
            try
            {
                _output = JsonConvert.DeserializeObject<T>(_data, settings);
                // The text "null" parses without error but holds no data.
                return _output != null;
            }
            catch (JsonException)
            {
                return false;
            }
        }
    }
}
