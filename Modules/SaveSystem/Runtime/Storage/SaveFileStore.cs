using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AbstractPixel.SaveSystem
{
    /// <summary>
    /// Reads and writes stored data safely. When a save file keeps a backup, every write moves the previous good
    /// version into the Backups folder in the same swap, and every read falls back to it when the main text is
    /// missing or corrupt. A file in an older format version is upgraded as it is read, after its original is copied
    /// to a before-upgrade backup.
    /// </summary>
    internal sealed class SaveFileStore
    {
        /// <summary>The shape stored data is written in today. Older files are upgraded by <see cref="FormatUpgradeSteps"/>.</summary>
        public const int CurrentFormatVersion = 2;

        // What a file without a FormatVersion counts as.
        const int FirstFormatVersion = 1;

        readonly IDataStorageService storage;
        readonly SaveJson serializer;
        readonly UpgradeChain formatUpgrades;

        const string UpgradeFailedReason = "because it couldn't be upgraded when it loaded (the earlier error says why). Its original text stays on disk, so a fixed upgrade step can still load it after a restart. Fix the upgrade step named in the earlier error.";

        // Files that must not be saved this session, each with the reason shown when a save is tried. A file whose
        // upgrade failed loaded nothing, and a file from a newer game build holds data this build can't read back, so
        // saving either would replace the player's data.
        readonly Dictionary<string, string> keysNotToWrite = new Dictionary<string, string>();

        // Files whose stored text is still in an older format although a read upgraded it in memory. The next write
        // of the key stores the current format, so it leaves this set.
        readonly HashSet<string> keysUpgradedWhenRead = new HashSet<string>();

        public SaveFileStore(IDataStorageService storage, SaveJson serializer) : this(storage, serializer, new UpgradeChain(FormatUpgradeSteps()))
        {
        }

        /// <summary>Tests pass made-up format steps here; the save system always uses <see cref="FormatUpgradeSteps"/>.</summary>
        public SaveFileStore(IDataStorageService storage, SaveJson serializer, UpgradeChain formatUpgrades)
        {
            this.storage = storage;
            this.serializer = serializer;
            this.formatUpgrades = formatUpgrades;
        }

        /// <summary>
        /// Writes the content. With <paramref name="keepBackup"/> the previous good text is kept as the backup first;
        /// without it any old backup is removed, so it can't be loaded by surprise later.
        /// </summary>
        public bool Write<T>(string key, T content, bool keepBackup = true) where T : IVersionedSaveData
        {
            return IsWriteAllowed(key) && TrySerialize(key, content, out string newText) && WriteCheckedText<T>(key, newText, keepBackup);
        }

        /// <summary>
        /// Like <see cref="Write{T}"/>, for a file whose stored text this store already read and checked, or found
        /// missing: <see cref="TryRead{T}(string, out T, bool, out bool)"/> said so. The text is not read again.
        /// </summary>
        public bool WriteOverCheckedFile<T>(string key, T content, bool keepBackup) where T : IVersionedSaveData
        {
            return IsWriteAllowed(key) && TrySerialize(key, content, out string newText) && WriteOver(key, newText, keepBackup, currentTextIsGood: true);
        }

        /// <summary>Like <see cref="Write{T}"/>, for text that is already JSON. Text that doesn't read back as T is refused.</summary>
        public bool WriteText<T>(string key, string text, bool keepBackup = true) where T : IVersionedSaveData
        {
            if (!IsWriteAllowed(key))
            {
                return false;
            }
            if (!serializer.TryDeserialize(text, out T _))
            {
                SaveLog.Error($"[SaveSystem] The text given for '{key}' is not a valid save file, so nothing was written. Pass the JSON of a whole save file, such as text read with SaveStorage.ReadText.");
                return false;
            }
            return WriteCheckedText<T>(key, text, keepBackup);
        }

        /// <summary>
        /// Deletes the stored text and its backup, so a later read finds nothing instead of loading the backup as if
        /// the file were missing. Returns true if anything was deleted.
        /// </summary>
        public bool Delete(string key)
        {
            string backupKey = SavePathGenerator.GetBackupKey(key);
            bool deletedBackup = storage.Exists(backupKey) && storage.Delete(backupKey);
            bool deletedMain = storage.Exists(key) && storage.Delete(key);
            return deletedMain || deletedBackup;
        }

        /// <summary>Reads the content. With <paramref name="useBackup"/> a missing or corrupt main text falls back to the backup.</summary>
        public bool TryRead<T>(string key, out T content, bool useBackup = true) where T : IVersionedSaveData
        {
            return TryReadChecked(key, useBackup, out string _, out content, out bool _);
        }

        /// <summary>
        /// Like <see cref="TryRead{T}(string, out T, bool)"/>, and also says whether the main text read back as T or
        /// is missing. Then <see cref="WriteOverCheckedFile{T}"/> can save over it without reading it again.
        /// </summary>
        public bool TryRead<T>(string key, out T content, bool useBackup, out bool mainTextIsChecked) where T : IVersionedSaveData
        {
            return TryReadChecked(key, useBackup, out string _, out content, out mainTextIsChecked);
        }

        /// <summary>Like <see cref="TryRead{T}(string, out T, bool)"/>, but gives the stored text itself. It is only given if it reads back as T.</summary>
        public bool TryReadText<T>(string key, out string text, bool useBackup = true) where T : IVersionedSaveData
        {
            return TryReadChecked(key, useBackup, out text, out T _, out bool _);
        }

        /// <summary>
        /// True when a read of this key upgraded its older format in memory and nothing has been written since, so
        /// the stored text is still the old format. The caller marks the file changed so the next save writes it.
        /// </summary>
        public bool IsStoredInOlderFormat(string key)
        {
            return keysUpgradedWhenRead.Contains(key);
        }

        bool TrySerialize<T>(string key, T content, out string text)
        {
            if (serializer.TrySerialize(content, out text))
            {
                return true;
            }
            SaveLog.Error($"[SaveSystem] Could not turn the data for save key '{key}' into text, so nothing was written. Check that every saved field is serializable.");
            return false;
        }

        bool WriteCheckedText<T>(string key, string newText, bool keepBackup) where T : IVersionedSaveData
        {
            if (!TryReadCurrentText(key, out string currentText))
            {
                return false;
            }
            bool isCurrentTextValid = currentText != null && serializer.TryDeserialize(currentText, out T _);
            bool isCurrentTextUnreadable = currentText != null && !isCurrentTextValid;
            if (isCurrentTextUnreadable && !KeepUnreadableTextAside(key, currentText))
            {
                return false;
            }
            return WriteOver(key, newText, keepBackup, isCurrentTextValid || currentText == null);
        }

        // One swap writes the new text and, with a backup kept, moves the current text to the backup. Only good text
        // moves there, so a corrupt file never replaces a good backup.
        bool WriteOver(string key, string newText, bool keepBackup, bool currentTextIsGood)
        {
            string backupKey = SavePathGenerator.GetBackupKey(key);
            if (!keepBackup && storage.Exists(backupKey))
            {
                storage.Delete(backupKey);
            }
            string swapBackupKey = keepBackup && currentTextIsGood ? backupKey : null;
            bool written = storage.Write(key, newText, swapBackupKey);
            if (written)
            {
                keysUpgradedWhenRead.Remove(key);
            }
            return written;
        }

        // The text stored under the key now, or null when there is none. False when a file is there but can't be
        // opened: what it holds is unknown, so writing over it could destroy the player's data.
        bool TryReadCurrentText(string key, out string currentText)
        {
            if (storage.TryRead(key, out currentText))
            {
                return true;
            }
            currentText = null;
            if (!storage.Exists(key))
            {
                return true;
            }
            SaveLog.Error($"[SaveSystem] The save key '{key}' exists but couldn't be read, so nothing was written, to keep whatever it holds. Check that no other program has the file open. The next save tries again.");
            return false;
        }

        // A file that loaded as empty because it couldn't be read still holds the player's data, so its text is kept
        // before it is saved over.
        bool KeepUnreadableTextAside(string key, string unreadableText)
        {
            string unreadableCopyKey = SavePathGenerator.GetUnreadableCopyKey(key);
            if (!storage.Write(unreadableCopyKey, unreadableText))
            {
                SaveLog.Error($"[SaveSystem] The save key '{key}' couldn't be read as a save file, and its text couldn't be kept as '{unreadableCopyKey}', so nothing was written over it. Check the save folder can be written to.");
                return false;
            }
            SaveLog.Warning($"[SaveSystem] The save key '{key}' couldn't be read as a save file, so its text was kept as '{unreadableCopyKey}' before saving over it. Open that copy to recover the data by hand.");
            return true;
        }

        bool TryReadChecked<T>(string key, bool useBackup, out string text, out T content, out bool mainTextIsChecked) where T : IVersionedSaveData
        {
            mainTextIsChecked = true;
            if (TryReadAndParse(key, key, out text, out content))
            {
                return true;
            }
            if (keysNotToWrite.ContainsKey(key))
            {
                return Nothing(out text, out content);
            }

            bool mainExists = storage.Exists(key);
            mainTextIsChecked = !mainExists;
            if (!useBackup)
            {
                if (mainExists)
                {
                    SaveLog.Error($"[SaveSystem] The save file '{key}' is corrupt, so its saved data was not loaded. Its save file row has Backup unticked, so there is no backup to fall back to. The next save keeps its text as '{SavePathGenerator.GetUnreadableCopyKey(key)}' before replacing it; fix the JSON there by hand to recover the data.");
                }
                return Nothing(out text, out content);
            }

            string backupKey = SavePathGenerator.GetBackupKey(key);
            if (TryReadAndParse(backupKey, key, out text, out content))
            {
                string problem = mainExists ? "is corrupt" : "is missing";
                SaveLog.Warning($"[SaveSystem] The save key '{key}' {problem}, so its backup was loaded instead. The next save replaces it. Check what damaged the file, for example a program closing during a save.");
                return true;
            }
            if (keysNotToWrite.ContainsKey(key))
            {
                return Nothing(out text, out content);
            }

            // Nothing stored yet is normal on a first launch, so it isn't an error.
            if (mainExists || storage.Exists(backupKey))
            {
                SaveLog.Error($"[SaveSystem] The save key '{key}' and its backup are both unreadable, so its saved data was not loaded. The next save keeps its text as '{SavePathGenerator.GetUnreadableCopyKey(key)}' before replacing it; fix the JSON there by hand to recover the data.");
            }
            return Nothing(out text, out content);
        }

        // The library's own steps, one per older format version. Games never add to this list. A method, not a static
        // field, so there is nothing to reset between play sessions.
        static IUpgradeStep[] FormatUpgradeSteps()
        {
            return new IUpgradeStep[] { };
        }

        // Reads the text under readKey (the file itself or its backup) as T. Text in an older format version is
        // upgraded first; when that fails, the file's key is blocked from saving.
        bool TryReadAndParse<T>(string readKey, string key, out string text, out T content) where T : IVersionedSaveData
        {
            content = default;
            if (!storage.TryRead(readKey, out text))
            {
                text = null;
                return false;
            }
            bool isParsed = serializer.TryDeserialize(text, out content);
            // The number is read from the text, not from the parsed object: a missing number would look current there.
            bool hasStoredVersion = TryReadStoredFormatVersion(text, out int storedVersion);
            if (isParsed && hasStoredVersion && storedVersion == CurrentFormatVersion)
            {
                return true;
            }
            bool isOlderFormat = hasStoredVersion && storedVersion < CurrentFormatVersion;
            if (isOlderFormat)
            {
                return TryUpgradeFormat(key, storedVersion, ref text, out content);
            }
            if (isParsed)
            {
                WarnAboutNewerFormat(key, content.FormatVersion);
                return true;
            }
            text = null;
            return false;
        }

        // The FormatVersion written in the text. A file without one is format version 1: the library writes the
        // number into every file since format version 2, so only the old format has none.
        static bool TryReadStoredFormatVersion(string text, out int version)
        {
            version = FirstFormatVersion;
            try
            {
                JObject file = JObject.Parse(text);
                JToken versionToken = file[nameof(IVersionedSaveData.FormatVersion)];
                if (versionToken != null && versionToken.Type == JTokenType.Integer)
                {
                    version = (int)versionToken;
                }
                return true;
            }
            catch (JsonException)
            {
                return false;
            }
        }

        bool TryUpgradeFormat<T>(string key, int storedVersion, ref string text, out T content) where T : IVersionedSaveData
        {
            content = default;
            string folderName = $"before-v{storedVersion}-to-v{CurrentFormatVersion}";
            if (!TryKeepBeforeUpgradeCopy(key, text, folderName, out string copyKey))
            {
                keysNotToWrite[key] = UpgradeFailedReason;
                return false;
            }

            string notLoaded = $"The file was not loaded, so its data starts from defaults this session, and it is not saved over, so a fixed upgrade step can still load it. The file as it was is also kept in '{copyKey}'.";
            if (!formatUpgrades.TryRun(text, storedVersion, CurrentFormatVersion, out string upgradedText, out UpgradeFailure failure))
            {
                SaveLog.Error($"[SaveSystem] The save file '{key}' is at format version {storedVersion}, but {failure.Describe("format version")}. {notLoaded} Update the Abstract Pixel Library, or report this file to its makers.");
                keysNotToWrite[key] = UpgradeFailedReason;
                return false;
            }

            JObject upgradedFile = JObject.Parse(upgradedText);
            upgradedFile[nameof(IVersionedSaveData.FormatVersion)] = CurrentFormatVersion;
            upgradedText = upgradedFile.ToString(Formatting.None);
            if (!serializer.TryDeserialize(upgradedText, out content))
            {
                SaveLog.Error($"[SaveSystem] The save file '{key}' was upgraded from format version {storedVersion} to {CurrentFormatVersion}, but the result doesn't read as a save file. {notLoaded} Report this file to the makers of the Abstract Pixel Library.");
                keysNotToWrite[key] = UpgradeFailedReason;
                return false;
            }
            text = upgradedText;
            keysUpgradedWhenRead.Add(key);
            SaveLog.Info($"[SaveSystem] Upgraded the save file '{key}' from format version {storedVersion} to {CurrentFormatVersion}. The file as it was is kept in '{copyKey}'.");
            return true;
        }

        /// <summary>
        /// Copies the stored text of the file (or its backup, when the file itself is missing) to the before-upgrade
        /// backup in <paramref name="folderName"/>, such as "before-v1-to-v2". A copy that is already there is the
        /// older original, so it is kept. False, with one error, when the copy can't be made: then nothing may be upgraded.
        /// </summary>
        public bool TryKeepBeforeUpgradeCopy(string key, string folderName, out string copyKey)
        {
            bool hasText = storage.TryRead(key, out string text) || storage.TryRead(SavePathGenerator.GetBackupKey(key), out text);
            if (!hasText)
            {
                copyKey = SavePathGenerator.GetBeforeUpgradeCopyKey(key, folderName);
                SaveLog.Error($"[SaveSystem] The save file '{key}' needs an upgrade, but its text couldn't be read to copy it to '{copyKey}' first, so it was not upgraded. Check that no other program has the file open.");
                return false;
            }
            return TryKeepBeforeUpgradeCopy(key, text, folderName, out copyKey);
        }

        bool TryKeepBeforeUpgradeCopy(string key, string originalText, string folderName, out string copyKey)
        {
            copyKey = SavePathGenerator.GetBeforeUpgradeCopyKey(key, folderName);
            if (storage.Exists(copyKey) || storage.Write(copyKey, originalText))
            {
                return true;
            }
            SaveLog.Error($"[SaveSystem] The save file '{key}' needs an upgrade, but its original couldn't be copied to '{copyKey}' first, so it was not upgraded and is not saved over. Check that the save folder can be written to.");
            return false;
        }

        bool IsWriteAllowed(string key)
        {
            if (!keysNotToWrite.TryGetValue(key, out string reason))
            {
                return true;
            }
            SaveLog.Error($"[SaveSystem] The save file '{key}' was not saved, {reason}");
            return false;
        }

        static bool Nothing<T>(out string text, out T content)
        {
            text = null;
            content = default;
            return false;
        }

        void WarnAboutNewerFormat(string key, int storedVersion)
        {
            keysNotToWrite[key] = $"because it was written by a newer game build (format version {storedVersion}, this build writes {CurrentFormatVersion}) and saving would lose what this build can't read. Its text stays on disk. Run the game with the newer build, or update this one.";
            SaveLog.Warning($"[SaveSystem] The save key '{key}' has FormatVersion {storedVersion}, but this save system writes {CurrentFormatVersion}. It was loaded as is, and it will not be saved over this session. Run the game with the newer build, or update this one.");
        }
    }
}
