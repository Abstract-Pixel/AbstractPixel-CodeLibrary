using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.SceneManagement.Editor.Tests
{
    /// <summary>The Scene System's "show the setup window" value has its toggle on Preferences &gt; Abstract Pixel &gt; Scenes.</summary>
    public class SetupWindowPreferenceTests
    {
        private bool wasTurnedOff;
        private EditorWindow host;

        [SetUp]
        public void SetUp()
        {
            wasTurnedOff = SceneSystemOnboardingAutoOpen.OpenOnce.IsTurnedOff;
            host = ScriptableObject.CreateInstance<EditorWindow>();
            host.Show();
        }

        [TearDown]
        public void TearDown()
        {
            SceneSystemOnboardingAutoOpen.OpenOnce.IsTurnedOff = wasTurnedOff;
            host.Close();
        }

        // Value changes only reach callbacks on an element that sits in a panel, so the page goes into a window.
        private Toggle PageToggle()
        {
            VisualElement root = new VisualElement();
            host.rootVisualElement.Add(root);
            SceneOpeningPreferencesProvider.Build(root);
            return root.Q<Toggle>(SceneOpeningPreferencesProvider.SetupWindowToggleName);
        }

        [Test]
        public void TheToggleReadsAndWritesTheStoredValue()
        {
            SceneSystemOnboardingAutoOpen.OpenOnce.IsTurnedOff = false;
            Toggle toggle = PageToggle();
            Assert.IsTrue(toggle.value);

            toggle.value = false;

            Assert.IsTrue(SceneSystemOnboardingAutoOpen.OpenOnce.IsTurnedOff);
        }

        // The setup window moved onto the shared onboarding base; a project that turned the old window off stays off.
        [Test]
        public void TheOldWindowsTurnedOffValueStillCounts()
        {
            SceneSystemOnboardingAutoOpen.OpenOnce.IsTurnedOff = false;
            EditorUserSettings.SetConfigValue("AbstractPixel.SceneSystem.OnboardingTurnedOff", "1");

            Assert.IsTrue(SceneSystemOnboardingAutoOpen.OpenOnce.IsTurnedOff);
        }

        [Test]
        public void ThePageStartsOffWhenTheValueIsTurnedOff()
        {
            SceneSystemOnboardingAutoOpen.OpenOnce.IsTurnedOff = true;

            Assert.IsFalse(PageToggle().value);
        }
    }
}
