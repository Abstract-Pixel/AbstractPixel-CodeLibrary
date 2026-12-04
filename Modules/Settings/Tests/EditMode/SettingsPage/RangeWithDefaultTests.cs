using AbstractPixel.Settings.Editor;
using System;
using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    // The rules of the range control on the Settings Page: the Default never leaves the range.
    [Serializable]
    public class RangeWithDefaultTests
    {
        [Test]
        public void DefaultStopsAtHighest()
        {
            RangeWithDefault range = new RangeWithDefault(0f, 100f, 50f, false);

            RangeWithDefault moved = range.WithDefault(140f);

            Assert.AreEqual(100f, moved.Default);
        }

        [Test]
        public void HigherLowestMovesDefault()
        {
            RangeWithDefault range = new RangeWithDefault(0f, 100f, 20f, false);

            RangeWithDefault moved = range.WithLowest(30f);

            Assert.AreEqual(30f, moved.Default);
            Assert.IsTrue(moved.DefaultWasMoved);
        }

        [Test]
        public void LowerHighestMovesDefault()
        {
            RangeWithDefault range = new RangeWithDefault(0f, 100f, 90f, false);

            RangeWithDefault moved = range.WithHighest(60f);

            Assert.AreEqual(60f, moved.Default);
            Assert.IsTrue(moved.DefaultWasMoved);
        }

        [Test]
        public void DefaultInsideRangeStays()
        {
            RangeWithDefault range = new RangeWithDefault(0f, 100f, 50f, false);

            RangeWithDefault moved = range.WithHighest(80f);

            Assert.AreEqual(50f, moved.Default);
            Assert.IsFalse(moved.DefaultWasMoved);
        }

        [Test]
        public void LowestCannotPassHighest()
        {
            RangeWithDefault range = new RangeWithDefault(0f, 100f, 50f, false);

            RangeWithDefault moved = range.WithLowest(150f);

            Assert.AreEqual(100f, moved.Lowest);
            Assert.AreEqual(100f, moved.Default);
        }

        [Test]
        public void HighestStaysAboveLowest()
        {
            RangeWithDefault range = new RangeWithDefault(10f, 100f, 50f, false);

            RangeWithDefault moved = range.WithHighest(-5f);

            Assert.AreEqual(10f, moved.Highest);
        }

        [Test]
        public void WholeNumbersSnap()
        {
            RangeWithDefault range = new RangeWithDefault(0f, 100f, 50f, true);

            RangeWithDefault moved = range.WithDefault(70.6f).WithLowest(2.4f).WithHighest(98.5f);

            Assert.AreEqual(71f, moved.Default);
            Assert.AreEqual(2f, moved.Lowest);
            Assert.AreEqual(98f, moved.Highest);
        }

        [Test]
        public void MarkerShowsDefaultShare()
        {
            RangeWithDefault range = new RangeWithDefault(60f, 120f, 75f, false);

            Assert.AreEqual(0.25f, range.DefaultShare, 0.0001f);
            Assert.AreEqual(90f, range.DefaultAtShare(0.5f).Default, 0.0001f);
        }

        [Test]
        public void OnePointRangeMarkerLeft()
        {
            RangeWithDefault range = new RangeWithDefault(5f, 5f, 5f, false);

            Assert.AreEqual(0f, range.DefaultShare);
        }
    }
}
