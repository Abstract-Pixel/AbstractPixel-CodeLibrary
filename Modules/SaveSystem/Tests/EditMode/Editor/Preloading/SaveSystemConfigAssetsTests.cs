using AbstractPixel.SaveSystem.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Tests
{
    // These change Player Settings > Preloaded Assets for a moment. TearDown puts the original list back.
    public class SaveSystemConfigAssetsTests
    {
        const string TestFolder = "Assets/SaveSystemPreloadTest";
        const string TestSettingsFolder = TestFolder + "/Settings";

        Object[] preloadedBefore;

        [SetUp]
        public void SetUp()
        {
            preloadedBefore = PlayerSettings.GetPreloadedAssets();
        }

        [TearDown]
        public void TearDown()
        {
            PlayerSettings.SetPreloadedAssets(preloadedBefore);
            AssetDatabase.DeleteAsset(TestFolder);
        }

        [Test]
        public void EnsurePreloaded_AddsTheConfigOnce_AndRemovesAnotherConfigAndEmptyEntries()
        {
            SaveSystemConfigSO first = SaveSystemConfigCreator.CreateOrFind(TestFolder + "/First.asset");
            SaveSystemConfigSO second = SaveSystemConfigCreator.CreateOrFind(TestFolder + "/Second.asset");
            PlayerSettings.SetPreloadedAssets(new Object[] { second, null, second });

            bool changed = SaveSystemConfigAssets.EnsurePreloaded(first);
            bool changedAgain = SaveSystemConfigAssets.EnsurePreloaded(first);

            Assert.IsTrue(changed);
            Assert.IsFalse(changedAgain);
            int configCount = 0;
            foreach (Object item in PlayerSettings.GetPreloadedAssets())
            {
                Assert.IsNotNull(item, "An empty entry was left in Preloaded Assets.");
                if (item is SaveSystemConfigSO)
                {
                    Assert.AreSame(first, item);
                    configCount += 1;
                }
            }
            Assert.AreEqual(1, configCount);
        }

        [Test]
        public void MoveOutOfResources_KeepsTheGuid_MovesTheFile_AndPreloadsIt()
        {
            string resourcesPath = TestFolder + "/Resources/SaveSystemConfig.asset";
            SaveSystemConfigSO config = SaveSystemConfigCreator.CreateOrFind(resourcesPath);
            string guidBefore = AssetDatabase.AssetPathToGUID(resourcesPath);

            string problem = SaveSystemConfigAssets.MoveOutOfResources(config, TestSettingsFolder);

            Assert.AreEqual(string.Empty, problem);
            string newPath = AssetDatabase.GetAssetPath(config);
            Assert.AreEqual(TestSettingsFolder + "/SaveSystemConfig.asset", newPath);
            Assert.AreEqual(guidBefore, AssetDatabase.AssetPathToGUID(newPath));
            CollectionAssert.Contains(PlayerSettings.GetPreloadedAssets(), config);
        }

        [Test]
        public void MoveOutOfResources_WhenTheConfigIsNotInResources_ChangesNothing()
        {
            string path = TestSettingsFolder + "/SaveSystemConfig.asset";
            SaveSystemConfigSO config = SaveSystemConfigCreator.CreateOrFind(path);

            string problem = SaveSystemConfigAssets.MoveOutOfResources(config, TestFolder + "/Elsewhere");

            Assert.AreEqual(string.Empty, problem);
            Assert.AreEqual(path, AssetDatabase.GetAssetPath(config));
        }
    }
}
