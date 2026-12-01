using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using static AbstractPixel.SaveSystem.Tests.SaveSystemTestKit;

namespace AbstractPixel.SaveSystem.Tests
{
    public class SaveSystemWriteTests : SaveSystemSessionFixture
    {
        [Test]
        public void SaveOneFile_WritesOnlyThatSaveFilesKeys()
        {
            string gameProfileId = CreateAndOpenGameProfile();
            SaveActions.Register(new VolumeSetting(), "volume");
            SaveActions.Register(new PlayerHealth(), "player-health");

            SaveActions.Save<SaveFiles.Settings>();

            Assert.IsTrue(storage.Exists("Global/Settings"));
            Assert.IsFalse(storage.Exists(GameKey(gameProfileId)));
        }

        [Test]
        public void Reload_ReadsTheSaveFileAgain_AndThrowsAwayChangesThatWerentSaved()
        {
            CreateAndOpenGameProfile();
            PlayerHealth health = new PlayerHealth { Current = 60 };
            VolumeSetting volume = new VolumeSetting { Volume = 3 };
            SaveActions.Register(health, "player-health");
            SaveActions.Register(volume, "volume");
            SaveActions.SaveAll();
            health.Current = 5;
            volume.Volume = 9;

            SaveActions.Reload<TestGameFile>();

            Assert.AreEqual(60, health.Current, "The GameProfile save file was read again.");
            Assert.AreEqual(9, volume.Volume, "Other save files are left alone.");
        }

        [Test]
        public void Reload_PicksUpAFileThatChangedOnDisk()
        {
            CreateAndOpenGameProfile();
            VolumeSetting volume = new VolumeSetting { Volume = 3 };
            SaveActions.Register(volume, "volume");
            SaveActions.SaveAll();
            // Another tool, such as the input rebinding screen, wrote the file directly.
            store.TryRead("Global/Settings", out SaveFileData file);
            file.Entries["volume"].Data = Newtonsoft.Json.Linq.JToken.FromObject(8);
            store.Write("Global/Settings", file);

            SaveActions.Reload<SaveFiles.Settings>();

            Assert.AreEqual(8, volume.Volume);
        }

        [Test]
        public void Forget_FindsTheObjectsEntryItself_AndStopsCapturingIt()
        {
            string gameProfileId = CreateAndOpenGameProfile();
            PlayerHealth coin = new PlayerHealth();
            SaveActions.Register(coin, "coin-1");
            SaveActions.SaveAll();

            SaveActions.Forget(coin);
            coin.Current = 1;
            SaveActions.SaveAll();

            Assert.IsTrue(store.TryRead(GameKey(gameProfileId), out SaveFileData file));
            Assert.IsFalse(file.Entries.ContainsKey("coin-1"));
        }

        [Test]
        public void MonoSaveActions_SavesTheSaveFileChosenInTheInspector()
        {
            string gameProfileId = CreateAndOpenGameProfile();
            SaveActions.Register(new VolumeSetting(), "volume");
            SaveActions.Register(new PlayerHealth(), "player-health");
            UnityEngine.GameObject buttonObject = new UnityEngine.GameObject("Save Button");
            MonoSaveActions saveActions = buttonObject.AddComponent<MonoSaveActions>();

            typeof(MonoSaveActions).GetField("chosenSaveFile", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(saveActions, SaveFileReference.To<SaveFiles.Settings>());

            saveActions.SaveChosenFile();

            Assert.IsTrue(storage.Exists("Global/Settings"));
            Assert.IsFalse(storage.Exists(GameKey(gameProfileId)));
            UnityEngine.Object.DestroyImmediate(buttonObject);
        }

        [Test]
        public void SaveAll_SkipsKeysThatDidNotChange()
        {
            string gameProfileId = CreateAndOpenGameProfile();
            SaveActions.Register(new PlayerHealth(), "player-health");
            SaveActions.SaveAll();
            storage.Delete(GameKey(gameProfileId));

            SaveActions.SaveAll();

            Assert.IsFalse(storage.Exists(GameKey(gameProfileId)), "Nothing changed, so the key must not be written again.");
        }

        [Test]
        public void Forget_RemovesTheEntryFromTheWrittenFile()
        {
            string gameProfileId = CreateAndOpenGameProfile();
            PlayerHealth coin = new PlayerHealth();
            SaveActions.Register(coin, "coin-1");
            SaveActions.Register(new PlayerHealth(), "coin-2");
            SaveActions.SaveAll();

            SaveActions.Forget(coin);
            // A forgotten object that is destroyed afterwards must not write itself back.
            SaveActions.Unregister(coin);
            SaveActions.SaveAll();

            Assert.IsTrue(store.TryRead(GameKey(gameProfileId), out SaveFileData file));
            CollectionAssert.AreEquivalent(new[] { "coin-2" }, file.Entries.Keys);
        }

        [Test]
        public void SaveAll_UpdatesTheOpenGameProfilesManifest()
        {
            clock.Seconds = 10;
            string gameProfileId = CreateAndOpenGameProfile();
            clock.Seconds = 25;
            scene.ActiveSceneName = "Castle";
            SaveActions.Register(new PlayerHealth { Current = 40 });

            SaveActions.SaveAll();

            Assert.IsTrue(SaveActions.Session.ProfileManager.TryGetManifest(gameProfileId, out GameProfileManifest manifest));
            Assert.AreEqual(15, manifest.PlaytimeSeconds);
            Assert.AreEqual("Castle", manifest.LastScene);
            Assert.IsFalse(string.IsNullOrEmpty(manifest.LastSavedUtc));
        }

        [Test]
        public void Events_GameProfileOpened_IsRaised()
        {
            string openedId = null;
            SaveEventBus.OnGameProfileOpened += profile => openedId = profile.Id;

            string gameProfileId = CreateAndOpenGameProfile();

            Assert.AreEqual(gameProfileId, openedId);
        }

        [Test]
        public void GameProfileOpened_SubscribingAfterItOpened_IsToldRightAway()
        {
            // AutoSetUp opens the game profile before the first scene loads, before any Awake can subscribe.
            string gameProfileId = CreateAndOpenGameProfile();
            string openedId = null;

            SaveEventBus.OnGameProfileOpened += profile => openedId = profile.Id;

            Assert.AreEqual(gameProfileId, openedId);
        }

        [Test]
        public void SavableWithNoSaveFileClass_SavesIntoTheGameProfileSaveFile()
        {
            string gameProfileId = CreateAndOpenGameProfile();
            SaveActions.Register(new SavedWithNoFileNamed { Value = 12 }, "no-file-named");

            SaveActions.SaveAll();

            Assert.AreEqual(12, StoredInt($"GameProfiles/{gameProfileId}/GameProfile", "no-file-named"));
        }

        class SavedWithNoFileNamed : ISavable<int>
        {
            public int Value;
            public int CaptureData() => Value;
            public void RestoreData(int _loadedData) => Value = _loadedData;
        }
    }
}
