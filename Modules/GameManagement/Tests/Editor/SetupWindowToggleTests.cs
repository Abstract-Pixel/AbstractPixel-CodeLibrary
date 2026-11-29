using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>"Show the setup window in a new project" lives on the Preferences page and stays in step with the welcome page.</summary>
    public class SetupWindowToggleTests
    {
        private bool wasTurnedOff;
        private EditorWindow host;

        [SetUp]
        public void SetUp()
        {
            wasTurnedOff = Editor.OnboardingAutoOpen.IsTurnedOff;
            host = ScriptableObject.CreateInstance<EditorWindow>();
            host.Show();
        }

        [TearDown]
        public void TearDown()
        {
            Editor.OnboardingAutoOpen.IsTurnedOff = wasTurnedOff;
            host.Close();
        }

        // Value changes only reach callbacks on an element that sits in a panel, so the page goes into a window.
        private Toggle PreferencesToggle()
        {
            VisualElement page = Editor.GameManagementPreferencesProvider.BuildPage();
            host.rootVisualElement.Add(page);
            return page.Q<Toggle>(Editor.GameManagementPreferencesProvider.AutoOpenToggleName);
        }

        [Test]
        public void ThePreferencesToggleReadsTheStoredValue()
        {
            Editor.OnboardingAutoOpen.IsTurnedOff = false;
            Assert.IsTrue(PreferencesToggle().value);

            Editor.OnboardingAutoOpen.IsTurnedOff = true;
            Assert.IsFalse(PreferencesToggle().value);
        }

        [Test]
        public void FlippingThePreferencesToggleWritesTheStoredValue()
        {
            Editor.OnboardingAutoOpen.IsTurnedOff = false;
            Toggle toggle = PreferencesToggle();

            toggle.value = false;

            Assert.IsTrue(Editor.OnboardingAutoOpen.IsTurnedOff);
        }

        [Test]
        public void ThePreferencesToggleFollowsAChangeMadeByTheWelcomePage()
        {
            Editor.OnboardingAutoOpen.IsTurnedOff = false;
            Toggle toggle = PreferencesToggle();

            Editor.OnboardingAutoOpen.IsTurnedOff = true;

            Assert.IsFalse(toggle.value);
        }

        [Test]
        public void TheProjectSettingsCardHasNoSetupWindowToggleButKeepsTheButton()
        {
            VisualElement card = new VisualElement();

            Editor.GameManagementSettingsProvider.AddSetupWindowControls(card);

            Assert.IsNull(card.Q<Toggle>(Editor.GameManagementPreferencesProvider.AutoOpenToggleName));
            Assert.IsNull(card.Q<Toggle>());
            Assert.IsNotNull(card.Q<Button>());
        }

        [Test]
        public void TheStoredValueRaisesTheChangedEventOnlyWhenItChanges()
        {
            Editor.OnboardingAutoOpen.IsTurnedOff = false;
            int raised = 0;
            System.Action count = () => raised++;
            Editor.OnboardingAutoOpen.TurnedOffChanged += count;

            Editor.OnboardingAutoOpen.IsTurnedOff = false;
            Editor.OnboardingAutoOpen.IsTurnedOff = true;
            Editor.OnboardingAutoOpen.TurnedOffChanged -= count;

            Assert.AreEqual(1, raised);
        }
    }
}
