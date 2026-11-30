using NUnit.Framework;
using System.Collections.Generic;
using System.IO;

namespace AbstractPixel.EditorModules.Documentation.Tests
{
    /// <summary>
    /// The engine's services (topics, page cache, contents, glossary, search, source reading) on a throw-away module
    /// of files under Temp/. No module's pages are used, which also proves the services carry no module's paths.
    /// </summary>
    public class DocsEngineServicesTests
    {
        private const string Root = "Temp/DocsEngineServicesTests/";
        private const string PagesRoot = Root + "Pages/";
        private const string ContentsPath = PagesRoot + "Contents.md";

        private DocsModuleSettings settings;

        [SetUp]
        public void SetUp()
        {
            DeleteRoot();
            settings = new DocsModuleSettings();
            settings.PagesRoot = PagesRoot;
            settings.ContentsPath = ContentsPath;
            settings.GlossaryPath = Root + "GLOSSARY.md";
            settings.SourceFolders = new[] { Root + "Source/" };
            settings.LogPrefix = "[Test docs]";
            settings.KnownDirectives = new HashSet<string> { "level" };
            settings.CategoryByPagePrefix.Add("types/", "Types");
            WritePage("guide/one.md", "# One\n\nFirst page.\n\n## Heading A\n\nText.\n");
        }

        [TearDown]
        public void TearDown()
        {
            DeleteRoot();
            DocsAssetWatcher.MarkChanged();
        }

        [Test]
        public void ATopicSplitsIntoPageAndAnchor()
        {
            string page;
            string anchor;
            DocsTopicId.Split("Guide/One#Heading-A", out page, out anchor);
            Assert.AreEqual("guide/one", page);
            Assert.AreEqual("Heading-A", anchor);
        }

        [Test]
        public void TopicsMapPagesBothWaysAndModulesCanAddTheirOwn()
        {
            settings.ExtraFileFor = _page => _page == "extra" ? "Extra/Readme.md" : null;
            DocsTopics topics = new DocsTopics(settings);
            Assert.AreEqual(PagesRoot + "guide/one.md", topics.FileFor("guide/one"));
            Assert.AreEqual("guide/one", topics.TopicFor(PagesRoot + "Guide/One.md"));
            Assert.AreEqual("Extra/Readme.md", topics.FileFor("extra"));
            Assert.IsNull(topics.FileFor("guide/missing"));
        }

        [Test]
        public void ANewPageIsFoundAfterAMarkdownFileChanged()
        {
            DocsTopics topics = new DocsTopics(settings);
            Assert.IsNull(topics.FileFor("guide/two"));
            WritePage("guide/two.md", "# Two\n");
            DocsAssetWatcher.MarkChanged();
            Assert.AreEqual(PagesRoot + "guide/two.md", topics.FileFor("guide/two"));
        }

        [Test]
        public void ThePageCacheParsesAgainOnlyWhenTheFileChanged()
        {
            DocsModule module = new DocsModule(settings);
            DocsPage first = module.Pages.Get("guide/one");
            Assert.AreEqual("One", first.Title);
            Assert.AreSame(first, module.Pages.Get("guide/one"), "an unchanged file is not parsed again");
            WritePage("guide/one.md", "# Renamed\n");
            File.SetLastWriteTimeUtc(DocsFiles.Physical(PagesRoot + "guide/one.md"), System.DateTime.UtcNow.AddMinutes(5));
            Assert.AreEqual("Renamed", module.Pages.Get("guide/one").Title);
            Assert.AreEqual("Renamed", module.Pages.TitleOf("guide/one#heading-a"));
        }

        [Test]
        public void ContentsReadsTheTreeAndTheTermPages()
        {
            WriteFile(ContentsPath, "## Guide\n- [First](guide/one.md)\n\n## Terms\n- big-box: guide/one.md#heading-a\n");
            DocsModule module = new DocsModule(settings);
            List<DocsContentsEntry> roots = module.Contents.Tree();
            Assert.AreEqual(1, roots.Count);
            Assert.AreEqual("guide/one", roots[0].Children[0].Topic);
            Assert.AreEqual("guide/one#heading-a", module.Contents.TermTopics()["big-box"]);
        }

        [Test]
        public void TheGlossaryReadsBoldTermsWithTheirDefinitions()
        {
            WriteFile(Root + "GLOSSARY.md", "**Big box**:\nA box that is big.\n_Avoid_: crate\n");
            DocsModule module = new DocsModule(settings);
            Assert.AreEqual("Big box: A box that is big.", module.Glossary.TooltipFor("big-box"));
            Assert.IsNull(module.Glossary.TooltipFor("small-box"));
        }

        [Test]
        public void TheSearchIndexReadsAgainAfterAMarkdownFileChanged()
        {
            WriteFile(ContentsPath, "## Guide\n- [First](guide/one.md)\n");
            DocsModule module = new DocsModule(settings);
            int before = module.Search.Index().Count;
            Assert.Greater(before, 0);
            WritePage("guide/two.md", "# Two\n");
            WriteFile(ContentsPath, "## Guide\n- [First](guide/one.md)\n- [Second](guide/two.md)\n");
            Assert.AreEqual(before, module.Search.Index().Count, "nothing changed as far as the engine knows");
            DocsAssetWatcher.MarkChanged();
            Assert.Greater(module.Search.Index().Count, before);
            Assert.AreEqual(1, module.Search.Find("second").Count);
        }

        [Test]
        public void SourceFilesComeFromTheModulesFoldersAndTheMemberReaderReadsTheComment()
        {
            WriteFile(Root + "Source/DocsEngineSampleType.cs", "public class DocsEngineSampleType\n{\n    /// <summary>Says hello.</summary>\n    public void Hello() { }\n}\n");
            DocsModule module = new DocsModule(settings);
            Assert.AreEqual(Root + "Source/DocsEngineSampleType.cs", module.Source.FileDeclaring("DocsEngineSampleType"));
            List<DocsMember> members = DocsMemberReader.Read(typeof(DocsEngineSampleType), module.Source);
            DocsMember hello = members.Find(_member => _member.Name == "Hello");
            Assert.IsNotNull(hello);
            Assert.AreEqual("Says hello.", hello.Summary);
        }

        private static void WritePage(string _relative, string _text)
        {
            WriteFile(PagesRoot + _relative, _text);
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

    public class DocsEngineSampleType
    {
        public void Hello()
        {
        }
    }
}
