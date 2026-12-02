using NUnit.Framework;

namespace AbstractPixel.EditorModules.Documentation.Tests
{
    public class DocsTrailFitTests
    {
        [Test]
        public void EveryPageShowsWhenThereIsRoom()
        {
            Assert.AreEqual(3, DocsTrailFit.InlineCount(1000f, new float[] { 100f, 100f, 100f }, 80f));
        }

        [Test]
        public void OnlyTheNewestPagesShowWhenRoomIsShort()
        {
            Assert.AreEqual(2, DocsTrailFit.InlineCount(300f, new float[] { 100f, 100f, 100f, 100f }, 80f));
        }

        [Test]
        public void TheCurrentPageAlwaysShows()
        {
            Assert.AreEqual(1, DocsTrailFit.InlineCount(10f, new float[] { 100f, 100f }, 80f));
        }

        [Test]
        public void NoPagesGivesZero()
        {
            Assert.AreEqual(0, DocsTrailFit.InlineCount(500f, new float[0], 80f));
        }
    }
}
