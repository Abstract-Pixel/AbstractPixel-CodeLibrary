using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    public class RowStepperTests
    {
        [TestCase(0, 5, 1, true, 1)]
        [TestCase(3, 5, -1, true, 2)]
        [TestCase(4, 5, 1, true, 0)]
        [TestCase(0, 5, -1, true, 4)]
        [TestCase(4, 5, 1, false, 4)]
        [TestCase(0, 5, -1, false, 0)]
        [TestCase(0, 1, 1, true, 0)]
        public void MovesOneRowAndWrapsAtTheEnds(int _current, int _count, int _step, bool _wrap, int _expected)
        {
            Assert.AreEqual(_expected, RowStepper.NextIndex(_current, _count, _step, _wrap));
        }

        [Test]
        public void AnEmptyListHasNowhereToGo()
        {
            Assert.AreEqual(-1, RowStepper.NextIndex(0, 0, 1, true));
        }
    }
}
