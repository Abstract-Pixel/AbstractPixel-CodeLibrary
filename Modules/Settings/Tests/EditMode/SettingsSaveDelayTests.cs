using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    public class SettingsSaveDelayTests
    {
        [Test]
        public void NothingIsDueBeforeAnyChange()
        {
            SettingsSaveDelay delay = new SettingsSaveDelay();

            Assert.IsFalse(delay.IsSaveDueAt(100.0));
            Assert.IsFalse(delay.HasUnsavedChange);
        }

        [Test]
        public void SaveIsDueAboutOneSecondAfterTheLastChange()
        {
            SettingsSaveDelay delay = new SettingsSaveDelay();
            delay.RecordChangeAt(10.0);

            Assert.IsFalse(delay.IsSaveDueAt(10.5), "Half a second after the change is too early.");
            Assert.IsTrue(delay.IsSaveDueAt(11.0));
            Assert.IsFalse(delay.IsSaveDueAt(11.1), "A save is due only once per change.");
        }

        [Test]
        public void DraggingASliderForThreeSecondsSavesAtMostTwice()
        {
            SettingsSaveDelay delay = new SettingsSaveDelay();
            int saveCount = 0;

            // A drag sends a change every frame-ish (0.05 s) for 3 seconds; the game checks every 0.02 s for 5 seconds.
            for (double time = 0.0; time <= 5.0; time += 0.02)
            {
                if (time <= 3.0)
                {
                    delay.RecordChangeAt(time);
                }
                if (delay.IsSaveDueAt(time))
                {
                    saveCount++;
                }
            }

            Assert.That(saveCount, Is.InRange(1, 2));
        }

        [Test]
        public void TakeUnsavedChangeEmptiesTheDelaySoQuitSavesOnce()
        {
            SettingsSaveDelay delay = new SettingsSaveDelay();
            delay.RecordChangeAt(1.0);

            Assert.IsTrue(delay.TakeUnsavedChange());
            Assert.IsFalse(delay.TakeUnsavedChange());
            Assert.IsFalse(delay.IsSaveDueAt(5.0));
        }
    }
}
