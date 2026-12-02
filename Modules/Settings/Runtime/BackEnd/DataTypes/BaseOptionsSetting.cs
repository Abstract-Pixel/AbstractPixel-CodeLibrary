using System;
using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    ///  Meant to be extended Upon for settings that need be configured through a list of options
    /// </summary>
    /// <typeparam name="TValue">The underlying data type of the current Setting value (e.g., int or string)</typeparam>
    /// <typeparam name="TOption">The underlying Type that defines what the actual options our to the Setting that are not just indexes</typeparam>
    [Serializable]
#pragma warning disable UAC1002 // Left as is on purpose: marking BaseSetting<T> Serializable could change what is stored in settings assets and prefabs
    public abstract class BaseOptionsSetting<TValue, TOption> : BaseSetting<TValue>, IOptionsSetting
#pragma warning restore UAC1002
    {
        [field: SerializeField] 
        public TOption[] OptionValues { get; protected set; } = Array.Empty<TOption>();

        [field: SerializeField] 
        public string[] OptionDisplayNames { get; protected set; } = Array.Empty<string>();
    }
}