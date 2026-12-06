using System;
using System.Collections.Generic;
using AbstractPixel.Settings.Editor;
using AbstractPixel.Settings.Gameplay;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AbstractPixel.Settings.Tests
{
    internal class SwitchedOffFov : FOVSetting
    {
        public SwitchedOffFov()
        {
            IsEnabled = false;
        }
    }

    [Serializable]
    public class SceneSetupTests
    {
        private Scene scene;
        private readonly List<ISettingBackend> settings = new List<ISettingBackend>();

        [SetUp]
        public void MakeScene()
        {
            scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            settings.Clear();
        }

        private GameObject MakeCamera(string name, bool isMain)
        {
            GameObject cameraObject = new GameObject(name, typeof(Camera));
            if (isMain)
            {
                cameraObject.tag = "MainCamera";
            }
            return cameraObject;
        }

        [Test]
        public void MainCamera_NeedsFov()
        {
            MakeCamera("Main Camera", true);
            settings.Add(new FOVSetting());

            SceneSetupPlan plan = SceneSetupPlan.Find(scene, settings);

            Assert.AreEqual(1, plan.Missing.Count);
            Assert.AreEqual("Main Camera", plan.Missing[0].Host.name);
        }

        [Test]
        public void SecondRun_AddsNothing()
        {
            GameObject cameraObject = MakeCamera("Main Camera", true);
            settings.Add(new FOVSetting());

            SceneSetupRunner.Apply(scene, settings);
            SceneSetupResult second = SceneSetupRunner.Apply(scene, settings);

            Assert.IsNotNull(cameraObject.GetComponent<FOVSettingApplier>());
            Assert.AreEqual(0, second.Added.Count);
        }

        [Test]
        public void TwoCameras_OnlyMainGets()
        {
            GameObject mainCamera = MakeCamera("Main Camera", true);
            GameObject otherCamera = MakeCamera("Other Camera", false);
            settings.Add(new FOVSetting());

            SceneSetupRunner.Apply(scene, settings);

            Assert.IsNotNull(mainCamera.GetComponent<FOVSettingApplier>());
            Assert.IsNull(otherCamera.GetComponent<FOVSettingApplier>());
        }

        [Test]
        public void NoCamera_SaysWhySkipped()
        {
            settings.Add(new FOVSetting());

            SceneSetupPlan plan = SceneSetupPlan.Find(scene, settings);

            Assert.AreEqual(0, plan.Missing.Count);
            Assert.AreEqual(1, plan.Skipped.Count);
        }

        [Test]
        public void EveryTerrain_GetsApplier()
        {
            GameObject first = new GameObject("Terrain A", typeof(Terrain));
            GameObject second = new GameObject("Terrain B", typeof(Terrain));
            settings.Add(new TerrainQualitySetting());

            SceneSetupRunner.Apply(scene, settings);

            Assert.IsNotNull(first.GetComponent<TerrainSettingApplier>());
            Assert.IsNotNull(second.GetComponent<TerrainSettingApplier>());
        }

        [Test]
        public void DisabledSetting_IsLeftOut()
        {
            MakeCamera("Main Camera", true);
            settings.Add(new SwitchedOffFov());

            Assert.AreEqual(0, SceneSetupPlan.Find(scene, settings).Missing.Count);
        }

        [Test]
        public void Undo_TakesItBack()
        {
            GameObject cameraObject = MakeCamera("Main Camera", true);
            settings.Add(new FOVSetting());

            SceneSetupRunner.Apply(scene, settings);
            Undo.PerformUndo();

            Assert.IsNull(cameraObject.GetComponent<FOVSettingApplier>());
        }

        [Test]
        public void SwitchDefaultOff_AndKept()
        {
            string path = "Temp/SceneSetupSwitchTest.json";
            SceneSetupSwitch.Delete(path);

            Assert.IsFalse(SceneSetupSwitch.IsOn(path));
            SceneSetupSwitch.Set(path, true);
            Assert.IsTrue(SceneSetupSwitch.IsOn(path));

            SceneSetupSwitch.Delete(path);
        }
    }
}
