using NUnit.Framework;

namespace AbstractPixel.EditorModules.Documentation.Tests
{
    public class DocsJsonHighlighterTests
    {
        [Test]
        public void KeysAndStringValuesGetDifferentColours()
        {
            string line = DocsJsonHighlighter.Highlight("  \"name\": \"Ann\",");
            StringAssert.Contains("<color=" + DocsTheme.Variable + ">\"name\"</color>", line);
            StringAssert.Contains("<color=" + DocsTheme.String + ">\"Ann\"</color>", line);
        }

        [Test]
        public void NumbersWordsAndBracketsAreColoured()
        {
            Assert.AreEqual("<color=" + DocsTheme.Number + ">70</color>", DocsJsonHighlighter.Highlight("70"));
            Assert.AreEqual("<color=" + DocsTheme.Keyword + ">true</color>", DocsJsonHighlighter.Highlight("true"));
            Assert.AreEqual("<color=" + DocsTheme.Interface + ">{</color>", DocsJsonHighlighter.Highlight("{"));
        }

        [Test]
        public void AColonInsideAStringValueDoesNotMakeItAKey()
        {
            string line = DocsJsonHighlighter.Highlight("\"a\": \"b: c\"");
            StringAssert.Contains("<color=" + DocsTheme.String + ">\"b: c\"</color>", line);
        }
    }
}
