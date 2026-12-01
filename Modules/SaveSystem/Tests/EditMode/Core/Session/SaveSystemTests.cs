using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using static AbstractPixel.SaveSystem.Tests.SaveSystemTestKit;

namespace AbstractPixel.SaveSystem.Tests
{
    public class SaveSystemTests : SaveSystemSessionFixture
    {
        // S5: the Savable Bridge asks this to tell a spawned copy from one of the scene's own objects.
        [Test]
        public void IsSceneAlreadyReady_TracksSceneReadyAndSceneUnloaded()
        {
            Assert.IsFalse(SaveActions.Session.IsSceneAlreadyReady("Forest"));

            scene.SignalReady("Forest");
            Assert.IsTrue(SaveActions.Session.IsSceneAlreadyReady("Forest"));

            scene.Unload("Forest");
            Assert.IsFalse(SaveActions.Session.IsSceneAlreadyReady("Forest"));
        }

        [Test]
        public void DataLoadedFirst_RegisterRestoresRightAway()
        {
            string gameProfileId = CreateAndOpenGameProfile();
            PlayerHealth before = new PlayerHealth { Current = 40 };
            SaveActions.Register(before, "player-health");
            SaveActions.SaveAll();
            StartSession();
            SaveActions.GameProfiles.GetById(gameProfileId).Open();
            PlayerHealth after = new PlayerHealth();

            SaveActions.Register(after, "player-health");

            Assert.AreEqual(40, after.Current);
        }

        [Test]
        public void ObjectRegisteredFirst_OpeningTheGameProfileRestoresIt()
        {
            string gameProfileId = CreateAndOpenGameProfile();
            SaveActions.Register(new PlayerHealth { Current = 40 }, "player-health");
            SaveActions.SaveAll();
            StartSession();
            PlayerHealth health = new PlayerHealth();
            SaveActions.Register(health, "player-health");
            Assert.AreEqual(100, health.Current, "No game profile is open yet, so nothing restores.");

            SaveActions.GameProfiles.GetById(gameProfileId).Open();

            Assert.AreEqual(40, health.Current);
        }

        [Test]
        public void GlobalData_RestoresWithNoGameProfileOpen()
        {
            SaveActions.Register(new VolumeSetting { Volume = 2 }, "volume");
            SaveActions.SaveAll();
            StartSession();
            VolumeSetting volume = new VolumeSetting();

            SaveActions.Register(volume, "volume");

            Assert.AreEqual(2, volume.Volume);
            Assert.IsNull(SaveActions.GameProfiles.Current);
        }

        [Test]
        public void Unregister_CapturesTheLatestValues_SoALaterSaveAllWritesThem()
        {
            string gameProfileId = CreateAndOpenGameProfile();
            PlayerHealth health = new PlayerHealth();
            SaveActions.Register(health, "player-health");
            health.Current = 7;

            SaveActions.Unregister(health);
            health.Current = 99;
            SaveActions.SaveAll();

            Assert.AreEqual(7, StoredInt(GameKey(gameProfileId), "player-health"));
        }

        [Test]
        public void ObjectThatIsNotRegistered_KeepsItsStoredDataThroughSaveAll()
        {
            // Problem 3: v1 wrote only the objects registered right now.
            string gameProfileId = CreateAndOpenGameProfile();
            SaveActions.Register(new PlayerHealth { Current = 30 }, "boss-health");
            SaveActions.SaveAll();
            StartSession();
            SaveActions.GameProfiles.GetById(gameProfileId).Open();
            SaveActions.Register(new PlayerHealth { Current = 80 }, "player-health");

            SaveActions.SaveAll();

            Assert.AreEqual(30, StoredInt(GameKey(gameProfileId), "boss-health"));
            Assert.AreEqual(80, StoredInt(GameKey(gameProfileId), "player-health"));
        }

        [Test]
        public void OpeningAnotherGameProfile_DropsGameProfileAndSceneData_AndKeepsGlobalData()
        {
            string first = CreateAndOpenGameProfile();
            PlayerHealth health = new PlayerHealth { Current = 10 };
            VolumeSetting volume = new VolumeSetting { Volume = 3 };
            SaveActions.Register(health, "player-health");
            SaveActions.Register(volume, "volume");
            SaveActions.SaveAll();
            string second = SaveActions.GameProfiles.CreateNew("Second").Id;

            SaveActions.GameProfiles.GetById(second).Open();
            // The object was registered under the first game profile; registering again makes it part of the second.
            SaveActions.Register(health, "player-health");
            health.Current = 77;
            SaveActions.Unregister(volume);
            SaveActions.SaveAll();

            Assert.AreEqual(10, StoredInt(GameKey(first), "player-health"), "The first game profile's file must not change.");
            Assert.AreEqual(77, StoredInt(GameKey(second), "player-health"));
            Assert.AreEqual(3, StoredInt("Global/Settings", "volume"));
        }

        [Test]
        public void ObjectFromThePreviousGameProfile_NeverWritesIntoTheNewOne()
        {
            // Found by the Save Locations sample: switching game profiles, then reloading the scene, unregisters the old
            // scene's objects. Their capture must not put the previous game profile's data into the new one.
            CreateAndOpenGameProfile();
            PlayerHealth oldSceneHealth = new PlayerHealth();
            SaveActions.Register(oldSceneHealth, "player-health");
            // Changed after registering, so 10 is the first game profile's value, not a new-game value.
            oldSceneHealth.Current = 10;
            SaveActions.SaveAll();
            string second = SaveActions.GameProfiles.CreateNew("Second").Id;
            SaveActions.GameProfiles.GetById(second).Open();

            SaveActions.Unregister(oldSceneHealth);
            PlayerHealth newSceneHealth = new PlayerHealth();
            SaveActions.Register(newSceneHealth, "player-health");
            SaveActions.SaveAll();

            Assert.AreEqual(100, newSceneHealth.Current, "The new game profile has no saved health, so new-game health stays.");
            Assert.AreEqual(100, StoredInt(GameKey(second), "player-health"));
        }

        [Test]
        public void ObjectWithDataInTheNewGameProfile_IsRestoredAndThenBelongsToIt()
        {
            string first = CreateAndOpenGameProfile();
            PlayerHealth health = new PlayerHealth { Current = 30 };
            SaveActions.Register(health, "player-health");
            SaveActions.SaveAll();
            string second = SaveActions.GameProfiles.CreateNew("Second").Id;
            SaveActions.GameProfiles.GetById(second).Open();
            health.Current = 60;
            SaveActions.Register(health, "player-health");
            SaveActions.SaveAll();

            SaveActions.GameProfiles.GetById(first).Open();
            Assert.AreEqual(30, health.Current, "The first game profile has data, so opening it restores the object.");
            health.Current = 35;
            SaveActions.SaveAll();

            Assert.AreEqual(35, StoredInt(GameKey(first), "player-health"));
            Assert.AreEqual(60, StoredInt(GameKey(second), "player-health"));
        }

        [Test]
        public void SceneEntry_SavesUnderItsOwnScenesKey()
        {
            string gameProfileId = CreateAndOpenGameProfile();
            ChestState chest = new ChestState { IsOpen = true };
            SaveActions.Register(chest, "chest-1");
            scene.ActiveSceneName = "Town";

            SaveActions.SaveAll();

            Assert.IsTrue(storage.Exists($"GameProfiles/{gameProfileId}/Scenes/Forest/Chests"));
            Assert.IsFalse(storage.Exists($"GameProfiles/{gameProfileId}/Scenes/Town/Chests"));
        }

        [Test]
        public void ExceptionInOneRestore_IsLogged_AndTheOthersStillRestore()
        {
            string gameProfileId = CreateAndOpenGameProfile();
            SaveActions.Register(new ExplodingRestore(), "exploding");
            SaveActions.Register(new PlayerHealth { Current = 12 }, "player-health");
            SaveActions.SaveAll();
            StartSession();
            SaveActions.Register(new ExplodingRestore(), "exploding");
            PlayerHealth health = new PlayerHealth();
            SaveActions.Register(health, "player-health");
            SaveLogAssert.Expect(LogType.Error, new Regex("exploding.*ExplodingRestore.*restore exploded"));

            SaveActions.GameProfiles.GetById(gameProfileId).Open();

            Assert.AreEqual(12, health.Current);
        }
    }
}
