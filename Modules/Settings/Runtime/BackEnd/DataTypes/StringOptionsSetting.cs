using System;
using UnityEngine;

namespace AbstractPixel.Settings
{
    [Serializable]
#pragma warning disable UAC1002 // Left as is on purpose: marking BaseSetting<T> Serializable could change what is stored in settings assets and prefabs
    public abstract class StringOptionsSetting : BaseSetting<string>
#pragma warning restore UAC1002
    {
        [field: SerializeField] 
        public string[] OptionValues { get; protected set; } = Array.Empty<string>();

        [field: SerializeField] 
        public string[] OptionDisplayNames { get; protected set; } = Array.Empty<string>();
    }
}