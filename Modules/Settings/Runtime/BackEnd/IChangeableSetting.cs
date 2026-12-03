using System;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// What the Settings Manager needs to change any Setting in the right order (store, apply, rules, then events).
    /// Internal, so game code can only change a Setting through SettingsActions.Set.
    /// </summary>
    internal interface IChangeableSetting
    {
        object BoxedDefaultValue { get; }

        Type ValueType { get; }

        /// <summary>Stores the value without raising Changed. Returns false and changes nothing when the type does not fit.</summary>
        bool TryStoreWithoutEvents(object newValue);

        void RaiseChanged();
    }
}
