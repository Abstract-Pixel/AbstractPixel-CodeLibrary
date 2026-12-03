using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    internal class FrameRateCounterTests
    {
        [Test]
        public void CountsHalfSecondWindow()
        {
            FrameRateCounter counter = new FrameRateCounter();
            bool updated = false;

            for (int frame = 0; frame < 30; frame++)
            {
                updated = counter.AddFrame(1f / 60f);
            }

            Assert.IsTrue(updated);
            Assert.AreEqual(60f, counter.FramesPerSecond, 0.01f);
            Assert.AreEqual(1000f / 60f, counter.FrameMilliseconds, 0.01f);
        }

        [Test]
        public void WaitsForFullWindow()
        {
            FrameRateCounter counter = new FrameRateCounter();

            bool updated = counter.AddFrame(0.1f);

            Assert.IsFalse(updated);
            Assert.AreEqual(0f, counter.FramesPerSecond);
        }

        [Test]
        public void RestartsAfterUpdate()
        {
            FrameRateCounter counter = new FrameRateCounter();
            counter.AddFrame(0.5f);

            counter.AddFrame(0.25f);
            counter.AddFrame(0.25f);

            Assert.AreEqual(4f, counter.FramesPerSecond, 0.01f);
        }
    }
}
