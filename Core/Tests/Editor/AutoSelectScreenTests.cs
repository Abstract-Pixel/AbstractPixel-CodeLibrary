using System;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.Core.Tests
{
    [Serializable]
    public class AutoSelectScreenTests
    {
        private GameObject pauseCanvas;
        private GameObject settingsCanvas;

        [SetUp]
        public void SetUp()
        {
            pauseCanvas = MakeCanvas("Pause canvas");
            settingsCanvas = MakeCanvas("Settings canvas");
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(pauseCanvas);
            UnityEngine.Object.DestroyImmediate(settingsCanvas);
        }

        private static GameObject MakeCanvas(string name)
        {
            GameObject canvas = new GameObject(name);
            canvas.AddComponent<Canvas>();
            return canvas;
        }

        private static GameObject MakeChild(GameObject parent, string name)
        {
            GameObject child = new GameObject(name);
            child.transform.SetParent(parent.transform);
            return child;
        }

        [Test]
        public void ButtonOfAnotherMenu_IsOutside()
        {
            GameObject settingsButton = MakeChild(pauseCanvas, "Settings button");
            GameObject panel = MakeChild(settingsCanvas, "Panel");
            AutoSelectUIOnEnable autoSelect = panel.AddComponent<AutoSelectUIOnEnable>();

            Assert.IsFalse(AutoSelectUIOnEnable.IsInsideScreen(settingsButton, autoSelect.ScreenRoot()));
        }

        [Test]
        public void TabButtonNextToThePanel_IsInside()
        {
            GameObject tabButton = MakeChild(settingsCanvas, "Tab button");
            GameObject panel = MakeChild(settingsCanvas, "Panel");
            AutoSelectUIOnEnable autoSelect = panel.AddComponent<AutoSelectUIOnEnable>();

            Assert.IsTrue(AutoSelectUIOnEnable.IsInsideScreen(tabButton, autoSelect.ScreenRoot()));
        }

        [Test]
        public void ButtonInsideThePanel_IsInside()
        {
            GameObject panel = MakeChild(settingsCanvas, "Panel");
            GameObject row = MakeChild(panel, "Row");
            AutoSelectUIOnEnable autoSelect = panel.AddComponent<AutoSelectUIOnEnable>();

            Assert.IsTrue(AutoSelectUIOnEnable.IsInsideScreen(row, autoSelect.ScreenRoot()));
        }

        [Test]
        public void WithoutACanvas_TheScreenIsTheObjectItself()
        {
            GameObject loose = new GameObject("Loose");
            AutoSelectUIOnEnable autoSelect = loose.AddComponent<AutoSelectUIOnEnable>();

            Assert.AreSame(loose.transform, autoSelect.ScreenRoot());
            UnityEngine.Object.DestroyImmediate(loose);
        }
    }
}
