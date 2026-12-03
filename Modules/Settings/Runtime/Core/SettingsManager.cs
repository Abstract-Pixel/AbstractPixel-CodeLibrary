using System;
using System.Collections.Generic;
using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Holds every Setting of the game's Registry and is the one place a Setting changes. A plain class started by
    /// SettingsStartup before the first scene: there is no Settings Manager object in any scene.
    /// </summary>
    internal sealed class SettingsManager
    {
        private readonly SettingsCatalog catalog;
        private readonly Action requestSave;
        private bool isRestoringFromSave;

        internal SettingsManager(SettingsRegistry registry, Action requestSave)
        {
            this.requestSave = requestSave;
            catalog = SettingsCatalog.Build(registry);
            // Stored before InitializeAll: a Setting may look up another Setting while it starts.
            SettingsStartup.Current = this;
            // Made before any Setting applies: Picture Settings write into it.
            SettingsVolume.Create();
            catalog.InitializeAll();

            foreach (ISettingBackend setting in catalog.All)
            {
                setting.BoxedValueChanged += HandleSettingChanged;
            }
        }

        internal bool HasLoaded { get; private set; }

        internal IEnumerable<ISettingBackend> All => catalog.All;

        internal ISettingBackend Find(Type settingType)
        {
            return catalog.Find(settingType);
        }

        /// <summary>Set, apply, re-check Dependency Rules, raise Changed and AnySettingChanged, then ask to save.</summary>
        internal void Set(ISettingBackend setting, object newValue)
        {
            IChangeableSetting changeable = setting as IChangeableSetting;
            if (changeable == null)
            {
                SettingsLog.Error($"[Settings] {setting.GetType().Name} cannot be changed by Set: it does not inherit BaseSetting. Make it inherit BaseSetting<TValue>.");
                return;
            }

            if (changeable.TryStoreWithoutEvents(newValue) == false)
            {
                string givenType = newValue == null ? "null" : newValue.GetType().Name;
                SettingsLog.Error($"[Settings] Set<{setting.GetType().Name}> got a {givenType}, but this Setting holds a {changeable.ValueType.Name}. Pass a {changeable.ValueType.Name}.");
                return;
            }

            setting.ApplySettingLogic();
            ReevaluateAllDependencies();
            // Raising Changed also reaches HandleSettingChanged, which raises AnySettingChanged and asks to save.
            changeable.RaiseChanged();
        }

        internal void ResetToDefaults(SettingCategory? onlyThisCategory)
        {
            foreach (ISettingBackend setting in catalog.All)
            {
                if (onlyThisCategory.HasValue && setting.Category != onlyThisCategory.Value)
                {
                    continue;
                }
                if (setting is IChangeableSetting changeable)
                {
                    Set(setting, changeable.BoxedDefaultValue);
                }
            }
        }

        internal void ReevaluateAllDependencies()
        {
            foreach (ISettingBackend setting in catalog.All)
            {
                setting.EvaluateDependencies();
            }
        }

        /// <summary>No saved Settings to restore (first launch, or no save system): apply the Defaults and become Loaded.</summary>
        internal void FinishLoadingWithDefaults()
        {
            foreach (ISettingBackend setting in catalog.All)
            {
                setting.ApplyDefaultWithoutSave();
            }
            ReevaluateAllDependencies();
            MarkLoaded();
        }

        internal SettingsDTO CaptureData()
        {
            SettingsDTO dataTransferObject = new SettingsDTO();
            foreach (ISettingBackend setting in catalog.All)
            {
                setting.SaveToDataTransferObject(dataTransferObject);
            }
            return dataTransferObject;
        }

        internal void RestoreData(SettingsDTO loadedData)
        {
            if (loadedData == null)
            {
                return;
            }

            // Reading the save raises Changed on every Setting; that is not a change the player made, so no save.
            isRestoringFromSave = true;
            try
            {
                foreach (ISettingBackend setting in catalog.All)
                {
                    setting.LoadFromDataTransferObject(loadedData);
                    setting.ApplySettingLogicInstantly();
                }
            }
            finally
            {
                isRestoringFromSave = false;
            }
            ReevaluateAllDependencies();
            MarkLoaded();
        }

        internal void Stop()
        {
            foreach (ISettingBackend setting in catalog.All)
            {
                setting.BoxedValueChanged -= HandleSettingChanged;
                setting.Deconstruct();
            }
            SettingsVolume.Destroy();
        }

        private void MarkLoaded()
        {
            HasLoaded = true;
            SettingsActions.RaiseSettingsLoaded();
        }

        private void HandleSettingChanged(ISettingBackend setting)
        {
            if (isRestoringFromSave)
            {
                return;
            }
            SettingsActions.RaiseAnySettingChanged(setting);
            requestSave?.Invoke();
        }
    }
}
