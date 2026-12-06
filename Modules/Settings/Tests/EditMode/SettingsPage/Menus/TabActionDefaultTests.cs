using System;
using NUnit.Framework;
using UnityEngine.InputSystem;

namespace AbstractPixel.Settings.Tests
{
    [Serializable]
    public class TabActionDefaultTests
    {
        [Test]
        public void NoGameAction_Shoulder()
        {
            InputAction fallback = null;
            InputAction action = TabController.ActionOrDefault(null, ref fallback, "NextTab", "<Keyboard>/2", "<Gamepad>/rightShoulder");
            Assert.AreEqual(2, action.bindings.Count);
            Assert.AreEqual("<Gamepad>/rightShoulder", action.bindings[1].path);
            action.Dispose();
        }

        [Test]
        public void SecondCall_SameAction()
        {
            InputAction fallback = null;
            InputAction first = TabController.ActionOrDefault(null, ref fallback, "NextTab", "<Keyboard>/2", "<Gamepad>/rightShoulder");
            InputAction second = TabController.ActionOrDefault(null, ref fallback, "NextTab", "<Keyboard>/2", "<Gamepad>/rightShoulder");
            Assert.AreSame(first, second);
            first.Dispose();
        }

        [Test]
        public void GameAction_Wins()
        {
            InputActionAsset asset = InputActionAsset.CreateInstance<InputActionAsset>();
            InputActionMap map = asset.AddActionMap("Menu");
            InputAction own = map.AddAction("Next", InputActionType.Button);
            InputActionReference reference = InputActionReference.Create(own);
            InputAction fallback = null;
            InputAction action = TabController.ActionOrDefault(reference, ref fallback, "NextTab", "<Keyboard>/2", "<Gamepad>/rightShoulder");
            Assert.AreSame(own, action);
            Assert.IsNull(fallback);
            UnityEngine.Object.DestroyImmediate(reference);
            UnityEngine.Object.DestroyImmediate(asset);
        }
    }
}
