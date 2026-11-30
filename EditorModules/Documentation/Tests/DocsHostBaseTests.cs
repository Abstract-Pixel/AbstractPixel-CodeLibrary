using System.Collections.Generic;
using System.IO;
using NUnit.Framework;

namespace AbstractPixel.EditorModules.Documentation.Tests
{
    /// <summary>
    /// The shared host: link targets, tooltips and source paths work for any module, here a throw-away one under Temp/.
    /// </summary>
    public class DocsHostBaseTests
    {
        private const string Root = "Temp/DocsHostBaseTests/";
        private const string PagesRoot = Root + "Pages/";

        private class TestHost : DocsHostBase
        {
            private readonly DocsModule module;

            public TestHost(DocsModule _module, System.Action<string> _navigate) : base(_navigate)
            {
                module = _module;
            }

            public override DocsModule Module
            {
                get { return module; }
            }
        }

        private TestHost host;
        private List<string> navigated;

        [SetUp]
        public void SetUp()
        {
            DeleteRoot();
            DocsModuleSettings settings = new DocsModuleSettings();
            settings.LibraryRoot = "Packages/test.library/";
            settings.PagesRoot = PagesRoot;
            settings.ContentsPath = PagesRoot + "Contents.md";
            settings.GlossaryPath = Root + "GLOSSARY.md";
            WriteFile(PagesRoot + "guide/one.md", "# One\n\nFirst page.\n");
            WriteFile(settings.ContentsPath, "## Guide\n- [First](guide/one.md)\n\n## Terms\n- big-box: guide/one.md\n");
            WriteFile(settings.GlossaryPath, "**Big box**:\nA box that is big.\n");
            DocsAssetWatcher.MarkChanged();
            navigated = new List<string>();
            host = new TestHost(new DocsModule(settings), _topic => navigated.Add(_topic));
        }

        [TearDown]
        public void TearDown()
        {
            DeleteRoot();
            DocsAssetWatcher.MarkChanged();
        }

        [Test]
        public void AWebLinkIsItsOwnTopic()
        {
            Assert.AreEqual("https://example.com/a", host.TopicOfTarget("https://example.com/a", "guide/one.md"));
        }

        [Test]
        public void AnEmptyOrUnknownTargetGoesNowhere()
        {
            Assert.IsNull(host.TopicOfTarget("", "guide/one.md"));
            Assert.IsNull(host.TopicOfTarget("term:no-such-term", "guide/one.md"));
        }

        [Test]
        public void ATermLinkGoesToItsPage()
        {
            Assert.AreEqual("guide/one", host.TopicOfTarget("term:big-box", "guide/one.md"));
        }

        [Test]
        public void ATypeLinkGoesToTheTypePageAtTheMember()
        {
            Assert.AreEqual("types/inventory", host.TopicOfTarget("type:Inventory", "guide/one.md"));
            Assert.AreEqual("types/inventory#member-count", host.TopicOfTarget("type:Inventory.Count", "guide/one.md"));
        }

        [Test]
        public void ARelativePageLinkGoesToItsTopic()
        {
            Assert.AreEqual("guide/one", host.TopicOfTarget("one.md", "guide/one.md"));
        }

        [Test]
        public void OpeningAPageLinkNavigatesAndOpeningNothingDoesNot()
        {
            host.OpenLink("one.md", "guide/one.md");
            host.OpenLink("", "guide/one.md");
            CollectionAssert.AreEqual(new[] { "guide/one" }, navigated);
        }

        [Test]
        public void ATermTooltipIsTheGlossaryDefinition()
        {
            StringAssert.Contains("A box that is big.", host.TooltipFor("term:big-box"));
            Assert.IsNull(host.TooltipFor("guide/one.md"));
        }

        [Test]
        public void ALinkTooltipSaysWhereAClickGoes()
        {
            Assert.AreEqual("Opens https://example.com in your browser.", host.LinkTooltip("https://example.com", "guide/one.md"));
            StringAssert.Contains("Opens First in the docs.", host.LinkTooltip("one.md", "guide/one.md"));
        }

        [Test]
        public void ALibrarySourceIsFoundUnderTheLibraryRoot()
        {
            Assert.AreEqual("Packages/test.library/Core/A.cs", host.ResolveSourcePath("lib:Core/A.cs", "guide/one.md"));
        }

        [Test]
        public void ARelativeSourceIsFoundBesideThePage()
        {
            Assert.AreEqual(PagesRoot + "guide/A.cs", host.ResolveSourcePath("A.cs", "guide/one.md"));
        }

        [Test]
        public void AnActionLabelIsTheLastArgument()
        {
            DocsDirective directive = new DocsDirective("action", new List<string> { "ping", "Assets/A.asset", "Ping it" }, 1, "");
            Assert.AreEqual("Ping it", host.ActionLabel(directive));
        }

        [Test]
        public void AHostWithNoSamplesHasNoSampleFolder()
        {
            Assert.IsNull(host.SampleFolder("01"));
        }

        private static void WriteFile(string _assetPath, string _text)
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
