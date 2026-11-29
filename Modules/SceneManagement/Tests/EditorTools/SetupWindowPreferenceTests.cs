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
            wasTurnedOff = SceneSystemOnboardingWindow.IsTurnedOff;
            host = ScriptableObject.CreateInstance<EditorWindow>();
            host.Show();
        }

        [TearDown]
        public void TearDown()
        {
            SceneSystemOnboardingWindow.IsTurnedOff = wasTurnedOff;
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
            SceneSystemOnboardingWindow.IsTurnedOff = false;
            Toggle toggle = PageToggle();
            Assert.IsTrue(toggle.value);

            toggle.value = false;

            Assert.IsTrue(SceneSystemOnboardingWindow.IsTurnedOff);
        }

        [Test]
        public void ThePageStartsOffWhenTheValueIsTurnedOff()
        {
            SceneSystemOnboardingWindow.IsTurnedOff = true;

            Assert.IsFalse(PageToggle().value);
        }
    }
}
