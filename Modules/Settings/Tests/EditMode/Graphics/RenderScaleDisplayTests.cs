using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    internal class RenderScaleDisplayTests
    {
        [Test]
        public void FullSizeShowsHundred()
        {
            RenderScaleSetting renderScale = new RenderScaleSetting();

            Assert.AreEqual(100f, renderScale.DisplayValueFor(1.0f), 0.001f);
        }

        [Test]
        public void LimitsShowTenTo150()
        {
            RenderScaleSetting renderScale = new RenderScaleSetting();

            Assert.AreEqual(10f, renderScale.DisplayValueFor(renderScale.MinValue), 0.001f);
            Assert.AreEqual(150f, renderScale.DisplayValueFor(renderScale.MaxValue), 0.001f);
        }
    }
}
