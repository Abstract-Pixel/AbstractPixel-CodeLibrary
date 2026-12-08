using System.Collections.Generic;
using AbstractPixel.Settings.Editor;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace AbstractPixel.Settings.Tests
{
    /// <summary>Brightness and Motion Blur do nothing on a camera whose Post Processing is off, so scene setup must turn it on.</summary>
    public class SceneSetupPostProcessingTests
    {
        private Scene scene;
        private GameObject mainCamera;
        private readonly List<ISettingBackend> settings = new List<ISettingBackend>();

        [SetUp]
        public void MakeSceneWithACameraThatHasPostProcessingOff()
        {
            scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            settings.Clear();
            mainCamera = new GameObject("Main Camera", typeof(Camera), typeof(UniversalAdditionalCameraData));
            mainCamera.tag = "MainCamera";
            mainCamera.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing = false;
        }

        [Test]
        public void BrightnessOn_AndPostProcessingOff_CountsAsAMissingPart()
        {
            settings.Add(new BrightnessSetting());

            SceneSetupPlan plan = SceneSetupPlan.Find(scene, settings);

            Assert.AreEqual(1, plan.Missing.Count);
            Assert.AreEqual("Post Processing on Main Camera", plan.Missing[0].Label);
        }

        [Test]
        public void Setup_TurnsPostProcessingOn_AndASecondRunAddsNothing()
        {
            settings.Add(new BrightnessSetting());

            SceneSetupRunner.Apply(scene, settings);
            SceneSetupResult second = SceneSetupRunner.Apply(scene, settings);

            Assert.IsTrue(mainCamera.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing);
            Assert.AreEqual(0, second.Added.Count);
        }

        [Test]
        public void NoVolumeSetting_LeavesPostProcessingAlone()
        {
            settings.Add(new FOVSettingForPostProcessingTests());

            SceneSetupPlan plan = SceneSetupPlan.Find(scene, settings);

            Assert.IsFalse(plan.Missing.Exists(_part => _part.ApplierType == null));
        }

        [Test]
        public void ACameraWithNoUrpCameraData_AlsoNeedsPostProcessingOn()
        {
            Object.DestroyImmediate(mainCamera.GetComponent<UniversalAdditionalCameraData>());
            settings.Add(new BrightnessSetting());

            SceneSetupRunner.Apply(scene, settings);

            Assert.IsTrue(mainCamera.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing);
        }

        private class FOVSettingForPostProcessingTests : FOVSetting
        {
        }
    }
}
