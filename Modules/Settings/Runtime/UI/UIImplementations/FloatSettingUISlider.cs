using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace AbstractPixel.Settings
{
    public class FloatSettingUISlider : AbstractSettingUI<float>
    {
        [Header("UI References")]
        [SerializeField] private TMP_Text settingTextName;
        [SerializeField] private Slider targetSlider;
        [SerializeField] private TMP_Text settingValueText;

        [Header("Text Formatting")]
        [SerializeField] private string DISPLAY_TEXT_PREFIX = "%";
        [SerializeField] private bool showValueTextAsInt = true;

        protected override void OnStart()
        {
            if (liveBindedSetting is FloatSliderSetting sliderSetting)
            {
                targetSlider.minValue = sliderSetting.MinValue;
                targetSlider.maxValue = sliderSetting.MaxValue;

                if (targetSlider is AcceleratingSlider acceleratingSlider)
                {
                    acceleratingSlider.ConfigureStep(sliderSetting.NavigationStep);
                }

                targetSlider.SetValueWithoutNotify(liveBindedSetting.CurrentValue);
                ShowDisplayValue(liveBindedSetting.CurrentValue);
                targetSlider.onValueChanged.AddListener(OnUserChangedSlider);
            }
        }

        protected override void WhenOnDestroy()
        {
            targetSlider.onValueChanged.RemoveListener(OnUserChangedSlider);
        }

        // =========================================================
        // DATA FLOW: FRONTEND -> BACKEND
        // =========================================================

        private void OnUserChangedSlider(float newValue)
        {
            PushValueToBackend(newValue);
            ShowDisplayValue(newValue);
        }

        // =========================================================
        // DATA FLOW: BACKEND -> FRONTEND
        // =========================================================

        protected override void ShowBackendValue(float backendValue)
        {
            targetSlider.SetValueWithoutNotify(backendValue);
            ShowDisplayValue(backendValue);
        }

        protected override void UpdateUIInteractableState(bool isActive)
        {
            // If a dependency fails, we grey out the whole slider
            targetSlider.interactable = isActive;
        }

        protected override void UpdateMetadataVisuals(SettingMetadata metadata)
        {
            if (settingTextName != null)
            {
                settingTextName.text = metadata.DisplayName;
            }
        }

        // =========================================================
        // DISPLAY VALUE CONVERSION LOGIC
        // =========================================================

        private void ShowDisplayValue(float backendValue)
        {
            if (settingValueText == null)
            {
                return;
            }

            if (liveBindedSetting is FloatSliderSetting sliderSetting)
            {
                float displayValue = sliderSetting.DisplayValueFor(backendValue);

                string formattedText = showValueTextAsInt
                                                   ? displayValue.ToString("0")   // Formats as an int (no decimals)
                                                   : displayValue.ToString("0.0");  // Formats to one decimal digit


                settingValueText.text = formattedText + DISPLAY_TEXT_PREFIX;
            }
        }
    }
}