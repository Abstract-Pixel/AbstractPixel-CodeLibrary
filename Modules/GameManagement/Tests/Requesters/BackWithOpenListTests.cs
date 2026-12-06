using System;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>The Cancel press that closes a dropdown list is the list's press: Back must not also leave the state.</summary>
    internal class BackWithOpenListTests
    {
        private MachineTestRig rig;
        private GameObject backHost;
        private GameObject eventSystemObject;
        private GameObject dropdownObject;
        private Component dropdown;
        private EventSystem eventSystem;

        [SetUp]
        public void SetUp()
        {
            rig = new MachineTestRig();
            GameStates.Use(rig.Machine);
            BackPressLedger.ResetForNewPlaySession();
            StateRequestRules.Perform(rig.Play, StateRequestKind.Enter, "test");
            StateRequestRules.Perform(rig.Pause, StateRequestKind.Enter, "test");
            StateRequestRules.Perform(rig.Settings_, StateRequestKind.Enter, "test");

            backHost = new GameObject("Back");
            BackRequester back = backHost.AddComponent<BackRequester>();
            SerializedObject serialized = new SerializedObject(back);
            serialized.FindProperty("state").objectReferenceValue = rig.Settings_;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            // The text mesh pro type is looked up by name, so these tests need no reference to that package.
            Type dropdownType = Type.GetType("TMPro.TMP_Dropdown, Unity.TextMeshPro");
            eventSystemObject = new GameObject("EventSystem", typeof(EventSystem));
            eventSystem = eventSystemObject.GetComponent<EventSystem>();
            // Unity does not run OnEnable in EditMode, and only a registered EventSystem can become the current one.
            typeof(EventSystem).GetMethod("OnEnable", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(eventSystem, null);
            EventSystem.current = eventSystem;
            dropdownObject = new GameObject("Dropdown");
            dropdown = dropdownObject.AddComponent(dropdownType);
            GameObject optionObject = new GameObject("Option");
            optionObject.transform.SetParent(dropdownObject.transform);
            eventSystem.SetSelectedGameObject(optionObject);
        }

        [TearDown]
        public void TearDown()
        {
            // A dropdown destroys its open list when it goes away, which Unity forbids in EditMode.
            SetTheListObject(null);
            typeof(EventSystem).GetMethod("OnDisable", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(eventSystem, null);
            UnityEngine.Object.DestroyImmediate(eventSystemObject);
            UnityEngine.Object.DestroyImmediate(dropdownObject);
            UnityEngine.Object.DestroyImmediate(backHost);
            GameStates.ResetForNewPlaySession();
            rig.Dispose();
        }

        private void SetTheListObject(GameObject _listObject)
        {
            FieldInfo listField = dropdown.GetType().GetField("m_Dropdown", BindingFlags.Instance | BindingFlags.NonPublic);
            listField.SetValue(dropdown, _listObject);
        }

        [Test]
        public void OpenList_BackStaysInState()
        {
            SetTheListObject(dropdownObject.transform.GetChild(0).gameObject);

            backHost.GetComponent<BackRequester>().HandlePress(30d);

            Assert.IsTrue(rig.Machine.IsActive(rig.Settings_), "the press closed the list only");
        }

        [Test]
        public void ClosedList_BackLeaves()
        {
            backHost.GetComponent<BackRequester>().HandlePress(31d);

            Assert.IsFalse(rig.Machine.IsActive(rig.Settings_));
        }
    }
}
