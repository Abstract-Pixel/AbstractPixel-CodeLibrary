using AbstractPixel.GameManagement.Debugging;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>F25: a settings asset that loads after the overlay was made must still give the overlay its key and catalog.</summary>
    public class DebuggerSettingsLinkTests
    {
        private GameManagementSettings settings;
        private InputActionAsset asset;

        [SetUp]
        public void SetUp()
        {
            settings = ScriptableObject.CreateInstance<GameManagementSettings>();
            asset = ScriptableObject.CreateInstance<InputActionAsset>();
            InputAction action = asset.AddActionMap("Debug").AddAction("Toggle", InputActionType.Button, "<Keyboard>/backquote");
            settings.DebuggerToggleAction = InputActionReference.Create(action);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(settings.DebuggerToggleAction);
            Object.DestroyImmediate(settings);
            Object.DestroyImmediate(asset);
        }

        [Test]
        public void SettingsThatAppearLaterAreFoundOnTheNextRefresh()
        {
            GameManagementSettings available = null;
            using (DebuggerSettingsLink link = new DebuggerSettingsLink(() => available))
            {
                Assert.IsNull(link.Settings);
                Assert.IsNull(link.Toggle.Listening);

                available = settings;
                link.Refresh();

                Assert.AreSame(settings, link.Settings);
                Assert.IsNotNull(link.Toggle.Listening);
                Assert.AreEqual("<Keyboard>/backquote", link.Toggle.Listening.bindings[0].effectivePath);
            }
        }

        [Test]
        public void RefreshWithTheSameSettingsKeepsTheSameListeningCopy()
        {
            using (DebuggerSettingsLink link = new DebuggerSettingsLink(() => settings))
            {
                InputAction first = link.Toggle.Listening;

                link.Refresh();

                Assert.AreSame(first, link.Toggle.Listening);
            }
        }

        [Test]
        public void ARebindToAnotherActionReplacesTheListeningCopy()
        {
            using (DebuggerSettingsLink link = new DebuggerSettingsLink(() => settings))
            {
                InputAction first = link.Toggle.Listening;
                InputAction other = asset.FindActionMap("Debug").AddAction("Other", InputActionType.Button, "<Keyboard>/f9");
                InputActionReference otherReference = InputActionReference.Create(other);
                settings.DebuggerToggleAction = otherReference;

                link.Refresh();

                Assert.AreNotSame(first, link.Toggle.Listening);
                Assert.AreEqual("<Keyboard>/f9", link.Toggle.Listening.bindings[0].effectivePath);
                Object.DestroyImmediate(otherReference);
            }
        }

        [Test]
        public void SettingsThatVanishKeepTheLastToggle()
        {
            GameManagementSettings available = settings;
            using (DebuggerSettingsLink link = new DebuggerSettingsLink(() => available))
            {
                available = null;

                link.Refresh();

                Assert.IsNotNull(link.Toggle.Listening);
            }
        }
    }
}
