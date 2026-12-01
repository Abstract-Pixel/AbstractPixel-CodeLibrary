using NUnit.Framework;
using UnityEngine;
using static AbstractPixel.SaveSystem.Tests.SaveSystemTestKit;

namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>
    /// A3 fix round: the save file class <c>SaveFiles.GameProfile</c> became <c>SaveFiles.GameProfileData</c> and
    /// <c>GameProfile.SlotNumber</c> became <c>GameProfile.ProfileNumber</c>. Data written before the rename is fixed text
    /// here, so these tests keep proving that old saves and old assets still load.
    /// </summary>
    public class OldNamesStillLoadTests
    {
        const string OldManifestText = @"{
  ""FormatVersion"": 2,
  ""GameProfileId"": ""abc123"",
  ""SlotNumber"": 3,
  ""DisplayName"": ""Old run"",
  ""CreatedUtc"": ""2026-01-01T10:00:00.0000000Z"",
  ""LastSavedUtc"": ""2026-01-02T10:00:00.0000000Z"",
  ""PlaytimeSeconds"": 42.0,
  ""LastScene"": ""Forest"",
  ""AppVersion"": ""1.0"",
  ""Custom"": {}
}";

        const string OldConfigRowText = @"{
  ""Name"": ""GameProfile"",
  ""Location"": 1,
  ""Backup"": true,
  ""StorageName"": ""GameProfile"",
  ""ClassFullName"": ""AbstractPixel.SaveSystem.SaveFiles+GameProfile"",
  ""ClassAssemblyName"": ""AbstractPixel.SaveSystem"",
  ""BuiltIn"": 2
}";

        const string OldFileReferenceText = @"{ ""classFullName"": ""AbstractPixel.SaveSystem.SaveFiles+GameProfile"" }";

        [Test]
        public void AManifestWrittenWithTheOldSlotNumberKey_LoadsAsTheGameProfileNumber()
        {
            MemoryStorageService storage = new MemoryStorageService();
            storage.Write(SavePathGenerator.GetGameProfileManifestKey("abc123"), OldManifestText);
            SaveStartup.Start(CreateConfig(), storage, new FakeSceneInfo(), new FakeClock().Now);

            GameProfile gameProfile = SaveActions.GameProfiles.Get(3);

            Assert.IsNotNull(gameProfile, "The old manifest text has slot number 3.");
            Assert.AreEqual(3, gameProfile.ProfileNumber);
            Assert.AreEqual("Old run", gameProfile.DisplayName);
            SaveStartup.Stop();
        }

        [Test]
        public void AConfigRowSavedWithTheOldClassName_StandsForTheRenamedClass_AndKeepsItsFileName()
        {
            SaveFileDefinition row = JsonUtility.FromJson<SaveFileDefinition>(OldConfigRowText);

            Assert.IsTrue(row.StandsFor(typeof(SaveFiles.GameProfileData)));
            Assert.AreEqual("GameProfile", row.FileName, "The file on disk keeps its name.");
        }

        [Test]
        public void ASaveFileReferenceSavedWithTheOldClassName_PointsAtTheRenamedClass()
        {
            SaveFileReference reference = JsonUtility.FromJson<SaveFileReference>(OldFileReferenceText);

            Assert.AreEqual(typeof(SaveFiles.GameProfileData).FullName, reference.ClassFullName);
            Assert.IsTrue(reference.IsSet);
        }
    }
}
