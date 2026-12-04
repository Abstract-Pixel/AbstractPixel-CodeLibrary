using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AbstractPixel.Settings
{
    /// <summary>A slider Row for an <see cref="IntSliderSetting"/>: the slider moves in whole numbers only.</summary>
    public class IntSettingUISlider : AbstractSettingUI<int>
    {
        [Header("UI References")]
        [SerializeField] private TMP_Text settingTextName;
        [SerializeField] private Slider targetSlider;
        [SerializeField] private TMP_Text settingValueText;

        protected override void OnStart()
        {
            if (targetSlider == null)
            {
                return;
            }
            targetSlider.wholeNumbers = true;
            if (liveBindedSetting is IntSliderSetting sliderSetting)
            {
                targetSlider.minValue = sliderSetting.MinValue;
                targetSlider.maxValue = sliderSetting.MaxValue;
                ShowBackendValue(liveBindedSetting.CurrentValue);
            }
            targetSlider.onValueChanged.AddListener(OnUserChangedSlider);
        }

        protected override void WhenOnDestroy()
        {
            if (targetSlider != null)
            {
                targetSlider.onValueChanged.RemoveListener(OnUserChangedSlider);
            }
        }

        private void OnUserChangedSlider(float newValue)
        {
            int wholeValue = Mathf.RoundToInt(newValue);
            PushValueToBackend(wholeValue);
            ShowValueText(wholeValue);
        }

        protected override void ShowBackendValue(int backendValue)
        {
            if (targetSlider != null)
            {
                targetSlider.SetValueWithoutNotify(backendValue);
            }
            ShowValueText(backendValue);
        }

        protected override void UpdateUIInteractableState(bool isActive)
        {
            if (targetSlider != null)
            {
                targetSlider.interactable = isActive;
            }
        }

        protected override void UpdateMetadataVisuals(SettingMetadata metadata)
        {
            if (settingTextName != null)
            {
                settingTextName.text = metadata.DisplayName;
            }
        }

        private void ShowValueText(int value)
        {
            if (settingValueText != null)
            {
                settingValueText.text = value.ToString();
            }
        }
    }
}
