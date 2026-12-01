using NUnit.Framework;
using static AbstractPixel.SaveSystem.Tests.SaveSystemTestKit;

namespace AbstractPixel.SaveSystem.Tests
{
    // A save writes each changed file once, and the same swap keeps the previous text as the backup. The store trusts
    // the text it already read and checked, so a save never reads or parses the file again.
    public class WriteOnceTests
    {
        const string SettingsKey = "Global/Settings";
        const string SettingsBackupKey = "Backups/Global/Settings";

        CountingStorage storage;
        SaveJson serializer;

        [SetUp]
        public void SetUp()
        {
            storage = new CountingStorage();
            serializer = new SaveJson();
            SaveStartup.Start(CreateConfig(), storage, new FakeSceneInfo(), () => 0d);
        }

        [TearDown]
        public void TearDown()
        {
            SaveStartup.Stop();
        }

        string ManifestKey => SavePathGenerator.GetGameProfileManifestKey(SaveActions.GameProfiles.Current.Id);

        int StoredVolume(string key)
        {
            Assert.IsTrue(storage.TryRead(key, out string text));
            Assert.IsTrue(serializer.TryDeserialize(text, out SaveFileData file));
            return (int)serializer.FromToken(file.Entries["VolumeSetting"].Data, typeof(int));
        }

        [Test]
        public void SaveAll_WithOneChangedFile_WritesItOnce_KeepsThePreviousTextAsItsBackup_AndNeverReadsItAgain()
        {
            VolumeSetting volume = new VolumeSetting { Volume = 5 };
            SaveActions.Register(volume);
            SaveActions.SaveAll();
            storage.ForgetCounts();

            volume.Volume = 9;
            SaveActions.SaveAll();

            Assert.AreEqual(1, storage.WritesOf(SettingsKey), "One durable write for the changed file.");
            Assert.AreEqual(0, storage.WritesOf(SettingsBackupKey), "The backup comes from the same swap, not a second write.");
            Assert.AreEqual(SettingsBackupKey, storage.BackupKeyByWrittenKey[SettingsKey]);
            Assert.AreEqual(0, storage.ReadsOf(SettingsKey), "The save trusts the text it already read and checked.");
            Assert.AreEqual(9, StoredVolume(SettingsKey));
            Assert.AreEqual(5, StoredVolume(SettingsBackupKey));
        }

        [Test]
        public void SaveAll_WithNothingChanged_WritesNoFileAtAll_ManifestIncluded()
        {
            SaveActions.GameProfiles.CreateNew().Open();
            SaveActions.Register(new PlayerHealth { Current = 40 });
            SaveActions.Register(new VolumeSetting { Volume = 7 });
            SaveActions.SaveAll();
            storage.ForgetCounts();

            SaveActions.SaveAll();

            CollectionAssert.IsEmpty(storage.WrittenKeys);
        }

        [Test]
        public void SaveAll_WithOnlyAGlobalFileChanged_LeavesTheGameProfileManifestAlone()
        {
            SaveActions.GameProfiles.CreateNew().Open();
            VolumeSetting volume = new VolumeSetting { Volume = 7 };
            SaveActions.Register(volume);
            SaveActions.Register(new PlayerHealth { Current = 40 });
            SaveActions.SaveAll();
            storage.ForgetCounts();

            volume.Volume = 8;
            SaveActions.SaveAll();

            Assert.AreEqual(0, storage.WritesOf(ManifestKey));
        }

        [Test]
        public void SaveAll_WithAGameProfileFileChanged_WritesTheManifestOnce()
        {
            SaveActions.GameProfiles.CreateNew().Open();
            PlayerHealth health = new PlayerHealth { Current = 40 };
            SaveActions.Register(health);
            SaveActions.SaveAll();
            storage.ForgetCounts();

            health.Current = 30;
            SaveActions.SaveAll();

            Assert.AreEqual(1, storage.WritesOf(ManifestKey));
        }
    }
}
