using System;
using System.Collections.Generic;
using NUnit.Framework;
using static AbstractPixel.SaveSystem.Tests.SaveSystemTestKit;

namespace AbstractPixel.SaveSystem.Tests
{
    // OnSaveCompleted means "this file is safe on disk", so a "Saved" message never shows for a write that failed.
    public class SaveCompletedTests
    {
        FailingWritesStorage storage;
        FakeSceneInfo scene;
        readonly List<Type> savedFiles = new List<Type>();
        readonly List<Type> failedFiles = new List<Type>();

        [SetUp]
        public void SetUp()
        {
            storage = new FailingWritesStorage();
            savedFiles.Clear();
            failedFiles.Clear();
            scene = new FakeSceneInfo();
            SaveStartup.Start(CreateConfig(), storage, scene, () => 0d);
            SaveActions.GameProfiles.CreateNew().Open();
            SaveEventBus.OnSaveCompleted += RecordSave;
            SaveEventBus.OnSaveFailed += RecordFailure;
        }

        [TearDown]
        public void TearDown()
        {
            SaveEventBus.OnSaveCompleted -= RecordSave;
            SaveEventBus.OnSaveFailed -= RecordFailure;
            SaveStartup.Stop();
        }

        void RecordSave(Type saveFileClass)
        {
            savedFiles.Add(saveFileClass);
        }

        void RecordFailure(Type saveFileClass, string reason)
        {
            Assert.IsNotEmpty(reason, "OnSaveFailed must give a reason the game can show the player.");
            failedFiles.Add(saveFileClass);
        }

        [Test]
        public void SavingOneFile_WhoseWriteFails_RaisesNoSaveCompleted()
        {
            SaveActions.Register(new PlayerHealth { Current = 40 });
            storage.FailKeysEndingWith = "/" + GameFile;

            SaveActions.Save<TestGameFile>();

            CollectionAssert.IsEmpty(savedFiles);
        }

        [Test]
        public void SaveAll_WithOneFailedWrite_RaisesSaveCompletedOnlyForTheWrittenFile()
        {
            SaveActions.Register(new PlayerHealth { Current = 40 });
            SaveActions.Register(new VolumeSetting { Volume = 7 });
            storage.FailKeysEndingWith = "/" + GameFile;

            SaveActions.SaveAll();

            CollectionAssert.AreEqual(new[] { typeof(SaveFiles.Settings) }, savedFiles);
        }

        // A3 row 2: SaveAll raises OnSaveCompleted only for files it really wrote this time.
        [Test]
        public void SaveAll_FileWithNothingNewToWrite_RaisesNoSaveCompleted()
        {
            VolumeSetting volume = new VolumeSetting { Volume = 7 };
            SaveActions.Register(volume);
            SaveActions.SaveAll();
            savedFiles.Clear();

            SaveActions.Register(new PlayerHealth { Current = 40 });
            SaveActions.SaveAll();

            CollectionAssert.AreEqual(new[] { typeof(TestGameFile) }, savedFiles, "The Settings file had nothing new, so it was not written.");
        }

        [Test]
        public void SaveAll_WhenASceneFileFailsInOneSceneOnly_RaisesNoSaveCompletedForIt()
        {
            SaveActions.Register(new ChestState { IsOpen = true }, "forest-chest");
            scene.ActiveSceneName = "Cave";
            SaveActions.Register(new ChestState { IsOpen = true }, "cave-chest");
            storage.FailKeysEndingWith = "Scenes/Cave/Chests";

            SaveActions.SaveAll();

            CollectionAssert.DoesNotContain(savedFiles, typeof(TestChestsFile), "Part of the Chests file is not on disk, so it isn't saved.");
        }

        [Test]
        public void SavingOneFile_WithNothingChanged_StillRaisesSaveCompleted()
        {
            SaveActions.Save<TestGameFile>();

            CollectionAssert.AreEqual(new[] { typeof(TestGameFile) }, savedFiles);
        }

        // S7: OnSaveFailed, so the game can say "Save failed".
        [Test]
        public void SavingOneFile_WhoseWriteFails_RaisesOnSaveFailed()
        {
            SaveActions.Register(new PlayerHealth { Current = 40 });
            storage.FailKeysEndingWith = "/" + GameFile;

            SaveActions.Save<TestGameFile>();

            CollectionAssert.AreEqual(new[] { typeof(TestGameFile) }, failedFiles);
        }

        [Test]
        public void SaveAll_WithOneFailedWrite_RaisesOnSaveFailed_OnlyForThatFile()
        {
            SaveActions.Register(new PlayerHealth { Current = 40 });
            SaveActions.Register(new VolumeSetting { Volume = 7 });
            storage.FailKeysEndingWith = "/" + GameFile;

            SaveActions.SaveAll();

            CollectionAssert.AreEqual(new[] { typeof(TestGameFile) }, failedFiles);
        }

        [Test]
        public void SavingOneFile_ThatSucceeds_NeverRaisesOnSaveFailed()
        {
            SaveActions.Save<TestGameFile>();

            CollectionAssert.IsEmpty(failedFiles);
        }

        // Memory storage that refuses to write chosen keys, like a full disk would.
        sealed class FailingWritesStorage : IDataStorageService
        {
            readonly MemoryStorageService memory = new MemoryStorageService();

            public string FailKeysEndingWith;

            public bool Write(string key, string text, string backupKey = null)
            {
                bool shouldFail = FailKeysEndingWith != null && key.EndsWith(FailKeysEndingWith, StringComparison.Ordinal);
                return !shouldFail && memory.Write(key, text, backupKey);
            }

            public bool TryRead(string key, out string text) => memory.TryRead(key, out text);
            public bool Exists(string key) => memory.Exists(key);
            public bool Delete(string key) => memory.Delete(key);
            public bool DeleteAll(string keyPrefix) => memory.DeleteAll(keyPrefix);
            public IReadOnlyList<string> ListKeys(string keyPrefix) => memory.ListKeys(keyPrefix);
        }
    }
}
