using NUnit.Framework;

namespace AbstractPixel.EditorModules.Documentation.Tests
{
    /// <summary>The "docs:key:target" link form a module puts in a Console message.</summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public class DocsConsoleLinksTests
    {
        [Test]
        public void ADocsLinkSplitsIntoKeyAndTarget()
        {
            string key;
            string target;
            bool parsed = DocsConsoleLinks.TryParse("docs:save:reference/problems#a-b", out key, out target);
            Assert.IsTrue(parsed);
            Assert.AreEqual("save", key);
            Assert.AreEqual("reference/problems#a-b", target);
        }

        [Test]
        public void TheTargetKeepsItsOwnColons()
        {
            string key;
            string target;
            DocsConsoleLinks.TryParse("docs:save:a:b", out key, out target);
            Assert.AreEqual("a:b", target);
        }

        [TestCase("asset:1234")]
        [TestCase("docs:nocolon")]
        [TestCase(null)]
        public void AnyOtherLinkIsNotADocsLink(string _href)
        {
            string key;
            string target;
            Assert.IsFalse(DocsConsoleLinks.TryParse(_href, out key, out target));
        }
    }
}
