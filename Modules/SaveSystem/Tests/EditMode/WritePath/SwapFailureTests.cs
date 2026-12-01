using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Tests
{
    // A Web build runs on one thread, so a wait there freezes the game and nothing can let go of the file meanwhile.
    // There a locked swap fails at once with one clear error, and the previous save stays.
    public class SwapFailureTests
    {
        const string Key = "Global/Settings";

        string temporaryRootFolder;

        [SetUp]
        public void SetUp()
        {
            temporaryRootFolder = TestFolders.CreateTemporaryFolderPath();
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(temporaryRootFolder))
            {
                Directory.Delete(temporaryRootFolder, true);
            }
        }

        [Test]
        public void SwapRetryDelays_OnASingleThreadedPlatform_AreNone_ElsewhereSomeAreKept()
        {
            CollectionAssert.IsEmpty(DiskStorageService.SwapRetryDelaysFor(isSingleThreaded: true));
            CollectionAssert.IsNotEmpty(DiskStorageService.SwapRetryDelaysFor(isSingleThreaded: false));
        }

        [Test]
        public void LockedSwap_WithNoRetryWaits_FailsAtOnce_WithOneClearError_AndKeepsThePreviousSave()
        {
            DiskStorageService disk = new DiskStorageService(temporaryRootFolder, FileExtension.json, Array.Empty<int>());
            disk.Write(Key, "previous");
            string path = disk.GetFilePath(Key);
            SaveLogAssert.Expect(LogType.Error, new Regex("Could not write the save key 'Global/Settings'.*no other program has the file open.*previous save is untouched"));

            Stopwatch timer = Stopwatch.StartNew();
            bool written;
            using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                written = disk.Write(Key, "new", "Backups/Global/Settings");
            }
            timer.Stop();

            Assert.IsFalse(written);
            Assert.Less(timer.ElapsedMilliseconds, 300, "No retry waits: the full set of waits elsewhere adds up to 910 ms.");
            Assert.IsTrue(disk.TryRead(Key, out string text));
            Assert.AreEqual("previous", text);
            Assert.IsFalse(File.Exists(path + ".tmp"), "A failed write must not leave a .tmp file behind.");
        }
    }
}
