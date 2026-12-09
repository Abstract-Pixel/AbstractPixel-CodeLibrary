using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>
    /// Saved data written at an older data version goes through the game's upgrade steps for its class when the
    /// object restores. The classes and steps are in TestData.
    /// </summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public class DataUpgradeTests
    {
        class Holder<TData> : ISavable<TData> where TData : new()
        {
            public TData Value = new TData();
            public TData CaptureData() => Value;
            public void RestoreData(TData _loadedData) => Value = _loadedData;
        }

        static readonly SaveFileAddress GameFile = new SaveFileAddress("GameProfiles/aaa/Game", "Game", "aaa");
        static readonly SaveFileAddress SettingsFile = new SaveFileAddress("Global/Settings", "Settings", null);
        const string PotionCopyKey = "Backups/before-PotionData-v1-to-v3/GameProfiles/aaa/Game";
        const string TorchCopyKey = "Backups/before-TorchData-v1-to-v2/GameProfiles/aaa/Game";

        MemoryStorageService storage;
        SaveJson serializer;
        SaveFileStore store;
        LoadedSaveData loadedData;

        [SetUp]
        public void SetUp()
        {
            storage = new MemoryStorageService();
            serializer = new SaveJson();
            store = new SaveFileStore(storage, serializer);
            loadedData = new LoadedSaveData(store, serializer);
        }

        static SavedObjectEntry EntryFor<TData>(Holder<TData> holder, string saveId, SaveFileAddress address) where TData : new()
        {
            return new SavedObjectEntry(holder, saveId, address.FileName, SaveLocation.GameProfile, null, saveId, typeof(TData),
                () => holder.CaptureData(), data => holder.RestoreData((TData)data));
        }

        // Writes a file the way an older game build would have: each entry with the JSON and data version it had then.
        string StoreOldFile(SaveFileAddress address, params (string saveId, string json, int dataVersion)[] entries)
        {
            SaveFileData file = new SaveFileData(address.FileName, address.GameProfileId);
            foreach ((string saveId, string json, int dataVersion) in entries)
            {
                file.Entries[saveId] = new SaveFileEntry { Name = saveId, Data = JToken.Parse(json), DataVersion = dataVersion };
            }
            Assert.IsTrue(serializer.TrySerialize(file, out string text));
            storage.Write(address.Key, text);
            return text;
        }

        static Regex Mentions(params string[] parts)
        {
            return new Regex(string.Join(".*", parts.Select(Regex.Escape)));
        }

        string TextOnDisk(SaveFileAddress address)
        {
            Assert.IsTrue(storage.TryRead(address.Key, out string text));
            return text;
        }

        [Test]
        public void OldDataVersion_RunsEveryStepInOrder_AndRestoresTheUpgradedData()
        {
            StoreOldFile(GameFile, ("potion", "{\"Amount\":3}", 1));
            Holder<PotionData> potion = new Holder<PotionData>();

            Assert.IsTrue(loadedData.TryRestore(EntryFor(potion, "potion", GameFile), GameFile));

            Assert.AreEqual(6, potion.Value.Count);
            Assert.AreEqual("red", potion.Value.Colour);
        }

        [Test]
        public void UpgradedData_IsSavedWithTheCurrentDataVersion()
        {
            StoreOldFile(GameFile, ("potion", "{\"Amount\":3}", 1));
            Holder<PotionData> potion = new Holder<PotionData>();
            SavedObjectEntry entry = EntryFor(potion, "potion", GameFile);
            loadedData.TryRestore(entry, GameFile);

            loadedData.Capture(entry, GameFile);
            Assert.IsTrue(loadedData.WriteChanged());

            JObject savedEntry = (JObject)JObject.Parse(TextOnDisk(GameFile))["Entries"]["potion"];
            Assert.AreEqual(3, (int)savedEntry["dataVersion"]);
            Assert.AreEqual(6, (int)savedEntry["data"]["Count"]);
        }

        [Test]
        public void DataVersionOne_IsLeftOutOfTheFile_AndAMissingDataVersionReadsAsOne()
        {
            Holder<PotionData> potion = new Holder<PotionData>();
            StoreOldFile(GameFile, ("potion", "{\"Amount\":3}", 1));

            Assert.IsFalse(TextOnDisk(GameFile).Contains("dataVersion"));
            Assert.IsTrue(loadedData.TryRestore(EntryFor(potion, "potion", GameFile), GameFile));
            Assert.AreEqual(6, potion.Value.Count);
        }

        [Test]
        public void MissingStep_LogsOneErrorNamingTheClassAndTheMissingVersion_AndKeepsTheSavedData()
        {
            string originalText = StoreOldFile(GameFile, ("lantern", "{\"Oil\":4}", 1));
            Holder<LanternData> lantern = new Holder<LanternData>();
            SavedObjectEntry entry = EntryFor(lantern, "lantern", GameFile);
            SaveLogAssert.Expect(LogType.Error, Mentions(nameof(LanternData), "data version 2 to 3", "UpgradeStep<LanternData>"));

            Assert.IsFalse(loadedData.TryRestore(entry, GameFile));

            Assert.AreEqual(0, lantern.Value.Oil);
            loadedData.Capture(entry, GameFile);
            loadedData.WriteChanged();
            Assert.AreEqual(originalText, TextOnDisk(GameFile));
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void Upgrade_CopiesTheOriginalFileToTheBeforeUpgradeBackup_AndTheLibraryNeverDeletesIt()
        {
            string originalText = StoreOldFile(GameFile, ("potion", "{\"Amount\":3}", 1));
            Holder<PotionData> potion = new Holder<PotionData>();
            SavedObjectEntry entry = EntryFor(potion, "potion", GameFile);

            loadedData.TryRestore(entry, GameFile);
            Assert.IsTrue(storage.TryRead(PotionCopyKey, out string copiedText));
            Assert.AreEqual(originalText, copiedText);

            loadedData.Capture(entry, GameFile);
            loadedData.WriteChanged();
            store.Delete(GameFile.Key);
            storage.DeleteAll(SavePathGenerator.GetGameProfileKeyPrefix("aaa"));
            storage.DeleteAll(SavePathGenerator.GetBackupKey(SavePathGenerator.GetGameProfileKeyPrefix("aaa")));

            Assert.IsTrue(storage.TryRead(PotionCopyKey, out string copiedTextAfterDeleting));
            Assert.AreEqual(originalText, copiedTextAfterDeleting);
        }

        [Test]
        public void StepThatThrows_KeepsTheFile_ObjectKeepsItsDefaults_ErrorNamesFileStepAndBackup_OthersLoad()
        {
            string originalText = StoreOldFile(GameFile, ("torch", "{\"Flame\":9}", 1), ("potion", "{\"Count\":5,\"Colour\":\"blue\"}", 3));
            StoreOldFile(SettingsFile, ("potion", "{\"Count\":8,\"Colour\":\"green\"}", 3));
            Holder<TorchData> torch = new Holder<TorchData>();
            Holder<PotionData> potionInSameFile = new Holder<PotionData>();
            Holder<PotionData> potionInOtherFile = new Holder<PotionData>();
            SaveLogAssert.Expect(LogType.Error, Mentions(GameFile.Key, nameof(TorchDataUpgradeStepFrom1To2), "data version 1 to 2", "torch step exploded", TorchCopyKey));

            Assert.IsFalse(loadedData.TryRestore(EntryFor(torch, "torch", GameFile), GameFile));
            Assert.IsTrue(loadedData.TryRestore(EntryFor(potionInSameFile, "potion", GameFile), GameFile));
            Assert.IsTrue(loadedData.TryRestore(EntryFor(potionInOtherFile, "potion", SettingsFile), SettingsFile));

            Assert.AreEqual(0, torch.Value.Flame);
            Assert.AreEqual(5, potionInSameFile.Value.Count);
            Assert.AreEqual(8, potionInOtherFile.Value.Count);
            Assert.AreEqual(originalText, TextOnDisk(GameFile));
            Assert.IsTrue(storage.Exists(TorchCopyKey));
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void StepThatThrows_SavingTheFileKeepsTheOldDataOfThatObject()
        {
            StoreOldFile(GameFile, ("torch", "{\"Flame\":9}", 1));
            Holder<TorchData> torch = new Holder<TorchData>();
            SavedObjectEntry entry = EntryFor(torch, "torch", GameFile);
            SaveLogAssert.Expect(LogType.Error, Mentions("torch step exploded"));
            loadedData.TryRestore(entry, GameFile);
            torch.Value.Flame = 1;

            loadedData.Capture(entry, GameFile);
            loadedData.MarkGone(GameFile, "other", "other");
            Assert.IsTrue(loadedData.WriteChanged());

            JObject savedTorch = (JObject)JObject.Parse(TextOnDisk(GameFile))["Entries"]["torch"];
            Assert.AreEqual(9, (int)savedTorch["data"]["Flame"]);
            Assert.IsNull(savedTorch["dataVersion"]);
        }
    }
}
