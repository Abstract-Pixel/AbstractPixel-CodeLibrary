using System;
using UnityEngine;

namespace AbstractPixel.Settings
{
    [Serializable]
#pragma warning disable UAC1002 // Left as is on purpose: marking BaseSetting<T> Serializable could change what is stored in settings assets and prefabs
    public abstract class FloatSliderSetting : BaseSetting<float>
#pragma warning restore UAC1002
    {
        /// <summary>The lowest stored value.</summary>
        [field: SerializeField] 
        public float MinValue { get; protected set; } = 0.0f;

        /// <summary>The highest stored value.</summary>
        [field: SerializeField] 
        public float MaxValue { get; protected set; } = 1.0f;

        [field: Header("Number the player sees in the menu")]
        /// <summary>The number the menu shows at MinValue.</summary>
        [field: SerializeField]
        public float DisplayMinValue { get; protected set; } = 0.0f;

        /// <summary>The number the menu shows at MaxValue.</summary>
        [field: SerializeField]
        public float DisplayMaxValue { get; protected set; } = 100.0f;

        /// <summary>The number the menu shows for a stored value: its place between Min and Max, moved onto the display range.</summary>
        internal float DisplayValueFor(float backendValue)
        {
            float percentage = Mathf.InverseLerp(MinValue, MaxValue, backendValue);
            return Mathf.Lerp(DisplayMinValue, DisplayMaxValue, percentage);
        }

        /// <summary>How gamepad and keyboard moves step this slider. Null keeps Unity's fixed 10% of the range.</summary>
        public virtual AcceleratingStep NavigationStep
        {
            get
            {
                return null;
            }
        }

        protected override float MakeAllowed(float value)
        {
            return Mathf.Clamp(value, MinValue, MaxValue);
        }
    }
}