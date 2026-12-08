using NUnit.Framework;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>A project that never set up game management asked for no cursor, so a controller must not lock or hide it.</summary>
    internal class CursorWithoutMachineTests
    {
        [TestCase(false, true, false, false)]
        [TestCase(true, true, false, true)]
        [TestCase(true, true, true, false)]
        [TestCase(true, false, false, false)]
        public void HidesForControllerOnly(bool _hasCursorRequest, bool _isController, bool _mousePicked, bool _expected)
        {
            bool hidden = GameCursorController.ShouldHideForController(_hasCursorRequest, _isController, _mousePicked);

            Assert.AreEqual(_expected, hidden);
        }
    }
}
