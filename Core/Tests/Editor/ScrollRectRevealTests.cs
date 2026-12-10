using NUnit.Framework;

namespace AbstractPixel.Core.Tests
{
    /// <summary>How far a list's content moves to show one item. Positive moves the content up.</summary>
    public class ScrollRectRevealTests
    {
        // The view runs from -200 (bottom) to 200 (top).
        [TestCase(0.0f, 50.0f, 0.0f, TestName = "Item inside the view: no move")]
        [TestCase(-260.0f, -210.0f, 60.0f, TestName = "Item below the view: content moves up")]
        [TestCase(210.0f, 260.0f, -60.0f, TestName = "Item above the view: content moves down")]
        [TestCase(-230.0f, -180.0f, 30.0f, TestName = "Item half under the bottom edge: moves just enough")]
        [TestCase(-300.0f, 300.0f, -100.0f, TestName = "Item taller than the view: its top is shown")]
        public void VerticalShift(float _itemBottom, float _itemTop, float _expectedShift)
        {
            float shift = ScrollRectReveal.VerticalShift(_itemBottom, _itemTop, -200.0f, 200.0f);

            Assert.AreEqual(_expectedShift, shift, 0.001f);
        }
    }
}
