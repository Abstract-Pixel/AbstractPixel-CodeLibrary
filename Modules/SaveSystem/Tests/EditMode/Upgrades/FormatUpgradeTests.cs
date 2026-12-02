using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>
    /// A file written in an older format version goes through the library's format upgrade steps when it is read.
    /// The steps here are made up: format 0 kept the entries under "Items", format 1 under "Stuff", format 2 under "Entries".
    /// </summary>
    public class FormatUpgradeTests
    {
        const string Key = "Global/Settings";
        const string OtherKey = "Global/Input";
        const string BeforeUpgradeCopyKey = "Backups/before-v0-to-v2/Global/Settings";
        const string FormatZeroText = "{\"FormatVersion\":0,\"FileName\":\"Settings\",\"Items\":{\"volume\":{\"name\":\"volume\",\"data\":7}}}";
        const string NoNumberText = "{\"FileName\":\"Settings\",\"DataMap\":{\"volume\":7}}";
        const string NoNumberCopyKey = "Backups/before-v1-to-v2/Global/Settings";

        MemoryStorageService storage;

        [SetUp]
        public void SetUp()
        {
            storage = new MemoryStorageService();
        }

        static string Rename(string text, string oldName, string newName)
        {
            JObject file = JObject.Parse(text);
            file[newName] = file[oldName];
            file.Remove(oldName);
            return file.ToString();
        }

        // Listed newest first on purpose: the chain must still run them oldest first.
        static UpgradeChain WorkingSteps()
        {
            return new UpgradeChain(new IUpgradeStep[]
            {
                new FakeFormatUpgradeStep(1, text => Rename(text, "Stuff", "Entries")),
                new FakeFormatUpgradeStep(0, text => Rename(text, "Items", "Stuff"))
            });
        }

        SaveFileStore StoreWith(UpgradeChain formatSteps)
        {
            return new SaveFileStore(storage, new SaveJson(), formatSteps);
        }

        static Regex Mentions(params string[] parts)
        {
            return new Regex(string.Join(".*", parts.Select(Regex.Escape)));
        }

        static int VolumeOf(SaveFileData saveFile)
        {
            return (int)saveFile.Entries["volume"].Data;
        }

        [Test]
        public void OlderFormatVersion_RunsEveryStepInOrder_AndLoadsAsTheCurrentFormat()
        {
            storage.Write(Key, FormatZeroText);
            SaveFileStore store = StoreWith(WorkingSteps());

            Assert.IsTrue(store.TryRead(Key, out SaveFileData loaded));

            Assert.AreEqual(7, VolumeOf(loaded));
            Assert.AreEqual(SaveFileStore.CurrentFormatVersion, loaded.FormatVersion);
        }

        [Test]
        public void OlderFormatVersion_AfterSaving_IsStoredInTheCurrentFormat()
        {
            storage.Write(Key, FormatZeroText);
            SaveFileStore store = StoreWith(WorkingSteps());
            store.TryRead(Key, out SaveFileData loaded);

            Assert.IsTrue(store.Write(Key, loaded));

            Assert.IsTrue(storage.TryRead(Key, out string savedText));
            Assert.AreEqual(SaveFileStore.CurrentFormatVersion, (int)JObject.Parse(savedText)["FormatVersion"]);
        }

        [Test]
        public void OlderFormatVersion_CopiesTheOriginalToTheBeforeUpgradeBackup_AndSavingNeverChangesIt()
        {
            storage.Write(Key, FormatZeroText);
            SaveFileStore store = StoreWith(WorkingSteps());

            store.TryRead(Key, out SaveFileData loaded);
            Assert.IsTrue(storage.TryRead(BeforeUpgradeCopyKey, out string copiedText));
            Assert.AreEqual(FormatZeroText, copiedText);

            store.Write(Key, loaded);
            store.Write(Key, loaded);
            store.Delete(Key);

            Assert.IsTrue(storage.TryRead(BeforeUpgradeCopyKey, out string copiedTextAfterSaving));
            Assert.AreEqual(FormatZeroText, copiedTextAfterSaving);
        }

        [Test]
        public void MissingFormatStep_LogsOneErrorNamingTheFileAndTheMissingVersion_AndLoadsNothing()
        {
            storage.Write(Key, FormatZeroText);
            SaveFileStore store = StoreWith(new UpgradeChain(new IUpgradeStep[] { new FakeFormatUpgradeStep(0, text => Rename(text, "Items", "Stuff")) }));
            SaveLogAssert.Expect(LogType.Error, Mentions(Key, "format version 1 to 2", BeforeUpgradeCopyKey));

            Assert.IsFalse(store.TryRead(Key, out SaveFileData loaded));

            Assert.IsNull(loaded);
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void FileWithoutFormatVersion_CountsAsFormatVersionOne_AndRunsTheStepFromOne()
        {
            storage.Write(Key, NoNumberText);
            int stepRuns = 0;
            SaveFileStore store = StoreWith(new UpgradeChain(new IUpgradeStep[]
            {
                new FakeFormatUpgradeStep(1, text =>
                {
                    stepRuns++;
                    JObject file = JObject.Parse(text);
                    file["Entries"] = new JObject { ["volume"] = new JObject { ["name"] = "volume", ["data"] = 7 } };
                    file.Remove("DataMap");
                    return file.ToString();
                })
            }));

            Assert.IsTrue(store.TryRead(Key, out SaveFileData loaded));

            Assert.AreEqual(1, stepRuns);
            Assert.AreEqual(7, VolumeOf(loaded));
            Assert.AreEqual(SaveFileStore.CurrentFormatVersion, loaded.FormatVersion);
            Assert.IsTrue(storage.TryRead(NoNumberCopyKey, out string copiedText));
            Assert.AreEqual(NoNumberText, copiedText);
        }

        [Test]
        public void FileWithoutFormatVersion_AndNoStepFromOne_KeepsTheFile_LogsAnError_AndIsNotSavedOver()
        {
            storage.Write(Key, NoNumberText);
            SaveFileStore store = StoreWith(new UpgradeChain(new IUpgradeStep[] { }));
            SaveLogAssert.Expect(LogType.Error, Mentions(Key, "format version 1 to 2", NoNumberCopyKey));

            Assert.IsFalse(store.TryRead(Key, out SaveFileData loaded));

            Assert.IsNull(loaded);
            SaveLogAssert.Expect(LogType.Error, Mentions(Key, "not saved"));
            Assert.IsFalse(store.Write(Key, new SaveFileData("Settings")));
            Assert.IsTrue(storage.TryRead(Key, out string textOnDisk));
            Assert.AreEqual(NoNumberText, textOnDisk);
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void NewFile_IsWrittenWithTheCurrentFormatVersion()
        {
            SaveFileStore store = StoreWith(new UpgradeChain(new IUpgradeStep[] { }));

            Assert.IsTrue(store.Write(Key, new SaveFileData("Settings")));

            Assert.IsTrue(storage.TryRead(Key, out string text));
            Assert.AreEqual(SaveFileStore.CurrentFormatVersion, (int)JObject.Parse(text)["FormatVersion"]);
            Assert.IsTrue(store.TryRead(Key, out SaveFileData loaded));
            Assert.AreEqual("Settings", loaded.FileName);
        }

        [Test]
        public void FormatStepThatThrows_LoadsNothing_KeepsTheFile_AndRefusesToSaveOverIt()
        {
            storage.Write(Key, FormatZeroText);
            SaveFileStore store = StoreWith(new UpgradeChain(new IUpgradeStep[]
            {
                new FakeFormatUpgradeStep(0, text => throw new System.InvalidOperationException("format step exploded")),
                new FakeFormatUpgradeStep(1, text => Rename(text, "Stuff", "Entries"))
            }));
            SaveLogAssert.Expect(LogType.Error, Mentions(Key, nameof(FakeFormatUpgradeStep), "format version 0 to 1", "format step exploded", BeforeUpgradeCopyKey));

            Assert.IsFalse(store.TryRead(Key, out SaveFileData loaded));

            SaveLogAssert.Expect(LogType.Error, Mentions(Key, "not saved"));
            Assert.IsFalse(store.Write(Key, new SaveFileData("Settings")));
            Assert.IsTrue(storage.TryRead(Key, out string textOnDisk));
            Assert.AreEqual(FormatZeroText, textOnDisk);
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void FormatStepThatThrows_OtherFilesStillLoadAndSave()
        {
            storage.Write(Key, FormatZeroText);
            SaveFileStore store = StoreWith(new UpgradeChain(new IUpgradeStep[]
            {
                new FakeFormatUpgradeStep(0, text => throw new System.InvalidOperationException("format step exploded"))
            }));
            Assert.IsTrue(store.Write(OtherKey, new SaveFileData("Input")));
            SaveLogAssert.Expect(LogType.Error, Mentions(Key, "format step exploded"));
            store.TryRead(Key, out SaveFileData _);

            Assert.IsTrue(store.TryRead(OtherKey, out SaveFileData other));
            Assert.AreEqual("Input", other.FileName);
            Assert.IsTrue(store.Write(OtherKey, other));
        }

        // The file name and game profile ID name the file for save events and reloads. A step must not be able to get them wrong.
        static UpgradeChain StepThatBreaksTheFileIdentity()
        {
            return new UpgradeChain(new IUpgradeStep[]
            {
                new FakeFormatUpgradeStep(0, text => Rename(text, "Items", "Entries")),
                new FakeFormatUpgradeStep(1, text =>
                {
                    JObject file = JObject.Parse(text);
                    file["FileName"] = "SomeClassName";
                    file.Remove("ProfileID");
                    return file.ToString();
                })
            });
        }

        // Reads the file the way a game does, through LoadedSaveData, and returns the names events and Reload would see.
        IReadOnlyList<string> FileNamesSeenAfterReading(SaveFileAddress address)
        {
            LoadedSaveData loadedData = new LoadedSaveData(StoreWith(StepThatBreaksTheFileIdentity()), new SaveJson());
            loadedData.EnsureRead(address);
            return loadedData.FileNamesWithSavedData;
        }

        [Test]
        public void UpgradedGlobalFile_KeepsItsFileName_EvenWhenAStepChangedIt()
        {
            storage.Write(Key, FormatZeroText);

            IReadOnlyList<string> names = FileNamesSeenAfterReading(new SaveFileAddress(Key, "Settings", null));

            CollectionAssert.AreEqual(new[] { "Settings" }, names);
        }

        [Test]
        public void UpgradedGameProfileFile_KeepsItsFileName()
        {
            string profileKey = SavePathGenerator.GetSaveFileKey("Settings", SaveLocation.GameProfile, "abc123", null);
            storage.Write(profileKey, FormatZeroText);

            IReadOnlyList<string> names = FileNamesSeenAfterReading(new SaveFileAddress(profileKey, "Settings", "abc123"));

            CollectionAssert.AreEqual(new[] { "Settings" }, names);
        }

        [Test]
        public void UpgradedSceneFile_KeepsItsFileName()
        {
            string sceneKey = SavePathGenerator.GetSaveFileKey("Settings", SaveLocation.Scene, "abc123", "Forest");
            storage.Write(sceneKey, FormatZeroText);

            IReadOnlyList<string> names = FileNamesSeenAfterReading(new SaveFileAddress(sceneKey, "Settings", "abc123"));

            CollectionAssert.AreEqual(new[] { "Settings" }, names);
        }

        [Test]
        public void UpgradedFileLoadedFromItsBackup_KeepsItsFileName()
        {
            storage.Write(SavePathGenerator.GetBackupKey(Key), FormatZeroText);

            IReadOnlyList<string> names = FileNamesSeenAfterReading(new SaveFileAddress(Key, "Settings", null));

            CollectionAssert.AreEqual(new[] { "Settings" }, names);
        }

        // A space is not allowed in a key, so "Player Data" is stored as "Global/Player_Data". The name must still be
        // "Player Data", because events and Reload look the file up by its save file row's name, not by its key.
        [Test]
        public void UpgradedFileWithASpaceInItsName_KeepsItsRealName_SoReloadFindsIt()
        {
            string key = SavePathGenerator.GetSaveFileKey("Player Data", SaveLocation.Global, null, null);
            storage.Write(key, FormatZeroText);
            LoadedSaveData loadedData = new LoadedSaveData(StoreWith(StepThatBreaksTheFileIdentity()), new SaveJson());

            loadedData.EnsureRead(new SaveFileAddress(key, "Player Data", null));

            CollectionAssert.AreEqual(new[] { "Player Data" }, loadedData.FileNamesWithSavedData);
            loadedData.DropFilesNamed("Player Data");
            Assert.IsFalse(loadedData.IsRead(key));
        }
    }
}
