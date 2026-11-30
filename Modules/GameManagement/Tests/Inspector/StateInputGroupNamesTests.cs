using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>The two input groups on a state keep the short names the owner chose. The docs use the same words.</summary>
    public class StateInputGroupNamesTests
    {
        [Test]
        public void TheFirstGroupIsCalledOpenAndClose()
        {
            Assert.AreEqual("Open and close", StateOpenCloseGroup.GroupTitle);
        }

        [Test]
        public void TheSecondGroupIsCalledInputMaps()
        {
            Assert.AreEqual("Input maps", StateInputMapsPanel.GroupTitle);
        }
    }
}
