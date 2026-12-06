using System;
using UnityEngine;

namespace AbstractPixel.Settings
{
    [Serializable]
#pragma warning disable UAC1002 // Left as is on purpose: marking BaseSetting<T> Serializable could change what is stored in settings assets and prefabs
    public abstract class IntSliderSetting : BaseSetting<int>
#pragma warning restore UAC1002
    {
        /// <summary>The lowest value.</summary>
        [field: SerializeField] 
        public int MinValue { get; protected set; } = 0;

        /// <summary>The highest value.</summary>
        [field: SerializeField] 
        public int MaxValue { get; protected set; } = 100;

        protected override int MakeAllowed(int value)
        {
            return Mathf.Clamp(value, MinValue, MaxValue);
        }
    }
}