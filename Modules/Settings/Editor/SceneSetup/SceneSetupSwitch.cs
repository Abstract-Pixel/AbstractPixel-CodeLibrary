using System.IO;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The "Set up scenes on save" tick. It is kept per project in a file under ProjectSettings, so the team shares it
    /// through git. Off until someone turns it on.
    /// </summary>
    internal static class SceneSetupSwitch
    {
        internal const string DEFAULT_PATH = "ProjectSettings/AbstractPixelSettingsSceneSetup.json";

        [System.Serializable]
        private class Stored
        {
            public bool setUpOnSave;
        }

        internal static bool SetUpOnSave
        {
            get => IsOn(DEFAULT_PATH);
            set
            {
                Set(DEFAULT_PATH, value);
                ActionNotes.Show(ActionNoteKind.SetUpOnSaveSwitch, NoteFor(value));
            }
        }

        private static string NoteFor(bool isOn)
        {
            if (isOn)
            {
                return "Set up scenes on save: ON. Saving a scene now adds the parts Settings needs.";
            }
            return "Set up scenes on save: OFF. Saving a scene no longer adds anything.";
        }

        internal static bool IsOn(string path)
        {
            if (!File.Exists(path))
            {
                return false;
            }
            Stored stored = JsonUtility.FromJson<Stored>(File.ReadAllText(path));
            return stored != null && stored.setUpOnSave;
        }

        internal static void Set(string path, bool isOn)
        {
            Stored stored = new Stored();
            stored.setUpOnSave = isOn;
            File.WriteAllText(path, JsonUtility.ToJson(stored, true));
        }

        internal static void Delete(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
