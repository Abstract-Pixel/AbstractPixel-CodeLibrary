using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using static AbstractPixel.SaveSystem.Tests.SaveSystemTestKit;

namespace AbstractPixel.SaveSystem.Tests
{
    public abstract class SaveSystemSessionFixture
    {
        private protected MemoryStorageService storage;
        private protected FakeSceneInfo scene;
        private protected FakeClock clock;
        private protected SaveFileStore store;

        [SetUp]
        public void SetUp()
        {
            storage = new MemoryStorageService();
            scene = new FakeSceneInfo();
            clock = new FakeClock();
            store = new SaveFileStore(storage, new SaveJson());
            StartSession();
        }

        [TearDown]
        public void TearDown()
        {
            SaveActions.Stop();
        }

        // Starting a new session over the same storage is like quitting and relaunching the game.
        private protected void StartSession()
        {
            SaveActions.Stop();
            SaveActions.Start(new SaveSession(CreateConfig(), storage, new SaveJson(), scene, clock.Now));
        }

        private protected string CreateAndOpenGameProfile()
        {
            GameProfile profile = SaveActions.GameProfiles.CreateNew();
            profile.Open();
            return profile.Id;
        }

        private protected string GameKey(string gameProfileId) => $"GameProfiles/{gameProfileId}/Game";

        private protected int StoredInt(string key, string saveId)
        {
            Assert.IsTrue(store.TryRead(key, out SaveFileData file), $"Nothing stored at '{key}'.");
            return file.Entries[saveId].Data.ToObject<int>();
        }
    }
}
