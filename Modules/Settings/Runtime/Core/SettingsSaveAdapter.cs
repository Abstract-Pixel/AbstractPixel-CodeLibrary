using System;
using AbstractPixel.SaveSystem;
using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// The only place Settings calls the save system (v2). The manager's Settings go into the Settings save file under
    /// the Registry's Save ID; the debug toolbar edits that same file through here.
    /// </summary>
    internal sealed class SettingsSaveAdapter : ISavable<SettingsDTO, SaveFiles.Settings>
    {
        readonly SettingsManager manager;

        internal SettingsSaveAdapter(SettingsManager manager)
        {
            this.manager = manager;
        }

        /// <summary>
        /// Starts the save system if it has not started yet (Unity does not promise which starts first), then
        /// registers. When the Settings file holds saved Settings, the manager gets them back inside this call.
        /// </summary>
        internal void RegisterAndRestore(string saveId)
        {
            SaveStartup.EnsureStarted();
            SaveActions.Register(this, saveId);
        }

        internal void Unregister()
        {
            SaveActions.Unregister(this);
        }

        internal static void SaveSettingsFile()
        {
            SaveActions.Save<SaveFiles.Settings>();
        }

        public SettingsDTO CaptureData()
        {
            return manager.CaptureData();
        }

        public void RestoreData(SettingsDTO loadedData)
        {
            manager.RestoreData(loadedData);
        }

        // ------------------------------------------------------------------------------------------------------
        // The debug toolbar's file actions: edit the saved Settings file directly, outside Play mode too.
        // ------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Reads the saved Settings file, lets <paramref name="editSettings"/> change the Settings data in it, and
        /// writes it back. Returns false, with a warning saying why, when there is no file or no Settings data yet.
        /// </summary>
        internal static bool EditSavedSettingsFile(Action<SettingsDTO> editSettings)
        {
            if (SaveStorage.ReadText<SaveFiles.Settings>(out string _) == false)
            {
                Debug.LogWarning("[Settings] The saved Settings file could not be read. If no error above says why, run the game and change a Setting once to create it.");
                return false;
            }

            bool edited = SaveStorage.EditSavedObject<SaveFiles.Settings, SettingsDTO>(settingsData =>
            {
                if (IsSettingsData(settingsData) == false)
                {
                    return false;
                }
                editSettings.Invoke(settingsData);
                return true;
            });
            if (edited)
            {
                return true;
            }

            Debug.LogWarning($"[Settings] The Settings file at '{SaveStorage.GetFilePath<SaveFiles.Settings>()}' holds no Settings data yet. Run the game and change a Setting once to create it.");
            return false;
        }

        // Another saved object could share the Settings file, so an entry that isn't Settings data is skipped, not an error.
        static bool IsSettingsData(SettingsDTO settingsData)
        {
            return settingsData.FloatSettings != null && settingsData.IntegerSettings != null;
        }
    }
}
