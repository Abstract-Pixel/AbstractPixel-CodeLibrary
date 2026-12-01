using System;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Tests
{
    public class SaveSystemConfigSourceTests
    {
        Func<SaveSystemConfigSO> lookupBefore;
        SaveSystemConfigSO config;

        [SetUp]
        public void SetUp()
        {
            lookupBefore = SaveSystemConfigSource.EditorLookup;
            config = ScriptableObject.CreateInstance<SaveSystemConfigSO>();
        }

        [TearDown]
        public void TearDown()
        {
            SaveSystemConfigSource.EditorLookup = lookupBefore;
            UnityEngine.Object.DestroyImmediate(config);
        }

        [Test]
        public void Find_UsesTheEditorLookupFirst()
        {
            SaveSystemConfigSource.EditorLookup = () => config;

            Assert.AreSame(config, SaveSystemConfigSource.FindSaveSystemConfig());
        }

        [Test]
        public void Find_WithNoLookup_FindsAConfigThatIsLoaded()
        {
            SaveSystemConfigSource.EditorLookup = null;

            Assert.IsNotNull(SaveSystemConfigSource.FindSaveSystemConfig());
        }
    }
}
