using NUnit.Framework;
using System.IO;

namespace AbstractPixel.EditorModules.Documentation.Tests
{
    /// <summary>
    /// A code span links to its type page when the engine can resolve the name, and stays plain text (with no error)
    /// when it cannot.
    /// </summary>
    public class DocsTypeLinkTests
    {
        private const string Root = "Temp/DocsTypeLinkTests/";
        private const string PagesRoot = Root + "Pages/";
        private const string SampleTypeFullName = "AbstractPixel.EditorModules.Documentation.Tests.DocsEngineSampleType";

        private DocsTypeIndex index;

        [SetUp]
        public void SetUp()
        {
            DeleteRoot();
            DocsModuleSettings settings = new DocsModuleSettings();
            settings.PagesRoot = PagesRoot;
            settings.ContentsPath = PagesRoot + "Contents.md";
            WriteFile(PagesRoot + "types/docsenginesampletype.md", "# DocsEngineSampleType\n\n<!-- members " + SampleTypeFullName + " -->\n");
            DocsAssetWatcher.MarkChanged();
            index = new DocsTypeIndex(new DocsTopics(settings), settings);
        }

        [TearDown]
        public void TearDown()
        {
            DeleteRoot();
            DocsAssetWatcher.MarkChanged();
        }

        [Test]
        public void ADocumentedTypeNameLinksToItsTypePage()
        {
            Assert.AreEqual("type:DocsEngineSampleType", index.TargetFor("DocsEngineSampleType"));
        }

        [Test]
        public void AMemberOfADocumentedTypeLinksToThatMember()
        {
            Assert.AreEqual("type:DocsEngineSampleType.Hello", index.TargetFor("DocsEngineSampleType.Hello()"));
        }

        [Test]
        public void ABareMemberNameLinksOnlyOnItsOwnTypePage()
        {
            Assert.AreEqual("type:DocsEngineSampleType.Hello", index.TargetFor("Hello", "DocsEngineSampleType"));
            Assert.IsNull(index.TargetFor("Hello"));
        }

        [Test]
        public void ANameTheEngineCannotResolveStaysPlainText()
        {
            Assert.IsNull(index.TargetFor("NoSuchTypeAnywhere"));
            Assert.IsNull(index.TargetFor("not an identifier"));
            Assert.IsNull(index.TargetFor(""));
            Assert.IsNull(index.TargetFor(null));
        }

        [Test]
        public void AnUnresolvedCodeSpanRendersWithoutALink()
        {
            string richText = DocsInline.ToRichText("Use `NoSuchTypeAnywhere` here.", _code => index.TargetFor(_code));
            Assert.IsFalse(richText.Contains("type:"));
            Assert.IsTrue(richText.Contains("NoSuchTypeAnywhere"));
        }

        [Test]
        public void AResolvedCodeSpanRendersAsALink()
        {
            string richText = DocsInline.ToRichText("Use `DocsEngineSampleType` here.", _code => index.TargetFor(_code));
            Assert.IsTrue(richText.Contains("<link=\"type:DocsEngineSampleType\">"));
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
