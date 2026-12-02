using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace AbstractPixel.SaveSystem
{
    /// <summary>
    /// The saved data read from disk, kept in memory by key and save ID. Data stays here after a restore,
    /// so saving merges new captures into it and never erases objects that aren't loaded right now.
    /// </summary>
    internal sealed class LoadedSaveData
    {
        // One save file's contents, and whether they changed since the last write.
        sealed class LoadedFile
        {
            public SaveFileData Data;
            public bool Changed;
            public bool KeepsBackup;

            // The stored text read back as a save file, or there was none, so a save can write over it without
            // reading it again. False after loading from the backup, until the first successful write.
            public bool StoredTextIsChecked;

            // Save IDs whose stored data failed to restore. Their object never got that data, so capturing it would
            // write new-game values over the player's progress. Dropping the file (a reload) clears this.
            public readonly HashSet<string> SaveIdsThatFailedToRestore = new HashSet<string>();
        }

        readonly SaveFileStore store;
        readonly SaveJson serializer;
        readonly DataUpgrades dataUpgrades;
        readonly Dictionary<string, LoadedFile> filesByKey = new Dictionary<string, LoadedFile>();

        public LoadedSaveData(SaveFileStore store, SaveJson serializer)
        {
            this.store = store;
            this.serializer = serializer;
            dataUpgrades = new DataUpgrades(store);
        }

        public IReadOnlyList<string> ChangedKeys => filesByKey.Where(pair => pair.Value.Changed).Select(pair => pair.Key).ToList();

        public bool IsRead(string key) => filesByKey.ContainsKey(key);

        // Open files that hold saved data, one name per save file even when a Scene save file is open for several
        // scenes. A file nothing was ever saved in (Input, Achievements in a game that doesn't use them) is left out.
        public IReadOnlyList<string> FileNamesWithSavedData => filesByKey.Values
            .Where(file => file.Data.Entries.Count > 0)
            .Select(file => file.Data.FileName)
            .Distinct()
            .ToList();

        /// <summary>Reads the save file the first time anything needs it. Later calls use the copy in memory.</summary>
        public void EnsureRead(SaveFileAddress address)
        {
            GetOrRead(address);
        }

        /// <summary>Restores the entry if its save file holds data for its save ID. A failing restore is logged, never thrown.</summary>
        public bool TryRestore(SavedObjectEntry entry, SaveFileAddress address)
        {
            LoadedFile file = GetOrRead(address);
            if (!file.Data.Entries.TryGetValue(entry.SaveId, out SaveFileEntry stored) || stored.Data == null)
            {
                return false;
            }

            // Data that can't be upgraded is treated like data that failed to restore: it stays in the file untouched.
            bool restored = dataUpgrades.TryUpgrade(entry, stored, address.Key, out JToken data);
            if (restored)
            {
                string consequence = $"The saved data stays in '{address.Key}', and this object isn't saved over it until it restores. Fix RestoreData or the saved data, then reload. The other saved objects still restore.";
                restored = TryRestoreFrom(data, entry, "save ID", consequence);
            }
            if (restored)
            {
                file.SaveIdsThatFailedToRestore.Remove(entry.SaveId);
            }
            else
            {
                file.SaveIdsThatFailedToRestore.Add(entry.SaveId);
            }
            return restored;
        }

        /// <summary>Keeps a copy of the entry's data as its new-game values. Called once, when it registers, before any restore.</summary>
        public void RememberNewGameValues(SavedObjectEntry entry)
        {
            if (TryCaptureToken(entry, "the new-game values of save ID", "A new game profile will keep this object's current values instead. Check its CaptureData.", out JToken captured))
            {
                entry.NewGameValues = captured;
            }
        }

        /// <summary>Puts the entry's new-game values back, for a game profile that has no data for it. A failing restore is logged, never thrown.</summary>
        public bool RestoreNewGameValues(SavedObjectEntry entry)
        {
            if (entry.NewGameValues == null)
            {
                return false;
            }
            return TryRestoreFrom(entry.NewGameValues, entry, "the new-game values of save ID", "It keeps its current values. Check its RestoreData.");
        }

        /// <summary>Captures the entry's current data into memory. The key counts as changed only if the data differs.</summary>
        public void Capture(SavedObjectEntry entry, SaveFileAddress address)
        {
            LoadedFile file = GetOrRead(address);
            if (file.SaveIdsThatFailedToRestore.Contains(entry.SaveId))
            {
                return;
            }
            if (!TryCaptureToken(entry, "save ID", "Its previous saved data is kept. Check its CaptureData.", out JToken captured))
            {
                return;
            }

            int dataVersion = dataUpgrades.DataVersionOf(entry.DataClass);
            bool isUnchanged = file.Data.Entries.TryGetValue(entry.SaveId, out SaveFileEntry stored)
                && stored.Name == entry.EntryName
                && stored.DataVersion == dataVersion
                && JToken.DeepEquals(stored.Data, captured);
            if (isUnchanged)
            {
                return;
            }

            file.Data.Entries[entry.SaveId] = new SaveFileEntry { Name = entry.EntryName, Data = captured, DataVersion = dataVersion };
            file.Changed = true;
        }

        /// <summary>
        /// Replaces one save ID's data with a gone marker, for an object placed in a scene that was forgotten, so it
        /// turns itself off the next time its scene loads.
        /// </summary>
        public void MarkGone(SaveFileAddress address, string saveId, string entryName)
        {
            LoadedFile file = GetOrRead(address);
            file.SaveIdsThatFailedToRestore.Remove(saveId);
            bool isAlreadyGone = file.Data.Entries.TryGetValue(saveId, out SaveFileEntry stored) && stored.Gone;
            if (isAlreadyGone)
            {
                return;
            }
            file.Data.Entries[saveId] = new SaveFileEntry { Name = entryName, Gone = true };
            file.Changed = true;
        }

        /// <summary>True when the save file holds a gone marker for this save ID.</summary>
        public bool HasGoneMarker(SaveFileAddress address, string saveId)
        {
            return GetOrRead(address).Data.Entries.TryGetValue(saveId, out SaveFileEntry stored) && stored.Gone;
        }

        /// <summary>The entry's stored JSON for save ID, if its save file holds one. For the inspector's runtime previewer.</summary>
        public bool TryGetEntryJson(SaveFileAddress address, string saveId, out string json)
        {
            LoadedFile file = GetOrRead(address);
            if (file.Data.Entries.TryGetValue(saveId, out SaveFileEntry stored) && stored.Data != null)
            {
                json = stored.Data.ToString(Newtonsoft.Json.Formatting.Indented);
                return true;
            }
            json = null;
            return false;
        }

        /// <summary>Removes one save ID's data on purpose, for example a coin that was picked up.</summary>
        public void Forget(SaveFileAddress address, string saveId)
        {
            LoadedFile file = GetOrRead(address);
            file.SaveIdsThatFailedToRestore.Remove(saveId);
            if (file.Data.Entries.Remove(saveId))
            {
                file.Changed = true;
            }
        }

        /// <summary>
        /// Writes every changed save file, or only those the filter accepts, and adds each written file's name to
        /// <paramref name="writtenFileNames"/> when one is given. A Scene file is written once per scene, so its name
        /// is only added when every scene's copy was written. Each failed file's name goes in
        /// <paramref name="failedFileNames"/> when one is given, and each written storage key in
        /// <paramref name="writtenKeys"/>. Returns false if any write failed.
        /// </summary>
        public bool WriteChanged(Func<SaveFileData, bool> filter = null, List<string> writtenFileNames = null, List<string> failedFileNames = null, List<string> writtenKeys = null)
        {
            HashSet<string> failed = new HashSet<string>();
            foreach (KeyValuePair<string, LoadedFile> loadedFile in filesByKey)
            {
                LoadedFile file = loadedFile.Value;
                bool isWanted = file.Changed && (filter == null || filter(file.Data));
                if (!isWanted)
                {
                    continue;
                }

                file.Data.Version = Application.version;
                file.Data.Timestamp = DateTime.UtcNow.ToString("o");
                bool written = file.StoredTextIsChecked
                    ? store.WriteOverCheckedFile(loadedFile.Key, file.Data, file.KeepsBackup)
                    : store.Write(loadedFile.Key, file.Data, file.KeepsBackup);
                if (!written)
                {
                    failed.Add(file.Data.FileName);
                    continue;
                }
                file.Changed = false;
                file.StoredTextIsChecked = true;
                writtenKeys?.Add(loadedFile.Key);
#if UNITY_EDITOR
                SaveActivity.RecordWrite(file.Data.FileName, file.Data.Entries.Keys);
#endif
                bool isFirstWriteOfThisFile = writtenFileNames != null && !writtenFileNames.Contains(file.Data.FileName);
                if (isFirstWriteOfThisFile)
                {
                    writtenFileNames.Add(file.Data.FileName);
                }
            }
            writtenFileNames?.RemoveAll(failed.Contains);
            failedFileNames?.AddRange(failed);
            return failed.Count == 0;
        }

        /// <summary>Forgets every GameProfile and Scene save file, for example when another game profile opens. Global data stays.</summary>
        public void DropGameProfileData()
        {
            string prefix = SavePathGenerator.GetAllGameProfilesKeyPrefix();
            DropWhere(loadedFile => loadedFile.Key.StartsWith(prefix, StringComparison.Ordinal));
        }

        /// <summary>Forgets every loaded copy of one save file, so the next use reads it from disk again. Unsaved changes are lost.</summary>
        public void DropFilesNamed(string fileName)
        {
            DropWhere(loadedFile => loadedFile.Value.Data.FileName == fileName);
        }

        /// <summary>Forgets the loaded copy of one file, so the next use reads it from disk again. Unsaved changes in it are lost.</summary>
        public void DropKey(string key)
        {
            filesByKey.Remove(key);
        }

        public void Clear()
        {
            filesByKey.Clear();
        }

        void DropWhere(Func<KeyValuePair<string, LoadedFile>, bool> match)
        {
            foreach (KeyValuePair<string, LoadedFile> loadedFile in filesByKey.Where(match).ToList())
            {
                filesByKey.Remove(loadedFile.Key);
            }
        }

        // A saved object's own code runs here, so a mistake in it is logged and never stops the other objects.
        bool TryCaptureToken(SavedObjectEntry entry, string whatIsCaptured, string consequence, out JToken captured)
        {
            captured = null;
            try
            {
                object data = entry.Capture();
                if (data == null)
                {
                    return false;
                }
                captured = serializer.ToToken(data);
                return true;
            }
            catch (Exception exception)
            {
                SaveLog.Error($"[SaveSystem] Capturing {whatIsCaptured} '{entry.SaveId}' from {entry.Owner.GetType().Name} failed: {exception.Message} {consequence}");
                return false;
            }
        }

        bool TryRestoreFrom(JToken data, SavedObjectEntry entry, string whatIsRestored, string consequence)
        {
            try
            {
                entry.Restore(serializer.FromToken(data, entry.DataType));
            }
            catch (Exception exception)
            {
                SaveLog.Error($"[SaveSystem] Restoring {whatIsRestored} '{entry.SaveId}' into {entry.Owner.GetType().Name} failed: {exception.Message} {consequence}");
                return false;
            }

#if UNITY_EDITOR
            // Only the editor's runtime previewer shows this text, so a build never pays for it.
            SaveActivity.RecordRestore(entry.SaveFileName, entry.SaveId, data.ToString(Newtonsoft.Json.Formatting.Indented));
#endif

            // Every restore path funnels through here, so this is the one place IOnRestored needs to fire from.
            NotifyRestored(entry);
            return true;
        }

        // The object's own code runs here too, so a mistake in OnRestored is logged and never stops the restore
        // that already succeeded, or the other saved objects still to come.
        static void NotifyRestored(SavedObjectEntry entry)
        {
            IOnRestored listener = entry.SavedObject as IOnRestored;
            if (listener == null)
            {
                return;
            }
            try
            {
                listener.OnRestored();
            }
            catch (Exception exception)
            {
                SaveLog.Error($"[SaveSystem] OnRestored on {entry.Owner.GetType().Name} (save ID '{entry.SaveId}') failed: {exception.Message} The restored data is kept. Fix the error in that OnRestored method.");
            }
        }

        LoadedFile GetOrRead(SaveFileAddress address)
        {
            if (filesByKey.TryGetValue(address.Key, out LoadedFile file))
            {
                return file;
            }

            // A file that doesn't exist yet starts empty and is created on the first save.
            if (!store.TryRead(address.Key, out SaveFileData data, address.KeepsBackup, out bool storedTextIsChecked))
            {
                data = new SaveFileData(address.FileName, address.GameProfileId);
            }
            // Events and Reload find the file by its save file row's name. The stored text can't be trusted for it: a
            // format upgrade step may change it, and the key holds only a cleaned copy ("Player Data" -> "Player_Data").
            data.FileName = address.FileName;
            data.ProfileID = address.GameProfileId;
            // A format upgrade happened in memory only, so the file counts as changed: the next save writes it in the
            // current format. The before-upgrade copy of the original was already made when it was read.
            file = new LoadedFile
            {
                Data = data,
                KeepsBackup = address.KeepsBackup,
                StoredTextIsChecked = storedTextIsChecked,
                Changed = store.IsStoredInOlderFormat(address.Key)
            };
            filesByKey.Add(address.Key, file);
            return file;
        }
    }
}
