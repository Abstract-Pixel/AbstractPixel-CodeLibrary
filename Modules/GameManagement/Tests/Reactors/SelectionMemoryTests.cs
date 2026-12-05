using System;
using AbstractPixel.Core.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>A covered menu remembers its selected button and selects it again when it shows (Back from Settings lands on the Settings button).</summary>
    [Serializable]
    public class SelectionMemoryTests
    {
        private GameObject eventSystemObject;
        private EventSystem eventSystem;
        private GameObject content;
        private Button settingsButton;

        [SetUp]
        public void SetUp()
        {
            eventSystemObject = new GameObject("Event System");
            eventSystem = eventSystemObject.AddComponent<EventSystem>();
            content = new GameObject("Content");
            new GameObject("Resume Button").AddComponent<Button>().transform.SetParent(content.transform);
            settingsButton = new GameObject("Settings Button").AddComponent<Button>();
            settingsButton.transform.SetParent(content.transform);
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(content);
            UnityEngine.Object.DestroyImmediate(eventSystemObject);
        }

        [Test]
        public void RestoresCoveredSelection()
        {
            SelectionMemory memory = new SelectionMemory();
            eventSystem.SetSelectedGameObject(settingsButton.gameObject);

            memory.Remember(eventSystem, content);
            eventSystem.SetSelectedGameObject(null);
            memory.Restore(eventSystem);

            Assert.AreEqual(settingsButton.gameObject, eventSystem.currentSelectedGameObject);
        }

        [Test]
        public void IgnoresOutsideSelection()
        {
            SelectionMemory memory = new SelectionMemory();
            GameObject elsewhere = new GameObject("Other Menu Button");
            eventSystem.SetSelectedGameObject(elsewhere);

            memory.Remember(eventSystem, content);
            eventSystem.SetSelectedGameObject(null);
            memory.Restore(eventSystem);

            Assert.IsNull(eventSystem.currentSelectedGameObject);
            UnityEngine.Object.DestroyImmediate(elsewhere);
        }

        [Test]
        public void RestoresOnlyOnce()
        {
            SelectionMemory memory = new SelectionMemory();
            eventSystem.SetSelectedGameObject(settingsButton.gameObject);
            memory.Remember(eventSystem, content);
            memory.Restore(eventSystem);
            eventSystem.SetSelectedGameObject(null);

            memory.Restore(eventSystem);

            Assert.IsNull(eventSystem.currentSelectedGameObject);
        }

        [Test]
        public void SkipsSwitchedOffButton()
        {
            SelectionMemory memory = new SelectionMemory();
            eventSystem.SetSelectedGameObject(settingsButton.gameObject);
            memory.Remember(eventSystem, content);
            eventSystem.SetSelectedGameObject(null);
            settingsButton.gameObject.SetActive(false);

            memory.Restore(eventSystem);

            Assert.IsNull(eventSystem.currentSelectedGameObject);
        }
    }
}
