using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using static AbstractPixel.SaveSystem.Tests.SaveSystemTestKit;

namespace AbstractPixel.SaveSystem.Tests
{
    // SaveFileAccess is what SaveStorage uses when no save system is running, such as in editor tools.
    public class SaveFileAccessTests
    {
        string temporaryRootFolder;
        SaveFileAccess files;

        [SetUp]
        public void SetUp()
        {
            temporaryRootFolder = TestFolders.CreateTemporaryFolderPath();
            files = SaveFileAccess.FromConfig(CreateConfig(), new DiskStorageService(temporaryRootFolder, FileExtension.json));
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
        public void GetFilePath_GlobalSaveFile_IsInTheGlobalFolder()
        {
            string path = files.GetFilePath(typeof(SaveFiles.Settings), SaveFileTarget.OpenGameProfile, nameof(SaveStorage.GetFilePath));

            Assert.AreEqual(Path.Combine(Path.GetFullPath(temporaryRootFolder), "Global", "Settings.json"), path);
        }

        [Test]
        public void GameProfiles_WithNoRunningSession_AreReadFromDisk()
        {
            GameProfile created = files.GameProfiles.CreateNew();

            SaveFileAccess sameFolder = SaveFileAccess.FromConfig(CreateConfig(), new DiskStorageService(temporaryRootFolder, FileExtension.json));

            Assert.AreEqual(1, sameFolder.GameProfiles.All.Count);
            Assert.AreEqual(created.DisplayName, sameFolder.GameProfiles.All[0].DisplayName);
        }

        [Test]
        public void FromConfig_WithCompactFileFormat_WritesCompactFiles()
        {
            SaveSystemConfigSO config = CreateConfig();
            typeof(SaveSystemConfigSO)
                .GetField("<FileFormat>k__BackingField", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .SetValue(config, SaveFileFormat.AlwaysCompact);
            MemoryStorageService memoryStorage = new MemoryStorageService();
            SaveFileAccess compactFiles = SaveFileAccess.FromConfig(config, memoryStorage);

            compactFiles.GameProfiles.CreateNew();

            IReadOnlyList<string> keys = memoryStorage.ListKeys(string.Empty);
            Assert.That(keys.Count, Is.GreaterThan(0));
            foreach (string key in keys)
            {
                memoryStorage.TryRead(key, out string text);
                Assert.That(text, Does.Not.Contain("\n"), $"'{key}' should be one compact line.");
            }
        }
    }
}
