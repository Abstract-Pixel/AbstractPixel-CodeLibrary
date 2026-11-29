using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>F10 and F11: how the Back and input toggle requesters treat a missing action and a shared key.</summary>
    public class RequesterInputTests
    {
        private MachineTestRig rig;
        private readonly List<Object> created = new List<Object>();

        [SetUp]
        public void SetUp()
        {
            rig = new MachineTestRig();
            GameStates.Use(rig.Machine);
            BackPressLedger.ResetForNewPlaySession();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (Object item in created)
            {
                Object.DestroyImmediate(item);
            }
            created.Clear();
            GameStates.ResetForNewPlaySession();
            rig.Dispose();
        }

        private T MakeRequester<T>(StateSO _state, InputActionReference _action, StateRequestKind? _kind) where T : MonoBehaviour
        {
            GameObject host = new GameObject(typeof(T).Name);
            created.Add(host);
            T requester = host.AddComponent<T>();
            SerializedObject serialized = new SerializedObject(requester);
            serialized.FindProperty("state").objectReferenceValue = _state;
            serialized.FindProperty(typeof(T) == typeof(BackRequester) ? "backAction" : "action").objectReferenceValue = _action;
            if (_kind.HasValue)
            {
                serialized.FindProperty("kind").enumValueIndex = (int)_kind.Value;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return requester;
        }

        // Unity does not run OnEnable in EditMode, so the tests call it the way a scene load would, after the fields are set.
        private static void Call(MonoBehaviour _requester, string _method)
        {
            _requester.GetType().GetMethod(_method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(_requester, null);
        }

        private InputActionReference ReferenceWithNoAction()
        {
            InputActionReference reference = ScriptableObject.CreateInstance<InputActionReference>();
            created.Add(reference);
            return reference;
        }

        private void OpenPlayPauseAndSettings()
        {
            StateRequestRules.Perform(rig.Play, StateRequestKind.Enter, "test");
            StateRequestRules.Perform(rig.Pause, StateRequestKind.Enter, "test");
            StateRequestRules.Perform(rig.Settings_, StateRequestKind.Enter, "test");
        }

        [Test]
        public void F10_ABackRequesterWhoseActionWasRemovedWarnsAndThrowsNothing()
        {
            BackRequester requester = MakeRequester<BackRequester>(rig.Settings_, ReferenceWithNoAction(), null);

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("BackRequester.*no input action"));
            Call(requester, "OnEnable");
            Call(requester, "OnDisable");
        }

        [Test]
        public void F10_AnInputToggleRequesterWhoseActionWasRemovedWarnsAndThrowsNothing()
        {
            InputToggleRequester requester = MakeRequester<InputToggleRequester>(rig.Pause, ReferenceWithNoAction(), StateRequestKind.Toggle);

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("InputToggleRequester.*no input action"));
            Call(requester, "OnEnable");
            Call(requester, "OnDisable");
        }

        [Test]
        public void F11_OnePressOfASharedKeyClosesSettingsAndLeavesPauseOpen_BackRunsFirst()
        {
            OpenPlayPauseAndSettings();
            BackRequester back = MakeRequester<BackRequester>(rig.Settings_, null, null);
            InputToggleRequester toggle = MakeRequester<InputToggleRequester>(rig.Pause, null, StateRequestKind.Toggle);

            back.HandlePress(10d);
            toggle.HandlePress(10d);
            toggle.ResolvePress();

            Assert.IsFalse(rig.Machine.IsActive(rig.Settings_), "the press went back one step: Settings closed");
            Assert.IsTrue(rig.Machine.IsActive(rig.Pause), "the same press did not also close Pause");
        }

        [Test]
        public void F11_OnePressOfASharedKeyClosesSettingsAndLeavesPauseOpen_ToggleRunsFirst()
        {
            OpenPlayPauseAndSettings();
            BackRequester back = MakeRequester<BackRequester>(rig.Settings_, null, null);
            InputToggleRequester toggle = MakeRequester<InputToggleRequester>(rig.Pause, null, StateRequestKind.Toggle);

            toggle.HandlePress(10d);
            back.HandlePress(10d);
            toggle.ResolvePress();

            Assert.IsFalse(rig.Machine.IsActive(rig.Settings_), "the press went back one step: Settings closed");
            Assert.IsTrue(rig.Machine.IsActive(rig.Pause), "the same press did not also close Pause");
        }

        [Test]
        public void F11_ALaterPressClosesPauseWhenNoBackHandlesIt()
        {
            OpenPlayPauseAndSettings();
            BackRequester back = MakeRequester<BackRequester>(rig.Settings_, null, null);
            InputToggleRequester toggle = MakeRequester<InputToggleRequester>(rig.Pause, null, StateRequestKind.Toggle);
            back.HandlePress(10d);
            toggle.HandlePress(10d);
            toggle.ResolvePress();

            toggle.HandlePress(11d);
            back.HandlePress(11d);
            toggle.ResolvePress();

            Assert.IsFalse(rig.Machine.IsActive(rig.Pause), "the second press had no Back to handle it, so the toggle closed Pause");
            Assert.IsTrue(rig.Machine.IsActive(rig.Play));
        }

        [Test]
        public void F11_ATogglePressWithNoBackAtAllStillWorks()
        {
            StateRequestRules.Perform(rig.Play, StateRequestKind.Enter, "test");
            InputToggleRequester toggle = MakeRequester<InputToggleRequester>(rig.Pause, null, StateRequestKind.Toggle);

            toggle.HandlePress(5d);
            toggle.ResolvePress();

            Assert.IsTrue(rig.Machine.IsActive(rig.Pause));
        }
    }
}
