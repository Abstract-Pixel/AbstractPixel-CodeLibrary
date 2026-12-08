using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    public class HoldRepeatTimerTests
    {
        private static HoldRepeatTimer CreateTimer()
        {
            return new HoldRepeatTimer(0.4f, 0.2f, 0.05f, 1.5f);
        }

        [Test]
        public void NothingRepeatsBeforeAnythingIsPressed()
        {
            HoldRepeatTimer timer = CreateTimer();
            Assert.IsFalse(timer.ConsumeRepeat(10f));
        }

        [Test]
        public void NothingRepeatsBeforeTheFirstDelay()
        {
            HoldRepeatTimer timer = CreateTimer();
            timer.Press(1f);
            Assert.IsFalse(timer.ConsumeRepeat(1.39f));
        }

        [Test]
        public void FirstRepeatComesAfterTheFirstDelay()
        {
            HoldRepeatTimer timer = CreateTimer();
            timer.Press(1f);
            Assert.IsTrue(timer.ConsumeRepeat(1.4f));
        }

        [Test]
        public void ReleasingStopsRepeats()
        {
            HoldRepeatTimer timer = CreateTimer();
            timer.Press(1f);
            timer.Release();
            Assert.IsFalse(timer.ConsumeRepeat(5f));
        }

        [Test]
        public void ASlowFrameGivesOneRepeatNotABurst()
        {
            HoldRepeatTimer timer = CreateTimer();
            timer.Press(0f);
            Assert.IsTrue(timer.ConsumeRepeat(3f));
            Assert.IsFalse(timer.ConsumeRepeat(3f));
        }

        [Test]
        public void GapShrinksTheLongerTheDirectionIsHeld()
        {
            HoldRepeatTimer timer = CreateTimer();
            Assert.AreEqual(0.2f, timer.IntervalAfterHolding(0.4f), 0.0001f);
            Assert.Less(timer.IntervalAfterHolding(1.0f), timer.IntervalAfterHolding(0.5f));
        }

        [Test]
        public void GapNeverGetsShorterThanTheFastestInterval()
        {
            HoldRepeatTimer timer = CreateTimer();
            Assert.AreEqual(0.05f, timer.IntervalAfterHolding(10f), 0.0001f);
        }

        [Test]
        public void PressingAgainRestartsTheDelay()
        {
            HoldRepeatTimer timer = CreateTimer();
            timer.Press(0f);
            timer.Release();
            timer.Press(5f);
            Assert.IsFalse(timer.ConsumeRepeat(5.2f));
            Assert.IsTrue(timer.ConsumeRepeat(5.4f));
        }
    }
}
