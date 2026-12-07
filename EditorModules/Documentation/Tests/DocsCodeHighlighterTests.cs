using NUnit.Framework;

namespace AbstractPixel.EditorModules.Documentation.Tests
{
    /// <summary>The method rule: a name followed by "(" or by "&lt;...&gt;(" is a method call and gets the method colour; other members stay plain.</summary>
    public class DocsCodeHighlighterTests
    {
        [TestCase("SettingsActions.Set<MasterVolumeSetting>(0f);", "Set")]
        [TestCase("setting.Apply();", "Apply")]
        [TestCase("Get<A<B>>().Go();", "Get")]
        [TestCase("Get<A<B>>().Go();", "Go")]
        public void CalledNamesAreMethods(string _line, string _method)
        {
            StringAssert.Contains(Coloured(_method, DocsTheme.Method), Highlight(_line));
        }

        [TestCase("float volume = setting.CurrentValue;", "CurrentValue")]
        [TestCase("if (count < limit) { }", "count")]
        public void NamesWithoutACallAreNotMethods(string _line, string _name)
        {
            StringAssert.DoesNotContain(Coloured(_name, DocsTheme.Method), Highlight(_line));
        }

        private static string Highlight(string _line)
        {
            return DocsCodeHighlighter.Highlight(_line, new DocsTypeColours(new string[0]));
        }

        private static string Coloured(string _text, string _colour)
        {
            return "<color=" + _colour + ">" + _text + "</color>";
        }
    }
}
