using System;
using UnityEngine;
using AbstractPixel.Core;

namespace AbstractPixel.Settings
{
    [Serializable]
    public struct SettingOverrideMapping
    {
        [Tooltip("The exact setting class to override (e.g., ShadowQualitySetting)")]
        public PolymorphicType<ISettingBackend> TargetSettingType;

        [Tooltip("Use this if the target is a BaseSetting<int> (Dropdowns/Options)")]
        public int IntValue;

        [Tooltip("Use this if the target is a BaseSetting<float> (Sliders)")]
        public float FloatValue;

        [Tooltip("Use this if the target is a BaseSetting<bool> (Toggles)")]
        public bool BoolValue;

        [Tooltip("Use this if the target is a BaseSetting<string>")]
        public string StringValue;

        /// <summary>The value this mapping holds for a Setting whose current value has the given type.</summary>
        public object ValueMatching(object currentValue)
        {
            if (currentValue is int)
            {
                return IntValue;
            }

            if (currentValue is float)
            {
                return FloatValue;
            }

            if (currentValue is bool)
            {
                return BoolValue;
            }

            return StringValue;
        }

        public bool MatchesCurrentValue(ISettingBackend setting)
        {
            object currentValue = setting.BoxedValue;
            if (currentValue is float currentFloat)
            {
                return Mathf.Abs(currentFloat - FloatValue) <= FloatTolerance;
            }

            return Equals(currentValue, ValueMatching(currentValue));
        }

        private const float FloatTolerance = 0.001f;
    }
}