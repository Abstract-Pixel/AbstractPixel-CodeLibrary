using AbstractPixel.Core.Editor;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Tests
{
    public class PreloadedAssetsListTests
    {
        SaveSystemConfigSO configA;
        SaveSystemConfigSO configB;
        Material otherAsset;

        [SetUp]
        public void SetUp()
        {
            configA = ScriptableObject.CreateInstance<SaveSystemConfigSO>();
            configB = ScriptableObject.CreateInstance<SaveSystemConfigSO>();
            otherAsset = new Material(Shader.Find("Hidden/InternalErrorShader"));
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(configA);
            Object.DestroyImmediate(configB);
            Object.DestroyImmediate(otherAsset);
        }

        [Test]
        public void WithOnly_WhenTheConfigIsMissing_AddsItOnce()
        {
            Object[] result = PreloadedAssetsList.WithOneAssetOfType(new Object[] { otherAsset }, configA);

            CollectionAssert.AreEqual(new Object[] { otherAsset, configA }, result);
        }

        [Test]
        public void WithOnly_RemovesDuplicatesOfTheConfig()
        {
            Object[] result = PreloadedAssetsList.WithOneAssetOfType(new Object[] { configA, otherAsset, configA }, configA);

            CollectionAssert.AreEqual(new Object[] { configA, otherAsset }, result);
        }

        [Test]
        public void WithOnly_RemovesOtherConfigsAndEmptyEntries_ButKeepsOtherAssets()
        {
            Object[] result = PreloadedAssetsList.WithOneAssetOfType(new Object[] { configB, null, otherAsset }, configA);

            CollectionAssert.AreEqual(new Object[] { otherAsset, configA }, result);
        }

        [Test]
        public void WithOnly_WhenTheListIsAlreadyRight_ChangesNothing()
        {
            Object[] already = { otherAsset, configA };

            Object[] result = PreloadedAssetsList.WithOneAssetOfType(already, configA);

            Assert.IsTrue(PreloadedAssetsList.HaveSameAssetsInSameOrder(already, result));
        }
    }
}
