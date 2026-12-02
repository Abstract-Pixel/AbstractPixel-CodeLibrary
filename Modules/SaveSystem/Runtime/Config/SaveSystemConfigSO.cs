using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace AbstractPixel.SaveSystem
{
    /// <summary>
    /// The save system config: the one settings asset for the save system. It can be in any folder under Assets; the library keeps it in Player Settings > Preloaded Assets.
    /// It is the source of truth for folders, file type, the save file list and game profile names.
    /// The menu Tools > External Project Tools > Save System > Create Config makes it, in Assets/Settings/SaveSystem.
    /// </summary>
    [SaveSystemHelp("api/SaveSystemConfigSO.html")]
    public class SaveSystemConfigSO : ScriptableObject
    {
        [field: SerializeField, Tooltip("Save into a folder inside the project instead of the player's save folder, so you can read the files while you work.")]
        public bool UseDebugPath { get; private set; } = false;

        [field: SerializeField, Tooltip("How many characters a game profile's folder name has.")]
        public int GameProfileGuidLength { get; private set; } = 6;

        [field: SerializeField, Tooltip("The name every new game profile gets, followed by its game profile number, such as \"Game Profile 2\".")]
        public string DefaultGameProfileName { get; private set; } = "Game Profile";

        [field: SerializeField, Tooltip("AutoSetUp opens the last game profile, or makes one, before the first scene. Manual waits for your game profile list screen.")]
        public SaveStartupPolicy StartupPolicy { get; private set; } = SaveStartupPolicy.AutoSetUp;

        [field: SerializeField, Tooltip("The file type save files are written as.")]
        public FileExtension PrimaryFileExtension { get; private set; } = FileExtension.json;

        [field: SerializeField, Tooltip("How save files are written when you press Play in the Editor. Readable is indented so you can open and read them. Compact is one short line.")]
        public SaveFileFormat EditorFileFormat { get; private set; } = SaveFileFormat.Readable;

        // The old single "FileFormat" field becomes this one. An old Auto (0) is read as the default, Compact.
        [field: SerializeField, FormerlySerializedAs("<FileFormat>k__BackingField"), Tooltip("How save files are written in any build, development or release. Compact is one short line and is best for players. Readable is indented, for looking at a build's files.")]
        public SaveFileFormat BuildFileFormat { get; private set; } = SaveFileFormat.Compact;

        /// <summary>The format to write now: the Editor setting inside the Editor, the build setting in any build.</summary>
        public SaveFileFormat FileFormat => GetFileFormat(Application.isEditor);

        internal SaveFileFormat GetFileFormat(bool isEditor)
        {
            if (isEditor)
            {
                bool isEditorSet = EditorFileFormat == SaveFileFormat.Readable || EditorFileFormat == SaveFileFormat.Compact;
                return isEditorSet ? EditorFileFormat : SaveFileFormat.Readable;
            }
            bool isBuildSet = BuildFileFormat == SaveFileFormat.Readable || BuildFileFormat == SaveFileFormat.Compact;
            return isBuildSet ? BuildFileFormat : SaveFileFormat.Compact;
        }

        [field: SerializeField, Tooltip("Save every save file when the game quits.")]
        public bool SaveOnQuit { get; private set; } = false;

        [field: SerializeField, Tooltip("Save every save file when the game loses focus, for example when a phone player switches apps.")]
        public bool SaveOnFocusLoss { get; private set; } = false;

        [field: SerializeField, Tooltip("Save every save file when a scene unloads, for example right before the next level loads.")]
        public bool SaveOnSceneUnload { get; private set; } = false;

        [field: SerializeField, Tooltip("Save every save file every this many minutes while the game runs. 0 turns autosave off.")]
        public float AutosaveIntervalMinutes { get; private set; } = 0f;

        [SerializeField, Tooltip("Where the editor writes GameSaveFiles.cs, the class for each game save file in the list below.")]
        string gameSaveFilesScriptPath = DefaultGameSaveFilesScriptPath;

        [SerializeField, FormerlySerializedAs("categoryDefinitionList")]
        List<SaveFileDefinition> saveFileList = new List<SaveFileDefinition>();

        // The class full names of default rows (Scene, Settings, Input, Achievements, a module's row) the owner
        // removed and applied with Update save file classes, so the editor doesn't put them back.
        [SerializeField, HideInInspector]
        List<string> removedDefaultSaveFiles = new List<string>();

        // The class full names of default rows this list has had, so taking one out counts as removing it, while a
        // default it never had (a brand-new config, a module just installed) is only missing and gets added.
        [SerializeField, HideInInspector]
        List<string> knownDefaultSaveFiles = new List<string>();

        internal const string DefaultGameSaveFilesScriptPath = "Assets/SaveSystem/GameSaveFiles.cs";

        /// <summary>The save file list: one row per save file, with its name, save location and Backup box.</summary>
        internal IReadOnlyList<SaveFileDefinition> SaveFileList => saveFileList;

        /// <summary>Where the editor writes GameSaveFiles.cs.</summary>
        public string GameSaveFilesScriptPath
        {
            get
            {
                bool hasPath = !string.IsNullOrEmpty(gameSaveFilesScriptPath);
                if (!hasPath)
                {
                    return DefaultGameSaveFilesScriptPath;
                }
                return gameSaveFilesScriptPath;
            }
        }

        /// <summary>The list itself, for the editor tools that add rows and write GameSaveFiles.cs.</summary>
        internal List<SaveFileDefinition> EditableSaveFileList
        {
            get
            {
                if (saveFileList == null)
                {
                    saveFileList = new List<SaveFileDefinition>();
                }
                return saveFileList;
            }
        }

        /// <summary>Default rows the owner removed, by class full name. They have no row, so nothing saves to them.</summary>
        internal IReadOnlyList<string> RemovedDefaultSaveFiles => EditableRemovedDefaultSaveFiles;

        internal List<string> EditableRemovedDefaultSaveFiles
        {
            get
            {
                if (removedDefaultSaveFiles == null)
                {
                    removedDefaultSaveFiles = new List<string>();
                }
                return removedDefaultSaveFiles;
            }
        }

        /// <summary>Default rows this list has had, by class full name. Editor bookkeeping only.</summary>
        internal List<string> EditableKnownDefaultSaveFiles
        {
            get
            {
                if (knownDefaultSaveFiles == null)
                {
                    knownDefaultSaveFiles = new List<string>();
                }
                return knownDefaultSaveFiles;
            }
        }

        /// <summary>Replaces the whole save file list. Tests use this to build a config in code.</summary>
        internal void ReplaceSaveFileList(IEnumerable<SaveFileDefinition> rows)
        {
            saveFileList = new List<SaveFileDefinition>(rows);
        }

#if UNITY_EDITOR
        void OnValidate()
        {
            // A row gets its storage name once, from its name, so renaming it later keeps old data readable. Only a
            // row with a class can have saved data. A row still being typed has none yet; the inspector applies every
            // keystroke, so fixing its storage name now would keep the first letter. Update save file classes gives
            // it one when it writes its class.
            foreach (SaveFileDefinition row in EditableSaveFileList)
            {
                bool needsStorageName = row != null
                    && string.IsNullOrEmpty(row.StorageName)
                    && !string.IsNullOrEmpty(row.Name)
                    && !string.IsNullOrEmpty(row.ClassFullName);
                if (needsStorageName)
                {
                    row.StorageName = row.Name;
                }
            }
        }
#endif
    }
}
