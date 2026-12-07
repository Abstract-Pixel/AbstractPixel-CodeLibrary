using NUnit.Framework;

namespace AbstractPixel.EditorModules.Documentation.Tests
{
    /// <summary>The rule for when the toolbar shows icons instead of words, and the icons every module may name.</summary>
    public class DocsToolbarLayoutTests
    {
        [Test]
        public void TheToolbarCollapsesToIconsBelowTheCollapseWidth()
        {
            Assert.IsTrue(DocsToolbarLayout.IsCollapsed(480f));
            Assert.IsTrue(DocsToolbarLayout.IsCollapsed(DocsToolbarLayout.CollapseBelowWidth - 1f));
        }

        [Test]
        public void TheToolbarKeepsItsWordsAtAndAboveTheCollapseWidth()
        {
            Assert.IsFalse(DocsToolbarLayout.IsCollapsed(DocsToolbarLayout.CollapseBelowWidth));
            Assert.IsFalse(DocsToolbarLayout.IsCollapsed(1200f));
        }

        [Test]
        public void AWindowThatHasNotBeenMeasuredYetDoesNotCollapse()
        {
            Assert.IsFalse(DocsToolbarLayout.IsCollapsed(0f));
        }

        [Test]
        public void EveryModuleIconNameLoadsInThisEditor()
        {
            foreach (string iconName in DocsIcons.ModuleIcons)
            {
                Assert.IsNotNull(DocsIcons.Load(iconName), "This Editor has no icon named " + iconName);
            }
        }

        [TestCase(260f, 180f)]
        [TestCase(420f, 210f)]
        [TestCase(900f, 450f)]
        public void TheSearchBoxFollowsTheHistoryRowButNeverShrinksBelowItsOldWidth(float _history, float _expected)
        {
            Assert.AreEqual(_expected, DocsToolbarLayout.SearchWidth(_history), 0.01f);
        }
    }
}
