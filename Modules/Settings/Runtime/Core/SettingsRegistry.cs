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
