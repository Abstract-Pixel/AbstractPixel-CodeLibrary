using System;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// The face every Setting shows without its value type, so the Preset, the description panel and the save code
    /// can work with any Setting. Each Setting implements it through BaseSetting.
    /// </summary>
    public interface ISettingBackend
    {
        SettingMetadata Metadata { get; }

        /// <summary>The name the value is saved under: always the class name. [SettingSaveKey] only adds an old name to read from.</summary>
        string SaveKey { get; }

        /// <summary>The Category of the Registry group this Setting is in.</summary>
        SettingCategory Category { get; }

        bool IsEnabled { get; }

        /// <summary>False while a dependency rule switches this Setting off. Runtime state, never saved.</summary>
        bool IsAvailable { get; }

        object BoxedValue { get; }

        /// <summary>Raised with this Setting after its value changes.</summary>
        event Action<ISettingBackend> BoxedValueChanged;

        /// <summary>Sets the value when it has this Setting's value type. Returns false and changes nothing otherwise.</summary>
        bool TrySetFromBoxed(object newValue);

        void Initialize();
        /// <summary>Drops every listener this Setting holds, so a stopped Setting never reacts to the next start.</summary>
        void Deconstruct();
        void ApplySettingLogic();
        void ApplySettingLogicInstantly();
        void ApplyDefaultWithoutSave();
        bool EvaluateDependencies();

        void SaveToDataTransferObject(SettingsDTO dataTransferObject);
        void LoadFromDataTransferObject(SettingsDTO dataTransferObject);
        void RemoveFromDataTransferObject(SettingsDTO dataTransferObject);
    }
}
