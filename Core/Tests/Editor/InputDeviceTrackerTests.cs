using NUnit.Framework;
using UnityEngine.InputSystem;

namespace AbstractPixel.Core.Tests
{
    /// <summary>
    /// With domain reload off, a static keeps its value into the next Play session. The tracker must forget the last used
    /// device when a new session starts, so a session that began with the keyboard does not leak into the next one.
    /// </summary>
    public class InputDeviceTrackerTests
    {
        private InputDevice testKeyboard;

        [SetUp]
        public void AddTestKeyboard()
        {
            testKeyboard = InputSystem.AddDevice<Keyboard>("TrackerTestKeyboard");
        }

        [TearDown]
        public void RemoveTestKeyboardAndForgetDevice()
        {
            InputSystem.RemoveDevice(testKeyboard);
            InputDeviceTracker.ResetForNewPlaySession();
        }

        [Test]
        public void ResetForNewPlaySession_ForgetsTheLastUsedDevice()
        {
            InputDeviceTracker.SetActiveDevice(testKeyboard);
            Assert.That(InputDeviceTracker.LastUsedDevice, Is.SameAs(testKeyboard), "Setup: the keyboard should be the last used device.");

            InputDeviceTracker.ResetForNewPlaySession();

            Assert.That(InputDeviceTracker.LastUsedDevice, Is.Null, "A new Play session must start with no last used device.");
        }

        [Test]
        public void ResetForNewPlaySession_ForgetsTheDeviceFamily()
        {
            InputDeviceTracker.SetActiveDevice(testKeyboard);
            Assert.That(InputDeviceTracker.CurrentDeviceFamily, Is.EqualTo(DeviceFamily.KeyboardMouse), "Setup: a keyboard is the keyboard and mouse family.");

            InputDeviceTracker.ResetForNewPlaySession();

            Assert.That(InputDeviceTracker.CurrentDeviceFamily, Is.EqualTo(DeviceFamily.Unknown),"A new Play session must start with no device family.");
        }

        [Test]
        public void IsMenuNavigationDevice_IsTrueForTheKeyboard()
        {
            InputDeviceTracker.SetActiveDevice(testKeyboard);

            Assert.That(InputDeviceTracker.IsMenuNavigationDevice(), Is.True, "Arrow keys move through a menu, so the keyboard must count as a menu navigation device.");
        }

        [Test]
        public void IsMenuNavigationDevice_IsFalseForTheMouse()
        {
            Mouse testMouse = InputSystem.AddDevice<Mouse>("TrackerTestMouse");
            try
            {
                InputDeviceTracker.SetActiveDevice(testMouse);

                Assert.That(InputDeviceTracker.IsMenuNavigationDevice(), Is.False, "A mouse player points at buttons, so menus must not select for the mouse.");
            }
            finally
            {
                InputSystem.RemoveDevice(testMouse);
            }
        }

        [Test]
        public void IsMenuNavigationDevice_IsTrueForAGamepad()
        {
            Gamepad testGamepad = InputSystem.AddDevice<Gamepad>("TrackerTestGamepad");
            try
            {
                InputDeviceTracker.SetActiveDevice(testGamepad);

                Assert.That(InputDeviceTracker.IsMenuNavigationDevice(), Is.True, "A gamepad moves through a menu with the D-pad and stick.");
            }
            finally
            {
                InputSystem.RemoveDevice(testGamepad);
            }
        }
    }
}
