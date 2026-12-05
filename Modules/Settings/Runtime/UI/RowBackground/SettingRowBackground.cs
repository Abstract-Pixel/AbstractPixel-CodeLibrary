using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace AbstractPixel.Settings
{
    // Colours the background behind a whole Setting Row: hovered by the mouse, selected by keyboard or controller
    // (the Row's slider, toggle or dropdown is selected), and pressed. It is not a Selectable itself, because a second
    // Selectable on the Row would become its own stop for arrow keys and the D-pad.
    // To restyle: change the sprite of the Row Background Image and the four colours here. No code needed.
    [DisallowMultipleComponent]
    public class SettingRowBackground : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Tooltip("The Image behind the whole Row. Its sprite is the Row's background shape.")]
        [SerializeField] private Image rowBackground;

        [Tooltip("Normal, Highlighted (mouse over), Pressed and Selected (keyboard or controller) colours, like a Button. " +
                 "Disabled is not used.")]
        [SerializeField] private ColorBlock colors = CreateDefaultColors();

        private bool isPointerOver = false;
        private Color lastAppliedColor = Color.clear;

        private void OnEnable()
        {
            isPointerOver = false;
            ApplyColor(colors.normalColor, true);
        }

        public void OnPointerEnter(PointerEventData _eventData)
        {
            isPointerOver = true;
        }

        public void OnPointerExit(PointerEventData _eventData)
        {
            isPointerOver = false;
        }

        private void Update()
        {
            ApplyColor(PickColor(), false);
        }

        private Color PickColor()
        {
            if (isPointerOver && IsPointerPressed())
            {
                return colors.pressedColor;
            }

            if (isPointerOver)
            {
                return colors.highlightedColor;
            }

            if (IsSelectionInsideRow())
            {
                return colors.selectedColor;
            }

            return colors.normalColor;
        }

        private static bool IsPointerPressed()
        {
            Pointer pointer = Pointer.current;
            return pointer != null && pointer.press.isPressed;
        }

        private bool IsSelectionInsideRow()
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return false;
            }

            GameObject selected = eventSystem.currentSelectedGameObject;
            return selected != null && selected.transform.IsChildOf(transform);
        }

        private void ApplyColor(Color _color, bool _isInstant)
        {
            if (rowBackground == null)
            {
                return;
            }

            if (_color == lastAppliedColor && _isInstant == false)
            {
                return;
            }

            lastAppliedColor = _color;
            Color tinted = _color * colors.colorMultiplier;
            float duration = _isInstant ? 0.0f : colors.fadeDuration;
            rowBackground.CrossFadeColor(tinted, duration, true, true);
        }

        private static ColorBlock CreateDefaultColors()
        {
            ColorBlock defaultColors = ColorBlock.defaultColorBlock;
            defaultColors.normalColor = new Color(1.0f, 1.0f, 1.0f, 0.04f);
            defaultColors.highlightedColor = new Color(1.0f, 1.0f, 1.0f, 0.14f);
            defaultColors.selectedColor = new Color(1.0f, 1.0f, 1.0f, 0.14f);
            defaultColors.pressedColor = new Color(1.0f, 1.0f, 1.0f, 0.28f);
            return defaultColors;
        }
    }
}
