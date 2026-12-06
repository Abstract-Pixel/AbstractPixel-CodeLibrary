using AbstractPixel.Core;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// A Setting with a value of type TValue. Set Defaults and limits in your constructor, then override only the
    /// hooks your Setting needs (see the "Optional hooks" block below).
    /// </summary>
    // Serializable so Unity 6.7 accepts Settings stored by [SerializeReference]; the saved fields are the same as before.
    [Serializable]
    public abstract class BaseSetting<TValue> : ISettingBackend, ICategoryAssignable, IChangeableSetting
    {
        /// <summary>False when the developer switched this Setting off in the Registry. A Setting that is not Enabled gets no Row and is not applied.</summary>
        [field: SerializeField]
        public bool IsEnabled { get; protected set; } = true;

        /// <summary>The value now.</summary>
        [field: Header("Saved/Current Data")]
        [field: SerializeField, ReadOnly(true)]
        public TValue CurrentValue { get; protected set; }

        /// <summary>False while a Dependency Rule switches this Setting off. Never saved.</summary>
        public bool IsAvailable { get; private set; } = true;

        /// <summary>The Category of the Registry group this Setting is in.</summary>
        public SettingCategory Category { get; private set; }

        [field: Header("Configuration Data")]
        /// <summary>The name and the description the menu shows. Set both in your constructor.</summary>
        [field: SerializeField]
        public SettingMetadata Metadata { get; protected set; }

        /// <summary>The value a new player starts with, and the one ResetToDefaults restores. Set it in your constructor.</summary>
        [field: SerializeField]
        public TValue DefaultValue { get; protected set; }

        [SerializeReference, Polymorphic]
        private List<ISettingDependencyRule> dependencyRulesList = new List<ISettingDependencyRule>();

        /// <summary>Raised after this Setting's value changes, from a Row, from Set or from ResetToDefaults. Gives the new value.</summary>
        public event Action<TValue> OnValueChanged = delegate { };
        /// <summary>Raised when a Dependency Rule switches this Setting on or off. Gives true when it is now available.</summary>
        public event Action<bool> AvailabilityChanged = delegate { };
        /// <summary>Raised after the value changes, with this Setting. Use it when you do not know the value type.</summary>
        public event Action<ISettingBackend> BoxedValueChanged = delegate { };

        /// <summary>The name the value is saved under: the class name.</summary>
        public string SaveKey
        {
            get
            {
                return GetType().Name;
            }
        }

        /// <summary>CurrentValue as an object, for code that does not know the value type.</summary>
        public object BoxedValue
        {
            get
            {
                return CurrentValue;
            }
        }

        // ---------------------------------------------------------------------------------------------------------
        // Optional hooks. Every one does nothing (or the plain thing) by default: override only what you need.
        //
        //   OnInitialize()               Build lists that come from the machine (resolutions, monitors). Runs once, before load.
        //   Apply()                      Push CurrentValue into Unity or the game. Not called while disabled or unavailable.
        //   ApplyInstantly()             Same, for values restored from a save: skip fades and transitions. Defaults to Apply().
        //   OnLoaded()                   After a saved value was read into CurrentValue.
        //   OnAvailabilityChanged(bool)  After a dependency rule switched this Setting on or off.
        // ---------------------------------------------------------------------------------------------------------
        protected virtual void OnInitialize()
        {
        }

        protected virtual void Apply()
        {
        }

        protected virtual void ApplyInstantly()
        {
            Apply();
        }

        protected virtual void OnLoaded()
        {
        }

        protected virtual void OnAvailabilityChanged(bool isNowAvailable)
        {
        }

        // How the value is written to and read from the settings file. Override only to change the saved form,
        // as the resolution does ("1920 x 1080" instead of a list position).
        protected virtual object ValueForSave()
        {
            return CurrentValue;
        }

        // A bad value (from a corrupt or hand-edited save, or a wrong Set call) is fixed in this one place.
        // Sliders clamp to Min..Max; option lists fall back to the Default. Other Settings keep the value.
        protected virtual TValue MakeAllowed(TValue value)
        {
            return value;
        }

        protected virtual bool TryReadSavedValue(object savedValue, out TValue loadedValue)
        {
            if (savedValue is TValue typedValue)
            {
                loadedValue = MakeAllowed(typedValue);
                return true;
            }

            loadedValue = default;
            return false;
        }

        public void Initialize()
        {
            // Registry Settings outlive a Play when domain reload is off: start available, so the first rule check
            // that turns this Setting off still runs OnAvailabilityChanged.
            IsAvailable = true;
            OnInitialize();
            CurrentValue = DefaultValue;
        }

        // Internal: game code changes a Setting with SettingsActions.Set, which also applies, re-checks rules and saves.
        internal void SetValue(TValue newValue)
        {
            CurrentValue = newValue;
            RaiseValueChanged();
        }

        object IChangeableSetting.BoxedDefaultValue
        {
            get
            {
                return DefaultValue;
            }
        }

        Type IChangeableSetting.ValueType
        {
            get
            {
                return typeof(TValue);
            }
        }

        bool IChangeableSetting.TryStoreWithoutEvents(object newValue)
        {
            if (newValue is TValue typedValue)
            {
                CurrentValue = MakeAllowed(typedValue);
                return true;
            }

            // Lets Set<MotionBlurSetting>(1) work for a float Setting: a whole number is a fine float.
            bool bothAreNumbers = newValue is IConvertible && typeof(IConvertible).IsAssignableFrom(typeof(TValue)) && typeof(TValue) != typeof(string);
            if (bothAreNumbers == false)
            {
                return false;
            }

            try
            {
                CurrentValue = MakeAllowed((TValue)Convert.ChangeType(newValue, typeof(TValue)));
                return true;
            }
            catch (Exception conversionProblem) when (conversionProblem is InvalidCastException || conversionProblem is FormatException || conversionProblem is OverflowException)
            {
                return false;
            }
        }

        void IChangeableSetting.RaiseChanged()
        {
            RaiseValueChanged();
        }

        public bool TrySetFromBoxed(object newValue)
        {
            if (newValue is TValue typedValue)
            {
                SetValue(typedValue);
                return true;
            }

            return false;
        }

        public void ApplySettingLogic()
        {
            if (IsEnabled == false || IsAvailable == false)
            {
                return;
            }

            Apply();
        }

        public void ApplyLogicInstantly()
        {
            if (IsEnabled == false || IsAvailable == false)
            {
                return;
            }

            ApplyInstantly();
        }

        /// <summary>False when the default is only a label for what the machine already chose, such as the resolution.</summary>
        public virtual bool AppliesDefaultWithoutSave
        {
            get
            {
                return true;
            }
        }

        /// <summary>Applies the current default when there is no save to restore (first launch or a corrupted file).</summary>
        public void ApplyDefaultWithoutSave()
        {
            if (AppliesDefaultWithoutSave == false)
            {
                return;
            }

            ApplyLogicInstantly();
        }

        public bool EvaluateDependencies()
        {
            bool isCurrentlyAvailable = true;

            foreach (ISettingDependencyRule dependencyRule in dependencyRulesList)
            {
                if (dependencyRule != null && dependencyRule.Evaluate() == false)
                {
                    isCurrentlyAvailable = false;
                    break;
                }
            }

            SetAvailable(isCurrentlyAvailable);
            return IsAvailable;
        }

        internal void SetAvailable(bool isNowAvailable)
        {
            if (IsAvailable == isNowAvailable)
            {
                return;
            }

            IsAvailable = isNowAvailable;
            OnAvailabilityChanged(IsAvailable);
            AvailabilityChanged?.Invoke(IsAvailable);
        }

        void ICategoryAssignable.AssignCategory(SettingCategory category)
        {
            Category = category;
        }

        public virtual void Deconstruct()
        {
            OnValueChanged = delegate { };
            AvailabilityChanged = delegate { };
            BoxedValueChanged = delegate { };
        }

        public void SaveToSaveData(SettingsDTO dataTransferObject)
        {
            // Old names are dropped so a converted value is not read again from its old key.
            RemoveFromSaveData(dataTransferObject);
            SettingsSaveFormat.Write(dataTransferObject, SaveKey, ValueForSave());
        }

        public void LoadFromSaveData(SettingsDTO dataTransferObject)
        {
            foreach (string saveKey in SettingsSaveFormat.KeysToRead(GetType()))
            {
                if (SettingsSaveFormat.TryRead(dataTransferObject, saveKey, out object savedValue) == false)
                {
                    continue;
                }

                if (TryReadSavedValue(savedValue, out TValue loadedValue))
                {
                    CurrentValue = loadedValue;
                }
                break;
            }

            OnLoaded();
            RaiseValueChanged();
        }

        public void RemoveFromSaveData(SettingsDTO dataTransferObject)
        {
            foreach (string saveKey in SettingsSaveFormat.KeysToRead(GetType()))
            {
                SettingsSaveFormat.Remove(dataTransferObject, saveKey);
            }
        }

        private void RaiseValueChanged()
        {
            OnValueChanged?.Invoke(CurrentValue);
            BoxedValueChanged?.Invoke(this);
        }
    }
}
