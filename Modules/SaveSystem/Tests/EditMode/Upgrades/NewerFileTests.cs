using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>
    /// A file written by a newer game build (a higher format version, or a higher data version for one saved object)
    /// is never saved over by this older build. Other files and other objects save normally.
    /// </summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public class NewerFileTests
    {
        const string NewerKey = "Global/Settings";
        const string OtherKey = "Global/Input";

        static readonly SaveFileAddress GameFile = new SaveFileAddress("GameProfiles/aaa/Game", "Game", "aaa");

        class Holder<TData> : ISavable<TData> where TData : new()
        {
            public TData Value = new TData();
            public TData CaptureData() => Value;
            public void RestoreData(TData _loadedData) => Value = _loadedData;
        }

        MemoryStorageService storage;
        SaveJson serializer;
        SaveFileStore store;

        [SetUp]
        public void SetUp()
        {
            storage = new MemoryStorageService();
            serializer = new SaveJson();
            store = new SaveFileStore(storage, serializer);
        }

        static Regex Mentions(params string[] parts)
        {
            return new Regex(string.Join(".*", parts.Select(Regex.Escape)));
        }

        string StoreNewerFormatFile(string key)
        {
            SaveFileData file = new SaveFileData("Settings");
            file.FormatVersion = SaveFileStore.CurrentFormatVersion + 1;
            file.Entries["volume"] = new SaveFileEntry { Name = "volume", Data = new JValue(7) };
            Assert.IsTrue(serializer.TrySerialize(file, out string text));
            storage.Write(key, text);
            return text;
        }

        [Test]
        public void NewerFormatFile_SaveIsBlockedWithAnError_AndTheFileOnDiskIsNeverChanged()
        {
            string newerText = StoreNewerFormatFile(NewerKey);
            SaveLogAssert.Expect(LogType.Warning, Mentions(NewerKey, "FormatVersion"));
            store.TryRead(NewerKey, out SaveFileData loaded);

            SaveLogAssert.Expect(LogType.Error, Mentions(NewerKey, "not saved", "newer"));
            Assert.IsFalse(store.Write(NewerKey, loaded));
            SaveLogAssert.Expect(LogType.Error, Mentions(NewerKey, "not saved", "newer"));
            Assert.IsFalse(store.WriteText<SaveFileData>(NewerKey, newerText));

            Assert.IsTrue(storage.TryRead(NewerKey, out string textOnDisk));
            Assert.AreEqual(newerText, textOnDisk);
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void NewerFormatFile_OtherFilesStillSave()
        {
            StoreNewerFormatFile(NewerKey);
            SaveLogAssert.Expect(LogType.Warning, Mentions(NewerKey, "FormatVersion"));
            store.TryRead(NewerKey, out SaveFileData _);

            Assert.IsTrue(store.Write(OtherKey, new SaveFileData("Input")));
            Assert.IsTrue(store.TryRead(OtherKey, out SaveFileData other));
            Assert.AreEqual("Input", other.FileName);
        }

        [Test]
        public void NewerDataVersion_ObjectKeepsItsDefaults_ItsSavedDataIsNeverReplaced_OtherObjectsSave()
        {
            SaveFileData file = new SaveFileData(GameFile.FileName, GameFile.GameProfileId);
            file.Entries["torch"] = new SaveFileEntry { Name = "torch", Data = JToken.Parse("{\"Flame\":9}"), DataVersion = 5 };
            Assert.IsTrue(serializer.TrySerialize(file, out string text));
            storage.Write(GameFile.Key, text);
            LoadedSaveData loadedData = new LoadedSaveData(store, serializer);
            Holder<TorchData> torch = new Holder<TorchData>();
            Holder<PotionData> potion = new Holder<PotionData>();
            SavedObjectEntry torchEntry = new SavedObjectEntry(torch, "torch", GameFile.FileName, SaveLocation.GameProfile, null, "torch", typeof(TorchData),
                () => torch.CaptureData(), data => torch.RestoreData((TorchData)data));
            SavedObjectEntry potionEntry = new SavedObjectEntry(potion, "potion", GameFile.FileName, SaveLocation.GameProfile, null, "potion", typeof(PotionData),
                () => potion.CaptureData(), data => potion.RestoreData((PotionData)data));
            SaveLogAssert.Expect(LogType.Error, Mentions("torch", "data version 5", "newer"));

            Assert.IsFalse(loadedData.TryRestore(torchEntry, GameFile));
            torch.Value.Flame = 1;
            potion.Value.Count = 4;
            loadedData.Capture(torchEntry, GameFile);
            loadedData.Capture(potionEntry, GameFile);
            Assert.IsTrue(loadedData.WriteChanged());

            Assert.IsTrue(storage.TryRead(GameFile.Key, out string textOnDisk));
            JObject entries = (JObject)JObject.Parse(textOnDisk)["Entries"];
            Assert.AreEqual(9, (int)entries["torch"]["data"]["Flame"]);
            Assert.AreEqual(5, (int)entries["torch"]["dataVersion"]);
            Assert.AreEqual(4, (int)entries["potion"]["data"]["Count"]);
            LogAssert.NoUnexpectedReceived();
        }
    }
}
