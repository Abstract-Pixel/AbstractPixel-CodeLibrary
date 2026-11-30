using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>At 480 px the journal rows must fit without a sideways scroll, so the Reason is never off-screen.</summary>
    public class DebuggerWindowNarrowTests
    {
        private const string NarrowClass = "gm-narrow";

        private EditorWindow host;
        private VisualElement root;
        private DebuggerWindowView view;

        [SetUp]
        public void SetUp()
        {
            host = ScriptableObject.CreateInstance<EditorWindow>();
            host.Show();
            root = new VisualElement();
            host.rootVisualElement.Add(root);
            view = new DebuggerWindowView(root, JournalOutcomes.All, true);
        }

        [TearDown]
        public void TearDown()
        {
            host.Close();
        }

        [Test]
        public void A480PixelWindowUsesTheNarrowLayout()
        {
            view.ApplyWidth(480f);

            Assert.IsTrue(root.Q<VisualElement>(className: "gm-debugger").ClassListContains(NarrowClass));
        }

        [Test]
        public void A760PixelWindowKeepsTheColumns()
        {
            view.ApplyWidth(760f);

            Assert.IsFalse(root.Q<VisualElement>(className: "gm-debugger").ClassListContains(NarrowClass));
        }

        [Test]
        public void WideningTheWindowAgainLeavesTheNarrowLayout()
        {
            view.ApplyWidth(480f);
            view.ApplyWidth(1200f);

            Assert.IsFalse(root.Q<VisualElement>(className: "gm-debugger").ClassListContains(NarrowClass));
        }
    }
}
