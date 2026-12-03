using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    internal class AppliedValueMathTests
    {
        [Test]
        public void ShakeKeepsDesignedRatio()
        {
            Assert.AreEqual(0.25f, CameraShakeMath.ScaledGain(0.5f, 0.5f), 0.0001f);
            Assert.AreEqual(0.5f, CameraShakeMath.ScaledGain(1f, 0.5f), 0.0001f);
        }

        [Test]
        public void ShakeAtZeroIsNone()
        {
            Assert.AreEqual(0f, CameraShakeMath.ScaledGain(1f, 0f));
        }

        [Test]
        public void BiggerScaleSmallerCanvas()
        {
            Vector2 scaled = UIScaleMath.ScaledReferenceResolution(new Vector2(1920f, 1080f), 1.25f);

            Assert.AreEqual(1536f, scaled.x, 0.001f);
            Assert.AreEqual(864f, scaled.y, 0.001f);
        }

        [Test]
        public void ZeroScaleKeepsDesigned()
        {
            Vector2 designed = new Vector2(1920f, 1080f);

            Assert.AreEqual(designed, UIScaleMath.ScaledReferenceResolution(designed, 0f));
        }

        [Test]
        public void InversionFlipsTheGain()
        {
            Assert.AreEqual(2f, CameraAxisGain.Calculate(2f, false, false));
            Assert.AreEqual(-2f, CameraAxisGain.Calculate(2f, true, false));
            Assert.AreEqual(-2f, CameraAxisGain.Calculate(2f, false, true));
        }

        [Test]
        public void DoubleInversionIsNormal()
        {
            Assert.AreEqual(2f, CameraAxisGain.Calculate(2f, true, true));
        }
    }
}
