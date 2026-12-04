using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    internal class UpscalerQualityModesTests
    {
        [Test]
        public void EachModeHasItsRenderScale()
        {
            Assert.AreEqual(1.0f, UpscalerQualityModes.RenderScaleOf(UpscalerQualityModes.NATIVE), 0.001f);
            Assert.AreEqual(0.67f, UpscalerQualityModes.RenderScaleOf(UpscalerQualityModes.QUALITY), 0.001f);
            Assert.AreEqual(0.58f, UpscalerQualityModes.RenderScaleOf(UpscalerQualityModes.BALANCED), 0.001f);
            Assert.AreEqual(0.5f, UpscalerQualityModes.RenderScaleOf(UpscalerQualityModes.PERFORMANCE), 0.001f);
            Assert.AreEqual(0.33f, UpscalerQualityModes.RenderScaleOf(UpscalerQualityModes.ULTRA_PERFORMANCE), 0.001f);
        }

        [Test]
        public void ModeScaleFindsMode()
        {
            Assert.AreEqual(UpscalerQualityModes.BALANCED, UpscalerQualityModes.ModeFor(0.58f));
        }

        [Test]
        public void HandScaleIsCustom()
        {
            Assert.AreEqual(UpscalerQualityModes.CUSTOM, UpscalerQualityModes.ModeFor(0.8f));
        }

        [Test]
        public void PresetTableMatches()
        {
            Assert.AreEqual(UpscalerQualityModes.PERFORMANCE, UpscalerQualityModes.ForPresetLevel(0, 4));
            Assert.AreEqual(UpscalerQualityModes.BALANCED, UpscalerQualityModes.ForPresetLevel(1, 4));
            Assert.AreEqual(UpscalerQualityModes.QUALITY, UpscalerQualityModes.ForPresetLevel(2, 4));
            Assert.AreEqual(UpscalerQualityModes.NATIVE, UpscalerQualityModes.ForPresetLevel(3, 4));
        }
    }
}
