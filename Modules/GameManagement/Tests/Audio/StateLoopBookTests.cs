using System.Collections.Generic;
using NUnit.Framework;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>Ticket 11b-A F12: a state that started a loop owns it. Sub-states never stop another state's loop.</summary>
    public class StateLoopBookTests
    {
        private MachineTestRig rig;
        private StateLoopBook book;
        private FakeLoop pauseLoop;

        [SetUp]
        public void Build()
        {
            rig = new MachineTestRig();
            book = new StateLoopBook();
            pauseLoop = new FakeLoop();
            rig.Machine.Changed += _record => book.Update(_record, PlayActivationSounds);
        }

        [TearDown]
        public void CleanUp()
        {
            rig.Dispose();
        }

        private IEnumerable<ILoopHandle> PlayActivationSounds(StateSO _state)
        {
            if (_state == rig.Pause)
            {
                yield return pauseLoop;
            }
        }

        [Test]
        public void F12_LoopOfPauseKeepsPlayingWhileSettingsIsOpenAndAfterBack()
        {
            rig.Machine.Request(rig.Play);
            rig.Machine.Request(rig.Pause);
            Assert.IsTrue(pauseLoop.IsActive);

            rig.Machine.Request(rig.Settings_);
            Assert.IsTrue(pauseLoop.IsActive, "Opening Settings must not stop the loop of Pause.");

            rig.Machine.Leave(rig.Settings_);
            Assert.IsTrue(pauseLoop.IsActive, "Back plays the loop of Pause again.");
        }

        [Test]
        public void F12_LoopStopsWhenItsOwnStateLeaves()
        {
            rig.Machine.Request(rig.Play);
            rig.Machine.Request(rig.Pause);

            rig.Machine.Leave(rig.Pause);

            Assert.IsFalse(pauseLoop.IsActive);
        }

        [Test]
        public void F12_LoopStopsWhenAHigherMainStateClosesItsState()
        {
            rig.Machine.Request(rig.Play);
            rig.Machine.Request(rig.Pause);

            rig.Machine.Request(rig.GameOver);

            Assert.IsFalse(pauseLoop.IsActive);
        }

        private class FakeLoop : ILoopHandle
        {
            public bool IsActive { get; private set; } = true;

            public void Stop()
            {
                IsActive = false;
            }
        }
    }
}
