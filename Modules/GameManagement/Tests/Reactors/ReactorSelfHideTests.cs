using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>Ticket 11b-A F15: a reactor never switches off its own object.</summary>
    public class ReactorSelfHideTests
    {
        private GameObject host;

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(host);
            GameHud.ResetForNewPlaySession();
        }

        [Test]
        public void F15_MenuWhoseContentIsItselfStaysActiveAndWarnsOnce()
        {
            host = new GameObject("Self menu");
            StateMenuReactor reactor = host.AddComponent<StateMenuReactor>();
            SetReference(reactor, "content", host);
            LogAssert.Expect(LogType.Warning, new Regex("Self menu.*child"));

            Call(reactor, "Awake");

            Assert.IsTrue(host.activeSelf);
        }

        [Test]
        public void F15_HudToggleWhoseHudIsItselfStaysActiveAndWarnsOnce()
        {
            host = new GameObject("Self hud");
            HudToggleReactor reactor = host.AddComponent<HudToggleReactor>();
            SetReference(reactor, "hud", host);
            LogAssert.Expect(LogType.Warning, new Regex("Self hud.*child"));
            GameHud.SetVisible(true);

            Call(reactor, "Awake");
            GameHud.SetVisible(false);
            Call(reactor, "OnEnable");

            Assert.IsTrue(host.activeSelf);
        }

        private static void SetReference(Component _target, string _field, GameObject _value)
        {
            SerializedObject serialized = new SerializedObject(_target);
            serialized.FindProperty(_field).objectReferenceValue = _value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Call(Component _target, string _method)
        {
            MethodInfo method = _target.GetType().GetMethod(_method, BindingFlags.Instance | BindingFlags.NonPublic);
            method.Invoke(_target, null);
        }
    }
}
