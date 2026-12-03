using System.Collections.Generic;
using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>The game's list of Settings, grouped by Category. Each game keeps its own Registry in its Assets.</summary>
    [CreateAssetMenu(fileName = "SettingsRegistry", menuName = "Settings/Settings Registry")]
    public class SettingsRegistry : ScriptableObject
    {
        public List<SettingsCategoryGroup> AllSettingsList = new List<SettingsCategoryGroup>();
    }
}
