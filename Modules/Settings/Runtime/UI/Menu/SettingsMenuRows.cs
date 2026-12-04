using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// The menu's Row slots: one Row prefab per Row type. Fill Rows (a button on each tab panel) copies these to make
    /// one Row per Setting. Create Settings points the slots at the game's own Row copies. It does not open or close the menu.
    /// </summary>
    public class SettingsMenuRows : MonoBehaviour
    {
        [Tooltip("Row for a float slider Setting (volume, render scale).")]
        [SerializeField] private FloatSettingUISlider floatSliderRow;
        [Tooltip("Row for a whole-number slider Setting.")]
        [SerializeField] private IntSettingUISlider intSliderRow;
        [Tooltip("Row for a Setting that picks one entry from a list (resolution, quality).")]
        [SerializeField] private DropdownSettingUI dropdownRow;
        [Tooltip("Row for an on/off Setting.")]
        [SerializeField] private BoolSettingUI toggleRow;

        public FloatSettingUISlider FloatSliderRow => floatSliderRow;
        public IntSettingUISlider IntSliderRow => intSliderRow;
        public DropdownSettingUI DropdownRow => dropdownRow;
        public BoolSettingUI ToggleRow => toggleRow;
    }
}
