using System.Collections.Generic;
using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// The game's list of Settings, grouped by Category. Each game keeps its own Registry in its Assets and puts it in
    /// Player Settings' Preloaded Assets, where the Settings Manager finds it before the first scene.
    /// </summary>
    [CreateAssetMenu(fileName = "SettingsRegistry", menuName = "Settings/Settings Registry")]
    public class SettingsRegistry : ScriptableObject
    {
        internal const string DefaultSaveId = "Settings";

        public List<SettingsCategoryGroup> AllSettingsList = new List<SettingsCategoryGroup>();

        [Tooltip("The name the Settings are saved under in the Settings save file. Change it only to keep reading saves an older version of the game wrote under another name.")]
        [SerializeField] string saveId = DefaultSaveId;

        [Header("Menu navigation")]
        [Tooltip("On: holding Up or Down (keyboard arrows or D-pad) keeps moving through the menu's rows, faster the longer it is held. Off: one press moves one row.")]
        [SerializeField] bool holdToRepeat = true;

        [Tooltip("On: moving Down from the last row goes to the first row, and Up from the first goes to the last. Off: it stops at the ends.")]
        [SerializeField] bool wrapRows = true;

        [Tooltip("On: long tabs group their Rows under small subheadings (for example Quality, Anti-aliasing and Upscaling in Graphics). Off: one plain list.")]
        [SerializeField] bool showSubheadings = true;

        /// <summary>Whether tabs group their Rows under subheadings.</summary>
        public bool ShowSubheadings
        {
            get { return showSubheadings; }
        }

        /// <summary>Whether holding Up or Down keeps moving through the menu's rows.</summary>
        public bool HoldToRepeat
        {
            get { return holdToRepeat; }
        }

        /// <summary>Whether moving past the last or first row wraps to the other end.</summary>
        public bool WrapRows
        {
            get { return wrapRows; }
        }

        internal string SaveId
        {
            get
            {
                if (string.IsNullOrEmpty(saveId))
                {
                    return DefaultSaveId;
                }
                return saveId;
            }
        }
    }
}
