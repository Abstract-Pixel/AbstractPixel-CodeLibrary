using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace AbstractPixel.EditorModules.Documentation.Tests
{
    /// <summary>
    /// The generic parts a module gets for free: the core directive names, the action chips every module can use
    /// (select, ping, play, stop) and the help opener.
    /// </summary>
    public class DocsEngineActionsTests
    {
        private static DocsDirective Action(params string[] _arguments)
        {
            return new DocsDirective("action", new List<string>(_arguments), 1, "");
        }

        [Test]
        public void ANewSettingsObjectKnowsTheCoreDirectives()
        {
            DocsModuleSettings settings = new DocsModuleSettings();
            foreach (string name in new[] { "level", "action", "done-when", "marks", "layout", "type-header", "members", "locate", "decision", "adr-list" })
            {
                Assert.IsTrue(settings.KnownDirectives.Contains(name), name);
            }
        }

        [Test]
        public void AModuleAddsItsOwnDirectivesBesideTheCoreOnes()
        {
            DocsModuleSettings settings = new DocsModuleSettings();
            settings.KnownDirectives.Add("my-demo");
            Assert.IsTrue(settings.KnownDirectives.Contains("my-demo"));
            Assert.IsTrue(settings.KnownDirectives.Contains("members"));
        }

        [Test]
        public void ACoreDirectiveSetIsNotSharedBetweenModules()
        {
            DocsModuleSettings first = new DocsModuleSettings();
            first.KnownDirectives.Add("first-only");
            DocsModuleSettings second = new DocsModuleSettings();
            Assert.IsFalse(second.KnownDirectives.Contains("first-only"));
        }

        [Test]
        public void AChipLabelIsTheLastArgument()
        {
            Assert.AreEqual("Ping it", DocsActions.LabelOf(Action("ping", "Assets/A.asset", "Ping it")));
        }

        [Test]
        public void TheGenericKindsHaveTheirOwnIcons()
        {
            Assert.AreEqual(DocsIcons.GlyphPlay, DocsActions.IconOf("play"));
            Assert.AreEqual(DocsIcons.GlyphStop, DocsActions.IconOf("stop"));
            Assert.AreEqual(DocsIcons.GlyphPing, DocsActions.IconOf("ping"));
            Assert.AreEqual(DocsIcons.GlyphSelect, DocsActions.IconOf("select"));
        }

        [Test]
        public void TheGenericKindsExplainThemselves()
        {
            Assert.AreEqual("Selects Assets/A.asset in the Project window.", DocsActions.TooltipOf(Action("select", "Assets/A.asset", "Select")));
            Assert.AreEqual("Shows Assets/A.asset in the Project window.", DocsActions.TooltipOf(Action("ping", "Assets/A.asset", "Show")));
            Assert.AreEqual("Enters Play mode.", DocsActions.TooltipOf(Action("play", "Play")));
            Assert.AreEqual("Leaves Play mode.", DocsActions.TooltipOf(Action("stop", "Stop")));
        }

        [Test]
        public void AKindTheEngineDoesNotKnowIsLeftToTheModule()
        {
            Assert.IsNull(DocsActions.TooltipOf(Action("open-sample", "01", "Open")));
            string result;
            Assert.IsFalse(DocsActions.TryRun(Action("open-sample", "01", "Open"), out result));
        }

        [Test]
        public void SelectingAMissingAssetSaysSoInsteadOfFailing()
        {
            string result;
            Assert.IsTrue(DocsActions.TryRun(Action("select", "Assets/Nope/Missing.asset", "Select"), out result));
            Assert.AreEqual("missing asset Assets/Nope/Missing.asset", result);
        }

        [Test]
        public void TheOpenerCallsTheHandlerWithTheTopic()
        {
            DocsHelpOpener opener = new DocsHelpOpener("[Test docs]");
            string opened = null;
            opener.Handler = _topic => opened = _topic;
            opener.Open("guide/one#a");
            Assert.AreEqual("guide/one#a", opened);
        }

        [Test]
        public void TheOpenerWithNoHandlerLogsWhatToCheckWithTheModulePrefix()
        {
            DocsHelpOpener opener = new DocsHelpOpener("[Test docs]");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"^\[Test docs\] .*guide/one"));
            opener.Open("guide/one");
        }

        [Test]
        public void SelectingAFolderSelectsItAndSaysSo()
        {
            string folder = "Packages/com.abstractpixel.library/EditorModules/Documentation";
            Selection.activeObject = null;
            string result = DocsActions.SelectAsset(folder, false);
            Assert.AreEqual("selected " + folder, result);
            Assert.AreEqual(folder, AssetDatabase.GetAssetPath(Selection.activeObject));
            Selection.activeObject = null;
        }
    }
}
