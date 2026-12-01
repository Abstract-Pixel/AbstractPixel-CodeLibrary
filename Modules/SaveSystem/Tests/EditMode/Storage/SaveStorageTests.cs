using System.Collections.Generic;
using System.Text.RegularExpressions;
using AbstractPixel.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using static AbstractPixel.SaveSystem.Tests.SaveSystemTestKit;

namespace AbstractPixel.SaveSystem.Tests
{
    // B7 and R4: SaveStorage reads and writes whole save files as text. It defaults to the open game profile,
    // takes another game profile when given one, and a Scene save file always takes a SceneField.
    public class SaveStorageTests
    {
        MemoryStorageService storage;
        SaveJson serializer;
        readonly SceneField forest = new SceneField("Forest");
        readonly SceneField lake = new SceneField("Lake");

        [SetUp]
        public void SetUp()
        {
            storage = new MemoryStorageService();
            serializer = new SaveJson();
            StartSession(CreateConfig());
        }

        [TearDown]
        public void TearDown()
        {
            SaveActions.Stop();
        }

        void StartSession(SaveSystemConfigSO config)
        {
            SaveActions.Stop();
            SaveActions.Start(new SaveSession(config, storage, serializer, new FakeSceneInfo(), new FakeClock().Now));
        }

        string SaveFileText(string fileName, int volume, string saveId = "volume")
        {
            SaveFileData saveFile = new SaveFileData(fileName);
            saveFile.Entries[saveId] = new SaveFileEntry { Name = saveId, Data = volume };
            Assert.IsTrue(serializer.TrySerialize(saveFile, out string text));
            return text;
        }

        int VolumeIn(string text, string saveId = "volume")
        {
            Assert.IsTrue(serializer.TryDeserialize(text, out SaveFileData saveFile));
            return saveFile.Entries[saveId].Data.ToObject<int>();
        }

        [Test]
        public void WriteText_ThenReadText_GlobalSaveFile_GivesTheSameData()
        {
            Assert.IsTrue(SaveStorage.WriteText<SaveFiles.Settings>(SaveFileText(SettingsFile, 7)));

            Assert.IsTrue(SaveStorage.ReadText<SaveFiles.Settings>(out string json));

            Assert.AreEqual(7, VolumeIn(json));
            Assert.IsTrue(storage.Exists("Global/Settings"));
        }

        [Test]
        public void ReadText_NothingSavedYet_ReturnsFalseWithoutLogging()
        {
            Assert.IsFalse(SaveStorage.ReadText<SaveFiles.Settings>(out string json));

            Assert.IsNull(json);
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void WriteText_TextThatIsNotASaveFile_WritesNothingAndSaysWhy()
        {
            SaveLogAssert.Expect(LogType.Error, new Regex("Global/Settings.*not a valid save file"));

            Assert.IsFalse(SaveStorage.WriteText<SaveFiles.Settings>("{ this is not json"));

            Assert.IsFalse(storage.Exists("Global/Settings"));
        }

        [Test]
        public void WriteText_KeepsABackupWhenTheRowSaysSo()
        {
            SaveStorage.WriteText<SaveFiles.Settings>(SaveFileText(SettingsFile, 1));
            SaveStorage.WriteText<SaveFiles.Settings>(SaveFileText(SettingsFile, 2));

            Assert.IsTrue(storage.Exists("Backups/Global/Settings"));
        }

        [Test]
        public void GameProfileSaveFile_UsesTheOpenGameProfile()
        {
            GameProfile profile = SaveActions.GameProfiles.CreateNew();
            profile.Open();

            Assert.IsTrue(SaveStorage.WriteText<TestGameFile>(SaveFileText(GameFile, 3)));

            Assert.IsTrue(storage.Exists($"GameProfiles/{profile.Id}/Game"));
            Assert.IsTrue(SaveStorage.ReadText<TestGameFile>(out string json));
            Assert.AreEqual(3, VolumeIn(json));
        }

        [Test]
        public void GameProfileSaveFile_NoGameProfileOpen_LogsAnErrorThatSaysToPassOne()
        {
            SaveLogAssert.Expect(LogType.Error, new Regex("SaveStorage.ReadText<TestGameFile>.*no game profile is open.*or pass one"));

            Assert.IsFalse(SaveStorage.ReadText<TestGameFile>(out string _));
        }

        [Test]
        public void GameProfileSaveFile_OfAnotherGameProfile_IsReadWithoutOpeningIt()
        {
            GameProfile first = SaveActions.GameProfiles.CreateNew();
            GameProfile second = SaveActions.GameProfiles.CreateNew();
            second.Open();

            SaveStorage.WriteText<TestGameFile>(SaveFileText(GameFile, 11), profile: first);

            Assert.IsTrue(SaveStorage.ReadText<TestGameFile>(out string json, profile: first));
            Assert.AreEqual(11, VolumeIn(json));
            Assert.IsTrue(second.IsOpen, "Reading another game profile's file must not open it.");
        }

        [Test]
        public void SceneSaveFile_OfAGivenGameProfile_IsReadForOneScene()
        {
            GameProfile profile = SaveActions.GameProfiles.CreateNew();

            SaveStorage.WriteText<TestChestsFile>(SaveFileText(ChestsFile, 4), forest, profile);

            Assert.IsTrue(storage.Exists($"GameProfiles/{profile.Id}/Scenes/Forest/Chests"));
            Assert.IsTrue(SaveStorage.ReadText<TestChestsFile>(out string json, forest, profile));
            Assert.AreEqual(4, VolumeIn(json));
            Assert.IsFalse(SaveStorage.ReadText<TestChestsFile>(out string _, lake, profile));
        }

        [Test]
        public void SceneSaveFile_UsesTheOpenGameProfile_WhenNoneIsGiven()
        {
            GameProfile profile = SaveActions.GameProfiles.CreateNew();
            profile.Open();

            Assert.IsTrue(SaveStorage.WriteText<TestChestsFile>(SaveFileText(ChestsFile, 6), forest));

            Assert.IsTrue(storage.Exists($"GameProfiles/{profile.Id}/Scenes/Forest/Chests"));
            Assert.IsTrue(SaveStorage.ReadText<TestChestsFile>(out string json, forest));
            Assert.AreEqual(6, VolumeIn(json));
        }

        [Test]
        public void SceneForAFileThatIsNotASceneFile_LogsOneError_AndDoesNothing()
        {
            SaveLogAssert.Expect(LogType.Error, new Regex("SaveStorage.WriteText<Settings>.*not a Scene save file.*leave the scene out"));

            Assert.IsFalse(SaveStorage.WriteText<SaveFiles.Settings>(SaveFileText(SettingsFile, 1), forest));

            Assert.IsFalse(storage.Exists("Global/Settings"));
        }

        [Test]
        public void GameProfileForAGlobalFile_LogsOneError_AndDoesNothing()
        {
            GameProfile profile = SaveActions.GameProfiles.CreateNew();
            SaveLogAssert.Expect(LogType.Error, new Regex("SaveStorage.WriteText<Settings>.*Global.*every game profile shares it.*leave the game profile out"));

            Assert.IsFalse(SaveStorage.WriteText<SaveFiles.Settings>(SaveFileText(SettingsFile, 1), profile: profile));

            Assert.IsFalse(storage.Exists("Global/Settings"));
        }

        [Test]
        public void SceneFileWithNoScene_LogsOneError_ThatSaysToPassASceneField()
        {
            GameProfile profile = SaveActions.GameProfiles.CreateNew();
            profile.Open();
            SaveLogAssert.Expect(LogType.Error, new Regex("SaveStorage.ReadText.*TestChestsFile.*kept per scene.*SceneField"));

            Assert.IsFalse(SaveStorage.ReadText<TestChestsFile>(out string _));
        }

        [Test]
        public void SceneFieldWithNoSceneName_LogsOneError_AndDoesNothing()
        {
            GameProfile profile = SaveActions.GameProfiles.CreateNew();
            profile.Open();
            SaveLogAssert.Expect(LogType.Error, new Regex("SaveStorage.ReadText.*TestChestsFile.*kept per scene.*the scene has no name"));

            Assert.IsFalse(SaveStorage.ReadText<TestChestsFile>(out string _, new SceneField(string.Empty)));
        }

        [Test]
        public void Delete_RemovesTheSaveFile_AndItsBackup()
        {
            SaveStorage.WriteText<SaveFiles.Settings>(SaveFileText(SettingsFile, 1));
            SaveStorage.WriteText<SaveFiles.Settings>(SaveFileText(SettingsFile, 2));
            Assert.IsTrue(storage.Exists("Backups/Global/Settings"));

            Assert.IsTrue(SaveStorage.Delete<SaveFiles.Settings>());

            Assert.IsFalse(storage.Exists("Global/Settings"));
            Assert.IsFalse(storage.Exists("Backups/Global/Settings"), "A backup left behind loads on the next read, as if the file were missing.");
            Assert.IsFalse(SaveStorage.ReadText<SaveFiles.Settings>(out string _));
        }

        [Test]
        public void WriteText_InPlayMode_RestoresTheRegisteredObjects_AndTheNextSaveKeepsTheNewText()
        {
            VolumeSetting volume = new VolumeSetting { Volume = 3 };
            SaveActions.Register(volume, "volume");
            SaveActions.SaveAll();

            SaveStorage.WriteText<SaveFiles.Settings>(SaveFileText(SettingsFile, 9));
            SaveActions.SaveAll();

            Assert.AreEqual(9, volume.Volume, "The registered object takes the new text, like Reload does.");
            Assert.IsTrue(SaveStorage.ReadText<SaveFiles.Settings>(out string json));
            Assert.AreEqual(9, VolumeIn(json), "The running session's old copy must not overwrite the new text.");
        }

        [Test]
        public void Delete_InPlayMode_TheNextSaveDoesNotWriteTheOldCopyBack()
        {
            SaveStorage.WriteText<SaveFiles.Settings>(SaveFileText(SettingsFile, 30, "boss-volume"));
            SaveActions.Register(new VolumeSetting { Volume = 3 }, "volume");
            SaveActions.SaveAll();

            SaveStorage.Delete<SaveFiles.Settings>();
            SaveActions.SaveAll();

            Assert.IsTrue(SaveStorage.ReadText<SaveFiles.Settings>(out string json));
            Assert.IsTrue(serializer.TryDeserialize(json, out SaveFileData saveFile));
            Assert.IsFalse(saveFile.Entries.ContainsKey("boss-volume"), "Deleted data came back from the running session's copy.");
            Assert.IsTrue(saveFile.Entries.ContainsKey("volume"));
        }

        // A3 row 3: one saved object in a file can be read and changed without the save system's internals.
        [Test]
        public void EditSavedObject_ChangesTheMatchingObject_AndWritesTheFile()
        {
            SaveFileData saveFile = new SaveFileData(SettingsFile);
            saveFile.Entries["other"] = new SaveFileEntry { Name = "other", Data = serializer.ToToken(5) };
            saveFile.Entries["sound"] = new SaveFileEntry { Name = "sound", Data = serializer.ToToken(new SoundData { Volume = 7 }) };
            Assert.IsTrue(serializer.TrySerialize(saveFile, out string text));
            SaveStorage.WriteText<SaveFiles.Settings>(text);

            bool edited = SaveStorage.EditSavedObject<SaveFiles.Settings, SoundData>(sound =>
            {
                sound.Volume = 9;
                return true;
            });

            Assert.IsTrue(edited);
            Assert.IsTrue(SaveStorage.ReadText<SaveFiles.Settings>(out string json));
            Assert.IsTrue(serializer.TryDeserialize(json, out SaveFileData written));
            Assert.AreEqual(9, written.Entries["sound"].Data["Volume"].ToObject<int>());
            Assert.AreEqual(5, written.Entries["other"].Data.ToObject<int>(), "Other objects in the file are kept.");
        }

        [Test]
        public void EditSavedObject_NoObjectMatches_ReturnsFalse_AndWritesNothing()
        {
            SaveStorage.WriteText<SaveFiles.Settings>(SaveFileText(SettingsFile, 7));

            bool edited = SaveStorage.EditSavedObject<SaveFiles.Settings, SoundData>(sound => false);

            Assert.IsFalse(edited);
            Assert.IsTrue(SaveStorage.ReadText<SaveFiles.Settings>(out string json));
            Assert.AreEqual(7, VolumeIn(json));
        }

        sealed class SoundData
        {
            public int Volume;
        }

        [Test]
        public void GetFilePath_WithMemoryStorage_IsNull()
        {
            // Memory storage has no files. The disk path is checked in SaveFileAccessTests.
            Assert.IsNull(SaveStorage.GetFilePath<SaveFiles.Settings>());
            Assert.IsNull(SaveStorage.GetFilePath<TestChestsFile>(forest, SaveActions.GameProfiles.CreateNew()));
        }
    }
}
