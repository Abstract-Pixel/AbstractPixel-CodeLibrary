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
        private bool isResettingToDefaults;
        // The last save read. Values of Settings this game version no longer has stay in it, so a later update that
        // brings a Setting back still finds the player's value.
        private SettingsDTO lastLoadedData;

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

        /// <summary>
        /// Puts every Setting back to its Default in three steps, so a Preset and its children agree at the end:
        /// store all Defaults, apply them once, then raise Changed and ask for one save.
        /// </summary>
        internal void ResetToDefaults(SettingCategory? onlyThisCategory)
        {
            List<IChangeableSetting> resetSettings = new List<IChangeableSetting>();
            foreach (ISettingBackend setting in catalog.All)
            {
                if (onlyThisCategory.HasValue && setting.Category != onlyThisCategory.Value)
                {
                    continue;
                }
                if (setting is IChangeableSetting changeable && changeable.TryStoreWithoutEvents(changeable.BoxedDefaultValue))
                {
                    resetSettings.Add(changeable);
                }
            }

            foreach (IChangeableSetting changeable in resetSettings)
            {
                ((ISettingBackend)changeable).ApplySettingLogic();
            }
            ReevaluateAllDependencies();

            isResettingToDefaults = true;
            try
            {
                foreach (IChangeableSetting changeable in resetSettings)
                {
                    changeable.RaiseChanged();
                }
            }
            finally
            {
                isResettingToDefaults = false;
            }

            if (resetSettings.Count > 0)
            {
                requestSave?.Invoke();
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
            SettingsDTO dataTransferObject = SettingsDataRepair.CopyOf(lastLoadedData);
            foreach (ISettingBackend setting in catalog.All)
            {
                setting.SaveToSaveData(dataTransferObject);
            }
            return dataTransferObject;
        }

        internal void RestoreData(SettingsDTO loadedData)
        {
            if (loadedData == null)
            {
                return;
            }
            if (SettingsDataRepair.FillMissingParts(loadedData))
            {
                SettingsLog.Warning("[Settings] The saved Settings had missing parts (damaged or hand-edited file). Settings found there were loaded; the rest keep their Defaults, and the next save writes a whole file.");
            }
            lastLoadedData = loadedData;

            // Reading the save raises Changed on every Setting; that is not a change the player made, so no save.
            isRestoringFromSave = true;
            try
            {
                foreach (ISettingBackend setting in catalog.All)
                {
                    // One Setting that throws must not stop the others: the next save would overwrite their saved values.
                    try
                    {
                        setting.LoadFromSaveData(loadedData);
                        setting.ApplyLogicInstantly();
                    }
                    catch (Exception exception)
                    {
                        SettingsLog.Error($"[Settings] {setting.GetType().Name} failed while loading the saved value, so it keeps its Default. Fix its Apply method. {exception}");
                    }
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
            // Reset to Defaults asks for its one save itself, after every Setting changed.
            if (isResettingToDefaults == false)
            {
                requestSave?.Invoke();
            }
        }
    }
}
