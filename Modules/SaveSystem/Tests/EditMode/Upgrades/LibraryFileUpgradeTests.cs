using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>
    /// The library's own files, the game profile manifest and the save system meta data, go through the same
    /// format upgrade steps as every save file. The steps here are made up and change nothing.
    /// </summary>
    public class LibraryFileUpgradeTests
    {
        const string GameProfileId = "aaa111";

        MemoryStorageService storage;
        SaveJson serializer;
        SaveFileStore store;

        [SetUp]
        public void SetUp()
        {
            storage = new MemoryStorageService();
            serializer = new SaveJson();
            UpgradeChain stepsThatKeepTheText = new UpgradeChain(new IUpgradeStep[]
            {
                new FakeFormatUpgradeStep(0, text => text),
                new FakeFormatUpgradeStep(1, text => text)
            });
            store = new SaveFileStore(storage, serializer, stepsThatKeepTheText);
        }

        string StoreAtFormatZero<T>(string key, T content) where T : IVersionedSaveData
        {
            Assert.IsTrue(serializer.TrySerialize(content, out string text));
            JObject file = JObject.Parse(text);
            file["FormatVersion"] = 0;
            string oldText = file.ToString();
            storage.Write(key, oldText);
            return oldText;
        }

        [Test]
        public void GameProfileManifest_AtAnOlderFormatVersion_IsUpgradedLikeAnyFile_AndTheOriginalIsCopied()
        {
            string key = SavePathGenerator.GetGameProfileManifestKey(GameProfileId);
            string oldText = StoreAtFormatZero(key, new GameProfileManifest(GameProfileId, "Slot one") { SlotNumber = 3 });

            Assert.IsTrue(store.TryRead(key, out GameProfileManifest manifest));

            Assert.AreEqual("Slot one", manifest.DisplayName);
            Assert.AreEqual(3, manifest.SlotNumber);
            Assert.AreEqual(SaveFileStore.CurrentFormatVersion, manifest.FormatVersion);
            Assert.IsTrue(storage.TryRead(SavePathGenerator.GetBeforeUpgradeCopyKey(key, "before-v0-to-v2"), out string copiedText));
            Assert.AreEqual(oldText, copiedText);
        }

        [Test]
        public void SaveSystemMetaData_AtAnOlderFormatVersion_IsUpgradedLikeAnyFile_AndTheOriginalIsCopied()
        {
            string key = SavePathGenerator.GetSaveSystemMetaDataKey();
            string oldText = StoreAtFormatZero(key, new SaveSystemMetaData { LastOpenedGameProfileId = GameProfileId });

            Assert.IsTrue(store.TryRead(key, out SaveSystemMetaData metaData));

            Assert.AreEqual(GameProfileId, metaData.LastOpenedGameProfileId);
            Assert.AreEqual(SaveFileStore.CurrentFormatVersion, metaData.FormatVersion);
            Assert.IsTrue(storage.TryRead(SavePathGenerator.GetBeforeUpgradeCopyKey(key, "before-v0-to-v2"), out string copiedText));
            Assert.AreEqual(oldText, copiedText);
        }

        [Test]
        public void SaveProfileManager_ReadsTheLibraryFilesThroughTheUpgradeChain()
        {
            StoreAtFormatZero(SavePathGenerator.GetGameProfileManifestKey(GameProfileId), new GameProfileManifest(GameProfileId, "Slot one") { SlotNumber = 1 });
            StoreAtFormatZero(SavePathGenerator.GetSaveSystemMetaDataKey(), new SaveSystemMetaData { LastOpenedGameProfileId = GameProfileId });
            SaveProfileManager gameProfiles = new SaveProfileManager(store, storage, 6, "Game Profile");

            Assert.IsTrue(gameProfiles.TryGetLastOpened(out string lastOpenedId));

            Assert.AreEqual(GameProfileId, lastOpenedId);
            Assert.AreEqual(1, gameProfiles.GetAll().Count);
        }
    }
}
