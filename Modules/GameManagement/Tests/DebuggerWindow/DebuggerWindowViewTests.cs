using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Tests
{
    public class DebuggerWindowViewTests
    {
        private EditorWindow host;
        private VisualElement root;
        private DebuggerWindowView view;

        [SetUp]
        public void SetUp()
        {
            // A scroller only reports changes once it is in a panel, so the view is built inside a real (shown only for the test) window.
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
        public void TheColumnHeadersFollowTheListWhenItScrollsSideways()
        {
            // A narrow window scrolls the rows sideways. The headers must move with them, or each one ends up over the wrong column.
            VisualElement header = root.Q<VisualElement>("journalHeader");
            Scroller sideways = root.Q<ListView>("journalList").Q<ScrollView>().horizontalScroller;
            sideways.highValue = 300f;

            sideways.value = 120f;

            Assert.IsNotNull(header, "The journal's header row must be named journalHeader.");
            Assert.AreEqual(-120f, header.style.translate.value.x.value, 0.01f);
        }

        [Test]
        public void TheColumnHeadersComeBackWhenTheListScrollsBackToTheLeft()
        {
            VisualElement header = root.Q<VisualElement>("journalHeader");
            Scroller sideways = root.Q<ListView>("journalList").Q<ScrollView>().horizontalScroller;
            sideways.highValue = 300f;
            sideways.value = 120f;

            sideways.value = 0f;

            Assert.AreEqual(0f, header.style.translate.value.x.value, 0.01f);
        }
    }
}
