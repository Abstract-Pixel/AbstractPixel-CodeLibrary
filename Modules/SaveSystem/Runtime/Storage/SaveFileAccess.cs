using System;
using UnityEngine;

namespace AbstractPixel.SaveSystem
{
    /// <summary>
    /// Reads and writes whole save files as text for one config and one storage. A running save system has one;
    /// with none running, such as in editor tools, <see cref="Find"/> builds one from the config in Resources.
    /// <see cref="SaveStorage"/> is the public way in.
    /// </summary>
    internal sealed class SaveFileAccess
    {
        readonly SaveFileLookup saveFiles;
        readonly SaveFileAddresses addresses;
        readonly IDataStorageService storage;
        readonly SaveFileStore store;

        public GameProfileList GameProfiles { get; }

        /// <summary>
        /// Raised with the storage key after a write or delete, so a running session drops its old copy of that file
        /// and restores its registered objects from the new text.
        /// </summary>
        public event Action<string> FileChanged;

        public SaveFileAccess(SaveFileLookup saveFiles, SaveFileAddresses addresses, IDataStorageService storage, SaveFileStore store, GameProfileList gameProfiles)
        {
            this.saveFiles = saveFiles;
            this.addresses = addresses;
            this.storage = storage;
            this.store = store;
            GameProfiles = gameProfiles;
        }

        /// <summary>Builds every part from the config alone, for use when no save system is running.</summary>
        public static SaveFileAccess FromConfig(SaveSystemConfigSO config, IDataStorageService storage)
        {
            SaveFileStore store = new SaveFileStore(storage, new SaveJson(config.FileFormat, Debug.isDebugBuild));
            SaveProfileManager profileManager = new SaveProfileManager(store, storage, config.GameProfileGuidLength, config.DefaultGameProfileName);
            SaveFileLookup saveFiles = new SaveFileLookup(config);
            SaveFileAddresses addresses = new SaveFileAddresses(saveFiles, profileManager);
            return new SaveFileAccess(saveFiles, addresses, storage, store, new GameProfileList(profileManager));
        }

        /// <summary>The running save system's access, or one built from the config in Resources. Null, with one error, when there is no config.</summary>
        public static SaveFileAccess Find()
        {
            SaveSession session = SaveActions.Session;
            if (session != null)
            {
                return session.FileAccess;
            }

            SaveSystemConfigSO config = Resources.Load<SaveSystemConfigSO>(SaveSystemConfigName.ResourceName);
            if (config == null)
            {
                SaveLog.Error($"[SaveSystem] SaveStorage found no save system config, so it did nothing. Create one with {SaveSystemConfigName.CreateConfigMenuPath}.");
                return null;
            }
            return FromConfig(config, new DiskStorageService(config));
        }

        public bool ReadText(Type saveFileClass, SaveFileTarget target, out string json)
        {
            json = null;
            return TryGetAddress(saveFileClass, target, nameof(SaveStorage.ReadText), out SaveFileAddress address)
                && store.TryReadText<SaveFileData>(address.Key, out json, address.KeepsBackup);
        }

        public bool WriteText(Type saveFileClass, SaveFileTarget target, string json)
        {
            bool written = TryGetAddress(saveFileClass, target, nameof(SaveStorage.WriteText), out SaveFileAddress address)
                && store.WriteText<SaveFileData>(address.Key, json, address.KeepsBackup);
            if (written)
            {
                FileChanged?.Invoke(address.Key);
            }
            return written;
        }

        /// <summary>Deletes the save file and its backup, so a later read doesn't load the backup as if the file were missing.</summary>
        public bool Delete(Type saveFileClass, SaveFileTarget target)
        {
            bool deleted = TryGetAddress(saveFileClass, target, nameof(SaveStorage.Delete), out SaveFileAddress address)
                && store.Delete(address.Key);
            if (deleted)
            {
                FileChanged?.Invoke(address.Key);
            }
            return deleted;
        }

        /// <summary>The file's full path on disk, or null when the save system keeps files in memory (tests).</summary>
        public string GetFilePath(Type saveFileClass, SaveFileTarget target, string methodName)
        {
            DiskStorageService disk = storage as DiskStorageService;
            bool hasAddress = TryGetAddress(saveFileClass, target, methodName, out SaveFileAddress address);
            if (disk == null || !hasAddress)
            {
                return null;
            }
            return disk.GetFilePath(address.Key);
        }

        // A wrong combination logs the address module's error, named after the call, and nothing is read or written.
        bool TryGetAddress(Type saveFileClass, SaveFileTarget target, string methodName, out SaveFileAddress address)
        {
            address = default;
            if (!saveFiles.TryGetDefinition(saveFileClass, out SaveFileDefinition definition))
            {
                return false;
            }
            if (addresses.TryGetAddress(definition, target, out address, out string problem))
            {
                return true;
            }
            SaveLog.Error($"[SaveSystem] SaveStorage.{methodName}<{saveFileClass.Name}>: {problem}");
            return false;
        }
    }
}
