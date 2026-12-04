using AbstractPixel.Core;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace AbstractPixel.Settings
{
    [RequireComponent(typeof(PointerSettingDescriptionTrigger))]
    public abstract class AbstractSettingUI<TValue> : MonoBehaviour, ISettingUIBinding
    {
        [SerializeField, ReadOnly(true)] private bool renameAutomatically = true;
        [Header("Backend Connection")]
        [Tooltip("Select the exact setting this UI element controls (e.g., MasterVolumeSetting)")]
        [SerializeField]
        private PolymorphicType<BaseSetting<TValue>> targetSetting;

        protected BaseSetting<TValue> liveBindedSetting;

        // Assembly-Internal interface implementation
        public ISettingBackend BoundSetting => liveBindedSetting;
        private void OnValidate()
        {
#if UNITY_EDITOR
            if (PrefabStageUtility.GetCurrentPrefabStage() == null)
            {
                // A Row added by script has no target yet until Unity first serializes it.
                if (targetSetting != null && targetSetting.TBaseType != null && renameAutomatically)
                {
                    gameObject.name = $"[{targetSetting.TClassName}]";
                }
            }
#endif
        }


        protected void Start()
        {
            BindToBackendSetting();
            OnStart();
        }

        protected abstract void OnStart();

        private void BindToBackendSetting()
        {
            ISettingBackend resolvedBackend = SettingsActions.Get(targetSetting.TBaseType);
            liveBindedSetting = resolvedBackend as BaseSetting<TValue>;

            if (liveBindedSetting == null)
            {
                SettingsLog.Error($"[Settings UI] Could not bind {gameObject.name} to {targetSetting.TClassName}. Add it to the Settings Registry, or remove this row.");
                return;
            }

            liveBindedSetting.OnValueChanged += HandleBackendValueChanged;
            liveBindedSetting.AvailabilityChanged += HandleAvailabilityChanged;
            SettingsActions.OnSettingsLoaded += RefreshUI;

            RefreshUI();
        }

        protected void OnDestroy()
        {
            WhenOnDestroy();

            if (liveBindedSetting != null)
            {
                liveBindedSetting.OnValueChanged -= HandleBackendValueChanged;
                liveBindedSetting.AvailabilityChanged -= HandleAvailabilityChanged;
            }

            SettingsActions.OnSettingsLoaded -= RefreshUI;
        }

        protected abstract void WhenOnDestroy();

        // =========================================================
        // DATA FLOW: BACKEND -> FRONTEND
        // =========================================================

        private void HandleBackendValueChanged(TValue _newValue)
        {
            ShowBackendValue(_newValue);
        }

        private void HandleAvailabilityChanged(bool _isAvailable)
        {
            UpdateUIInteractableState(_isAvailable);
        }

        public void RefreshUI()
        {
            if (liveBindedSetting != null)
            {
                ShowBackendValue(liveBindedSetting.CurrentValue);
                UpdateUIInteractableState(liveBindedSetting.IsAvailable);
                UpdateMetadataVisuals(liveBindedSetting.Metadata);
            }
        }

        // =========================================================
        // DATA FLOW: FRONTEND -> BACKEND
        // =========================================================

        protected void PushValueToBackend(TValue _newValue)
        {
            if (liveBindedSetting != null)
            {
                // The one change path: applies, re-checks rules, updates every Row and asks the Settings Manager to save.
                SettingsActions.Set(liveBindedSetting, _newValue);
            }
        }

        // =========================================================
        // ABSTRACT METHODS
        // =========================================================

        protected abstract void ShowBackendValue(TValue _backendValue);
        protected abstract void UpdateUIInteractableState(bool _isAvailable);
        protected virtual void UpdateMetadataVisuals(SettingMetadata _metadata) { }
    }
}