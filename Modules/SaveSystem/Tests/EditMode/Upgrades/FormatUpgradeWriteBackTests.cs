using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>
    /// A file upgraded to the current format when it is read is written back by the next save, so the old text does
    /// not stay on disk and the upgrade steps do not run again on every load.
    /// </summary>
    public class FormatUpgradeWriteBackTests
    {
        const string Key = "Global/Settings";
        const string BeforeUpgradeCopyKey = "Backups/before-v0-to-v2/Global/Settings";
        const string FormatZeroText = "{\"FormatVersion\":0,\"FileName\":\"Settings\",\"Items\":{\"volume\":{\"name\":\"volume\",\"data\":7}}}";

        MemoryStorageService storage;
        int stepRuns;

        [SetUp]
        public void SetUp()
        {
            storage = new MemoryStorageService();
            stepRuns = 0;
        }

        SaveFileStore StoreThatCountsStepRuns()
        {
            UpgradeChain steps = new UpgradeChain(new IUpgradeStep[]
            {
                new FakeFormatUpgradeStep(0, text =>
                {
                    stepRuns++;
                    JObject file = JObject.Parse(text);
                    file["Entries"] = file["Items"];
                    file.Remove("Items");
                    return file.ToString();
                }),
                new FakeFormatUpgradeStep(1, text => text)
            });
            return new SaveFileStore(storage, new SaveJson(), steps);
        }

        LoadedSaveData ReadThroughLoadedData(SaveFileStore store)
        {
            LoadedSaveData loadedData = new LoadedSaveData(store, new SaveJson());
            loadedData.EnsureRead(new SaveFileAddress(Key, "Settings", null));
            return loadedData;
        }

        int StoredFormatVersion()
        {
            Assert.IsTrue(storage.TryRead(Key, out string text));
            return (int)JObject.Parse(text)["FormatVersion"];
        }

        [Test]
        public void UpgradedFile_IsMarkedChanged_SoTheNextSaveWritesIt()
        {
            storage.Write(Key, FormatZeroText);

            LoadedSaveData loadedData = ReadThroughLoadedData(StoreThatCountsStepRuns());

            CollectionAssert.AreEqual(new[] { Key }, loadedData.ChangedKeys);
        }

        [Test]
        public void UpgradedFile_AfterSaving_IsStoredInTheCurrentFormat()
        {
            storage.Write(Key, FormatZeroText);
            LoadedSaveData loadedData = ReadThroughLoadedData(StoreThatCountsStepRuns());

            Assert.IsTrue(loadedData.WriteChanged());

            Assert.AreEqual(SaveFileStore.CurrentFormatVersion, StoredFormatVersion());
        }

        [Test]
        public void UpgradedFile_AfterSaving_RunsNoFormatStepOnTheNextLoad()
        {
            storage.Write(Key, FormatZeroText);
            ReadThroughLoadedData(StoreThatCountsStepRuns()).WriteChanged();
            Assert.AreEqual(1, stepRuns);

            ReadThroughLoadedData(StoreThatCountsStepRuns());

            Assert.AreEqual(1, stepRuns);
        }

        [Test]
        public void UpgradedFile_AfterSaving_KeepsTheOriginalInTheBeforeUpgradeBackup()
        {
            storage.Write(Key, FormatZeroText);

            ReadThroughLoadedData(StoreThatCountsStepRuns()).WriteChanged();

            Assert.IsTrue(storage.TryRead(BeforeUpgradeCopyKey, out string copiedText));
            Assert.AreEqual(FormatZeroText, copiedText);
        }

        [Test]
        public void FileAlreadyInTheCurrentFormat_IsNotMarkedChanged()
        {
            SaveFileStore store = StoreThatCountsStepRuns();
            store.Write(Key, new SaveFileData("Settings"));

            LoadedSaveData loadedData = ReadThroughLoadedData(store);

            CollectionAssert.IsEmpty(loadedData.ChangedKeys);
            Assert.AreEqual(0, stepRuns);
        }

        [Test]
        public void MissingFile_IsNotMarkedChanged()
        {
            LoadedSaveData loadedData = ReadThroughLoadedData(StoreThatCountsStepRuns());

            CollectionAssert.IsEmpty(loadedData.ChangedKeys);
        }

        [Test]
        public void UpgradedFile_ReadTwiceBeforeSaving_IsStillWrittenOnce_AndKeepsTheFirstBackup()
        {
            storage.Write(Key, FormatZeroText);
            SaveFileStore store = StoreThatCountsStepRuns();
            ReadThroughLoadedData(store);

            LoadedSaveData secondRead = ReadThroughLoadedData(store);
            Assert.IsTrue(secondRead.WriteChanged());

            Assert.AreEqual(SaveFileStore.CurrentFormatVersion, StoredFormatVersion());
            Assert.IsTrue(storage.TryRead(BeforeUpgradeCopyKey, out string copiedText));
            Assert.AreEqual(FormatZeroText, copiedText);
            CollectionAssert.IsEmpty(ReadThroughLoadedData(store).ChangedKeys);
        }

        [Test]
        public void FormatStepThatThrows_FileIsNotMarkedChanged_AndStaysAsItWas()
        {
            storage.Write(Key, FormatZeroText);
            SaveFileStore store = new SaveFileStore(storage, new SaveJson(), new UpgradeChain(new IUpgradeStep[]
            {
                new FakeFormatUpgradeStep(0, text => throw new System.InvalidOperationException("format step exploded"))
            }));
            SaveLogAssert.Expect(LogType.Error, new Regex("format step exploded"));

            LoadedSaveData loadedData = ReadThroughLoadedData(store);
            loadedData.WriteChanged();

            CollectionAssert.IsEmpty(loadedData.ChangedKeys);
            Assert.IsTrue(storage.TryRead(Key, out string textOnDisk));
            Assert.AreEqual(FormatZeroText, textOnDisk);
            LogAssert.NoUnexpectedReceived();
        }
    }
}
