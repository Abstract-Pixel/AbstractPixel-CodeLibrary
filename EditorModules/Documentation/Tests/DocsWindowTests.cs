using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation.Tests
{
    /// <summary>
    /// The shared window and its parts (contents tree, search results, pager cards) on a throw-away module of two
    /// pages under Temp/, so they are proven without any module's pages.
    /// </summary>
    public class DocsWindowTests
    {
        private const string Root = "Temp/DocsWindowTests/";
        private const string PagesRoot = Root + "Pages/";

        private class TestHost : DocsHostBase
        {
            public TestHost(System.Action<string> _navigate) : base(_navigate)
            {
            }

            public override DocsModule Module
            {
                get { return TestWindow.TestModule; }
            }
        }

        #if UNITY_6000_7_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
        #endif
        private class TestWindow : DocsWindowBase
        {
            public static DocsModule TestModule;

            protected override DocsModule Module
            {
                get { return TestModule; }
            }

            protected override string HomeTopic
            {
                get { return "home"; }
            }

            protected override IDocsHost CreateHost(System.Action<string> _navigate)
            {
                return new TestHost(_navigate);
            }
        }

        private DocsModule module;
        private List<string> opened;

        [SetUp]
        public void SetUp()
        {
            DeleteRoot();
            DocsModuleSettings settings = new DocsModuleSettings();
            settings.Title = "Test documentation";
            settings.PagesRoot = PagesRoot;
            settings.ContentsPath = PagesRoot + "Contents.md";
            settings.GlossaryPath = Root + "GLOSSARY.md";
            settings.ViewKeyPrefix = "test-docs";
            settings.PrefsKeyPrefix = "Test.Docs.";
            Write(PagesRoot + "home.md", "# Home\n\nWelcome.\n\n## First section\n\nText.\n");
            Write(PagesRoot + "guide/one.md", "# One\n\nThe first guide.\n");
            Write(PagesRoot + "guide/two.md", "# Two\n\nThe second guide.\n");
            Write(settings.ContentsPath, "## Start\n- [Home](home.md)\n\n## Guide\n- [One](guide/one.md)\n- [Two](guide/two.md)\n");
            Write(settings.GlossaryPath, "**Big box**:\nA box that is big.\n");
            DocsAssetWatcher.MarkChanged();
            module = new DocsModule(settings);
            TestWindow.TestModule = module;
            opened = new List<string>();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (TestWindow window in Resources.FindObjectsOfTypeAll<TestWindow>())
            {
                window.Close();
            }
            DeleteRoot();
            DocsAssetWatcher.MarkChanged();
        }

        [Test]
        public void TheTreeShowsEveryTopLevelEntryAndFollowsAnOpenPage()
        {
            VisualElement parent = new VisualElement();
            DocsContentsTree tree = new DocsContentsTree(module, _topic => opened.Add(_topic), "test-tree", parent);
            Assert.AreSame(tree.View, parent[0]);
            tree.Follow("guide/two");
            Assert.GreaterOrEqual(tree.View.selectedIndex, 0);
            CollectionAssert.IsEmpty(opened, "following a page must not open it again");
        }

        [Test]
        public void TheTreeIsBuiltAgainInTheSamePlaceWhenTheContentsFileChanges()
        {
            VisualElement parent = new VisualElement();
            DocsContentsTree tree = new DocsContentsTree(module, _topic => opened.Add(_topic), "test-tree", parent);
            TreeView before = tree.View;
            Assert.IsFalse(tree.RebuildIfContentsChanged());
            Write(PagesRoot + "Contents.md", "## Start\n- [Home](home.md)\n");
            File.SetLastWriteTimeUtc(DocsFiles.Physical(PagesRoot + "Contents.md"), System.DateTime.UtcNow.AddMinutes(5));
            DocsAssetWatcher.MarkChanged();
            Assert.IsTrue(tree.RebuildIfContentsChanged());
            Assert.AreNotSame(before, tree.View);
            Assert.AreSame(tree.View, parent[0]);
        }

        [Test]
        public void SearchResultsFollowTheQueryAndOpenTheFirstHit()
        {
            DocsSearchResults results = new DocsSearchResults(module, _topic => opened.Add(_topic));
            results.Show("One");
            Assert.Greater(results.Count, 0);
            results.OpenFirst();
            Assert.AreEqual(1, opened.Count);
            results.Show("");
            Assert.AreEqual(0, results.Count);
        }

        [Test]
        public void ThePagerOffersOnlyNextOnTheFirstPageAndOnlyPreviousOnTheLast()
        {
            VisualElement first = DocsPagerCards.Create(module, "home", _topic => { });
            Assert.AreEqual(1, first.Query<Button>(className: "docs-pager-card").ToList().Count);
            Assert.IsTrue(first.Query<Button>(className: "docs-pager-card").First().ClassListContains("docs-pager-card-next"));
            VisualElement last = DocsPagerCards.Create(module, "guide/two", _topic => { });
            Button card = last.Query<Button>(className: "docs-pager-card").First();
            Assert.IsFalse(card.ClassListContains("docs-pager-card-next"));
            Assert.AreEqual(1, last.Query<Button>(className: "docs-pager-card").ToList().Count);
        }

        [Test]
        public void ThePagerOffersBothOnAMiddlePage()
        {
            VisualElement middle = DocsPagerCards.Create(module, "guide/one", _topic => { });
            Assert.AreEqual(2, middle.Query<Button>(className: "docs-pager-card").ToList().Count);
        }

        [Test]
        public void TheWindowOpensAtATopicAndDrawsItsPage()
        {
            TestWindow window = EditorWindow.GetWindow<TestWindow>();
            window.OpenAtTopic("guide/one");
            Assert.AreEqual("guide/one", window.CurrentTopic);
            Assert.IsNotNull(window.RenderContext);
            Assert.AreEqual("Test documentation", window.titleContent.text);
        }

        [Test]
        public void TheWindowKeepsAHistoryOfThePagesItOpened()
        {
            TestWindow window = EditorWindow.GetWindow<TestWindow>();
            window.OpenAtTopic("guide/one");
            window.Navigate("guide/two");
            window.GoBack();
            Assert.AreEqual("guide/one", window.CurrentTopic);
            window.GoForward();
            Assert.AreEqual("guide/two", window.CurrentTopic);
        }

        [Test]
        public void AHeadingThatIsNotOnThePageIsNotScrolledTo()
        {
            TestWindow window = EditorWindow.GetWindow<TestWindow>();
            window.OpenAtTopic("home");
            Assert.IsFalse(window.ScrollToHeading("no-such-heading"));
            Assert.IsTrue(window.ScrollToHeading("first-section"));
        }

        [Test]
        public void ATopicWithNoPageShowsAMessageAndNoPage()
        {
            TestWindow window = EditorWindow.GetWindow<TestWindow>();
            window.OpenAtTopic("home");
            window.Navigate("guide/missing");
            Assert.IsNull(window.RenderContext);
        }

        private static void Write(string _assetPath, string _text)
        {
            string physical = DocsFiles.Physical(_assetPath);
            Directory.CreateDirectory(Path.GetDirectoryName(physical));
            File.WriteAllText(physical, _text);
        }

        private static void DeleteRoot()
        {
            string physical = DocsFiles.Physical(Root.TrimEnd('/'));
            if (Directory.Exists(physical))
            {
                Directory.Delete(physical, true);
            }
        }
    }
}
