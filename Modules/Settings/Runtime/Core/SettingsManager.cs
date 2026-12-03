using System;
using System.Collections.Generic;
using UnityEngine;
using AbstractPixel.Core;
using AbstractPixel.SaveSystem;

namespace AbstractPixel.Settings
{
    public class SettingsManager : PersistentSingleton<SettingsManager>, ISavable<SettingsDTO, SaveFiles.Settings>
    {
        [SerializeField] private SettingsRegistry activeRegistry;

        private SettingsCatalog catalog;
        private bool hasRestoredFromSave = false;

        public new static SettingsManager Instance
        {
            get
            {
                if (instance == null && !isApplicationQuitting)
                {
                    instance = FindAnyObjectByType<SettingsManager>(FindObjectsInactive.Include);
                }
                return instance;
            }
        }

        // Built on first use, not in Awake: the Savable Bridge, the Graphics Preset and game scripts can ask for a
        // Setting before this Awake runs.
        private SettingsCatalog Catalog
        {
            get
            {
                if (catalog == null)
                {
                    catalog = SettingsCatalog.Build(activeRegistry);
                    catalog.InitializeAll();
                }
                return catalog;
            }
        }

        // The Savable Bridge's Start runs first (execution order -10000) and restores the save if one can be read.
        private void Start()
        {
            if (hasRestoredFromSave == true)
            {
                return;
            }

            ApplyDefaultsBecauseNothingWasRestored();
        }

        private void ApplyDefaultsBecauseNothingWasRestored()
        {
            foreach (ISettingBackend setting in Catalog.All)
            {
                setting.ApplyDefaultWithoutSave();
            }

            ReevaluateAllDependencies();
            SettingsActions.RaiseSettingsLoaded();
        }

        public ISettingBackend GetSetting(Type requestedType)
        {
            return Catalog.Find(requestedType);
        }

        public void ApplyAllSettings()
        {
            foreach (ISettingBackend setting in Catalog.All)
            {
                setting.ApplySettingLogic();
            }
        }

        public void ReevaluateAllDependencies()
        {
            foreach (ISettingBackend setting in Catalog.All)
            {
                setting.EvaluateDependencies();
            }
        }

        // --- ISavable Implementation ---

        public SettingsDTO CaptureData()
        {
            SettingsDTO dataTransferObject = new SettingsDTO();

            foreach (ISettingBackend setting in Catalog.All)
            {
                setting.SaveToDataTransferObject(dataTransferObject);
            }

            return dataTransferObject;
        }

        public void RestoreData(SettingsDTO _loadedData)
        {
            if (_loadedData == null)
            {
                return;
            }

            hasRestoredFromSave = true;

            foreach (ISettingBackend setting in Catalog.All)
            {
                setting.LoadFromDataTransferObject(_loadedData);
                setting.ApplySettingLogicInstantly();
            }
            ReevaluateAllDependencies();
            SettingsActions.RaiseSettingsLoaded();
        }
    }
}