using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Put on a Button inside a settings tab: clicking it puts every Setting of that tab's Category back to its
    /// Default, applies and saves. It also shows hover and press colours, and tells the description panel what it does.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class ResetCategoryButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Tooltip("The Category whose Settings go back to their Defaults.")]
        [SerializeField]
        private SettingCategory category;

        [Tooltip("Shown in the description panel while this button is selected or hovered.")]
        [TextArea(2, 3)]
        [SerializeField]
        private string description = "Resets every Setting on this tab to its default.";

        private Button button;

        /// <summary>The name and text the description panel shows for this button.</summary>
        internal SettingMetadata DescriptionMetadata
        {
            get
            {
                SettingMetadata metadata = new SettingMetadata();
                metadata.DisplayName = "Reset this tab";
                metadata.Description = description;
                return metadata;
            }
        }

        private void Awake()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(ResetCategory);
            AddFeedbackColorsIfMissing();
        }

        private void OnDestroy()
        {
            button.onClick.RemoveListener(ResetCategory);
        }

        public void OnPointerEnter(PointerEventData _eventData)
        {
            if (SettingDescriptionPanel.CurrentMouseTriggerMode.HasFlag(MouseTriggerMode.OnHover))
            {
                SettingUIFocusEvents.RaiseFocusGained(new SettingFocusPayload(DescriptionMetadata));
            }
        }

        public void OnPointerExit(PointerEventData _eventData)
        {
            if (SettingDescriptionPanel.CurrentMouseTriggerMode == MouseTriggerMode.OnHover)
            {
                SettingUIFocusEvents.RaiseFocusCleared();
            }
        }

        private void ResetCategory()
        {
            SettingsActions.ResetToDefaults(category);
        }

        // A Button with no transition, or with hover and press colours that barely differ from normal, shows no feedback.
        // Then give it clear colours. A developer who set clearly different colours keeps them.
        private void AddFeedbackColorsIfMissing()
        {
            if (button.targetGraphic == null)
            {
                return;
            }

            bool hasFeedback = button.transition == Selectable.Transition.ColorTint &&
                               ColorDistance(button.colors.normalColor, button.colors.highlightedColor) > 0.15f &&
                               ColorDistance(button.colors.normalColor, button.colors.pressedColor) > 0.15f;
            if (hasFeedback)
            {
                return;
            }

            // A Color Tint multiplies the graphic's own colour, so a dark graphic (the menu's is black at 40%) can
            // never get lighter. Keep the look the graphic had as the resting colour, make the graphic white, and let
            // the block carry the real colours: hover and press then really change.
            Color resting = button.targetGraphic.color;
            button.targetGraphic.color = Color.white;
            button.transition = Selectable.Transition.ColorTint;
            ColorBlock colors = ColorBlock.defaultColorBlock;
            colors.normalColor = resting;
            colors.highlightedColor = LiftTowardWhite(resting, 0.22f, 0.25f);
            colors.selectedColor = LiftTowardWhite(resting, 0.16f, 0.2f);
            colors.pressedColor = LiftTowardWhite(resting, 0.42f, 0.45f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;
        }

        // Mixes some white into the colour and raises its opacity, so the change shows on dark and light looks alike.
        private static Color LiftTowardWhite(Color _color, float _whiteAmount, float _extraOpacity)
        {
            Color lifted = Color.Lerp(_color, Color.white, _whiteAmount);
            lifted.a = Mathf.Clamp01(_color.a + _extraOpacity);
            return lifted;
        }

        private static float ColorDistance(Color _first, Color _second)
        {
            return Mathf.Abs(_first.r - _second.r) + Mathf.Abs(_first.g - _second.g) +
                   Mathf.Abs(_first.b - _second.b) + Mathf.Abs(_first.a - _second.a);
        }
    }
}
