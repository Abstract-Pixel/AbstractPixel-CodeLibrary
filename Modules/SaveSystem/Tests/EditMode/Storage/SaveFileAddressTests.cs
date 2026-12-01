using System.Text.RegularExpressions;
using AbstractPixel.Core;
using NUnit.Framework;
using UnityEngine;
using static AbstractPixel.SaveSystem.Tests.SaveSystemTestKit;

namespace AbstractPixel.SaveSystem.Tests
{
    // One address module turns a save file, a game profile and a scene into a storage key. The running session and
    // SaveStorage both ask it, so every wrong combination gives the same error text from both.
    public class SaveFileAddressTests
    {
        readonly SceneField forest = new SceneField("Forest");

        SaveSystemConfigSO config;
        FakeSceneInfo scene;
        SaveFileLookup saveFiles;
        SaveFileAddresses addresses;

        [SetUp]
        public void SetUp()
        {
            config = CreateConfig();
            scene = new FakeSceneInfo();
            SaveActions.Start(new SaveSession(config, new MemoryStorageService(), new SaveJson(), scene, new FakeClock().Now));
            saveFiles = new SaveFileLookup(config);
            addresses = new SaveFileAddresses(saveFiles, SaveActions.Session.ProfileManager);
        }

        [TearDown]
        public void TearDown()
        {
            SaveActions.Stop();
        }

        string ProblemFor<TFile>(SaveFileTarget target)
        {
            Assert.IsTrue(saveFiles.TryGetDefinition(typeof(TFile), out SaveFileDefinition definition));
            Assert.IsFalse(addresses.TryGetAddress(definition, target, out SaveFileAddress _, out string problem));
            Assert.IsNotEmpty(problem);
            return problem;
        }

        static void ExpectSaveStorageError(string call, string problem)
        {
            SaveLogAssert.Expect(LogType.Error, new Regex("^" + Regex.Escape($"[SaveSystem] {call}: {problem}") + "$"));
        }

        [Test]
        public void OpenGameProfile_GivesTheKeyOfEachSaveLocation()
        {
            GameProfile profile = SaveActions.GameProfiles.CreateNew();
            profile.Open();
            Assert.IsTrue(saveFiles.TryGetDefinition(typeof(TestChestsFile), out SaveFileDefinition chests));

            Assert.IsTrue(addresses.TryGetAddress(chests, SaveFileTarget.In(forest), out SaveFileAddress address, out string problem));

            Assert.IsNull(problem);
            Assert.AreEqual(SavePathGenerator.GetSaveFileKey(chests.FileName, SaveLocation.Scene, profile.Id, "Forest"), address.Key);
            Assert.AreEqual(profile.Id, address.GameProfileId);
        }

        [Test]
        public void SceneForAFileThatIsNotASceneFile_GivesTheSameErrorThroughSaveStorage()
        {
            string problem = ProblemFor<SaveFiles.Settings>(SaveFileTarget.In(forest));
            StringAssert.Contains("leave the scene out", problem);
            ExpectSaveStorageError("SaveStorage.ReadText<Settings>", problem);

            Assert.IsFalse(SaveStorage.ReadText<SaveFiles.Settings>(out string _, forest));
        }

        [Test]
        public void GameProfileForAGlobalFile_GivesTheSameErrorThroughSaveStorage()
        {
            GameProfile profile = SaveActions.GameProfiles.CreateNew();
            string problem = ProblemFor<SaveFiles.Settings>(SaveFileTarget.Of(profile));
            StringAssert.Contains("leave the game profile out", problem);
            ExpectSaveStorageError("SaveStorage.ReadText<Settings>", problem);

            Assert.IsFalse(SaveStorage.ReadText<SaveFiles.Settings>(out string _, profile: profile));
        }

        [Test]
        public void NoGameProfileOpenOrGiven_GivesTheSameErrorThroughSaveStorage()
        {
            string problem = ProblemFor<TestGameFile>(SaveFileTarget.OpenGameProfile);
            StringAssert.Contains("no game profile is open", problem);
            ExpectSaveStorageError("SaveStorage.ReadText<TestGameFile>", problem);

            Assert.IsFalse(SaveStorage.ReadText<TestGameFile>(out string _));
        }

        [Test]
        public void SceneFileWithANullOrEmptySceneField_GivesTheSameErrorThroughSaveStorage()
        {
            SaveActions.GameProfiles.CreateNew().Open();
            string nullSceneProblem = ProblemFor<TestChestsFile>(SaveFileTarget.In((SceneField)null));
            string emptySceneProblem = ProblemFor<TestChestsFile>(SaveFileTarget.In(new SceneField("")));
            Assert.AreEqual(nullSceneProblem, emptySceneProblem);
            ExpectSaveStorageError("SaveStorage.ReadText<TestChestsFile>", nullSceneProblem);

            Assert.IsFalse(SaveStorage.ReadText<TestChestsFile>(out string _, new SceneField("")));
        }

        [Test]
        public void SceneFileRegisteredWithNoActiveScene_GivesTheSameErrorThroughTheSession()
        {
            SaveActions.GameProfiles.CreateNew().Open();
            string problem = ProblemFor<TestChestsFile>(SaveFileTarget.In((SceneField)null));
            scene.ActiveSceneName = null;
            SaveLogAssert.Expect(LogType.Error, new Regex(Regex.Escape(problem) + "$"));

            SaveActions.Register(new ChestState(), "chest-1");
        }
    }
}
