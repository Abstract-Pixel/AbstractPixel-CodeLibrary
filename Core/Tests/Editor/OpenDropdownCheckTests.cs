using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

namespace AbstractPixel.Core.Tests
{
    /// <summary>The Back press that closes a dropdown list must be recognised, so it does not also leave the menu.</summary>
    internal class OpenDropdownCheckTests
    {
        private GameObject eventSystemObject;
        private GameObject dropdownObject;
        private GameObject optionObject;
        private GameObject outsideObject;

        [SetUp]
        public void SetUp()
        {
            eventSystemObject = new GameObject("EventSystem", typeof(EventSystem));
            RegisterEventSystem(eventSystemObject.GetComponent<EventSystem>());

            dropdownObject = new GameObject("Dropdown", typeof(TMP_Dropdown));
            optionObject = new GameObject("Option");
            optionObject.transform.SetParent(dropdownObject.transform);
            outsideObject = new GameObject("Outside");
        }

        // Unity does not run OnEnable in EditMode, and only a registered EventSystem can become the current one.
        private static void RegisterEventSystem(EventSystem _eventSystem)
        {
            MethodInfo onEnable = typeof(EventSystem).GetMethod("OnEnable", BindingFlags.Instance | BindingFlags.NonPublic);
            onEnable.Invoke(_eventSystem, null);
            EventSystem.current = _eventSystem;
        }

        private static void UnregisterEventSystem(EventSystem _eventSystem)
        {
            MethodInfo onDisable = typeof(EventSystem).GetMethod("OnDisable", BindingFlags.Instance | BindingFlags.NonPublic);
            onDisable.Invoke(_eventSystem, null);
        }

        [TearDown]
        public void TearDown()
        {
            // A dropdown destroys its open list when it goes away, which Unity forbids in EditMode.
            SetTheListObject(null);
            UnregisterEventSystem(eventSystemObject.GetComponent<EventSystem>());
            Object.DestroyImmediate(eventSystemObject);
            Object.DestroyImmediate(dropdownObject);
            Object.DestroyImmediate(outsideObject);
        }

        // The dropdown reports itself open while its list object exists, so a stand-in object opens it without a canvas.
        private void OpenTheList()
        {
            SetTheListObject(optionObject);
        }

        private void SetTheListObject(GameObject _listObject)
        {
            FieldInfo listField = typeof(TMP_Dropdown).GetField("m_Dropdown", BindingFlags.Instance | BindingFlags.NonPublic);
            listField.SetValue(dropdownObject.GetComponent<TMP_Dropdown>(), _listObject);
        }

        [Test]
        public void ClosedList_IsNotOpen()
        {
            EventSystem.current.SetSelectedGameObject(optionObject);

            Assert.IsFalse(OpenDropdownCheck.IsListOpen());
        }

        [Test]
        public void OpenList_WithTheSelectionInsideIt_IsOpen()
        {
            OpenTheList();
            EventSystem.current.SetSelectedGameObject(optionObject);

            Assert.IsTrue(OpenDropdownCheck.IsListOpen());
        }

        [Test]
        public void OpenList_WithTheSelectionElsewhere_IsNotOpen()
        {
            OpenTheList();
            EventSystem.current.SetSelectedGameObject(outsideObject);

            Assert.IsFalse(OpenDropdownCheck.IsListOpen());
        }

        [Test]
        public void NothingSelected_IsNotOpen()
        {
            OpenTheList();

            Assert.IsFalse(OpenDropdownCheck.IsListOpen());
        }
    }
}
