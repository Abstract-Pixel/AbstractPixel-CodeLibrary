using System;
using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>"Use my own menu" for Settings: the developer's prefab can be left by Back, like the made one.</summary>
    [Serializable]
    public class OnboardingOwnSettingsTests
    {
        private const string TEST_FOLDER = "Assets/ZZ_OwnSettingsTest";

        private UnityEngine.Object[] preloadedBefore;

        [SetUp]
        public void SetUp()
        {
            preloadedBefore = PlayerSettings.GetPreloadedAssets();
            AssetDatabase.DeleteAsset(TEST_FOLDER);
        }

        [TearDown]
        public void TearDown()
        {
            PlayerSettings.SetPreloadedAssets(preloadedBefore);
            AssetDatabase.DeleteAsset(TEST_FOLDER);
            AssetDatabase.Refresh();
        }

        [Test]
        public void OwnSettingsGetsBack()
        {
            GameObject own = new GameObject("My Settings");
            new GameObject("Panel").transform.SetParent(own.transform);
            AssetDatabase.CreateFolder("Assets", "ZZ_OwnSettingsTest");
            string ownPath = TEST_FOLDER + "/My Settings.prefab";
            GameObject ownPrefab = PrefabUtility.SaveAsPrefabAsset(own, ownPath);
            UnityEngine.Object.DestroyImmediate(own);
            OnboardingChoices choices = new OnboardingChoices();
            choices.SettingsFolder = TEST_FOLDER + "/GM";
            choices.Get(OnboardingMenuKind.Pause).IncludeSettings = true;
            choices.UseOwnSettingsMenu = true;
            choices.OwnSettingsPrefab = ownPrefab;

            OnboardingBuilder.Run(choices);

            GameObject saved = AssetDatabase.LoadAssetAtPath<GameObject>(ownPath);
            BackRequester back = saved.GetComponent<BackRequester>();
            Assert.IsNotNull(back, "The own Settings menu has no Back Requester on its root.");
            UnityEngine.Object state = new SerializedObject(back).FindProperty("state").objectReferenceValue;
            Assert.AreEqual("Settings", state == null ? null : state.name);
        }
    }
}
