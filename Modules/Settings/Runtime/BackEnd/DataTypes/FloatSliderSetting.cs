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

        // Every slider gets its own step so its controller feel can be tuned. The name "navigationStep" is the one the
        // volume Settings saved it under before it moved here, so their saved steps load unchanged.
        [Tooltip("Gamepad and keyboard stepping, in stored slider units. Initial Step 0 keeps Unity's fixed 10% of the range. Holding the direction grows the step by Initial Step every Seconds Until Increase, up to Max Step.")]
        [SerializeField] protected AcceleratingStep navigationStep = new AcceleratingStep(0f, 1f, 0f);

        /// <summary>How gamepad and keyboard moves step this slider. A step that is not usable keeps Unity's fixed 10% of the range.</summary>
        public AcceleratingStep NavigationStep
        {
            get
            {
                return navigationStep;
            }
        }

        protected override float MakeAllowed(float value)
        {
            return Mathf.Clamp(value, MinValue, MaxValue);
        }
    }
}