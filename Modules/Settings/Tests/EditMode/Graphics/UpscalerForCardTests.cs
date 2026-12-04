using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    internal class UpscalerForCardTests
    {
        private const int NVIDIA = 0x10DE;
        private const int AMD = 0x1002;
        private const int INTEL = 0x8086;

        private static readonly string[] EVERYTHING = { "off", "amd.fsr1", "unity.stp", "amd.fsr2", "amd.fsr3", "amd.fsr4", "nvidia.dlss4" };
        private static readonly string[] OLD_UNITY = { "off", "amd.fsr1", "unity.stp" };
        private static readonly string[] FSR1_ONLY = { "off", "amd.fsr1" };

        [Test]
        public void NvidiaPicksDlss()
        {
            Assert.AreEqual("nvidia.dlss4", UpscalerForCard.Pick(NVIDIA, EVERYTHING));
        }

        [Test]
        public void NvidiaNoDlssPicksFsr1()
        {
            Assert.AreEqual("amd.fsr1", UpscalerForCard.Pick(NVIDIA, OLD_UNITY));
        }

        [Test]
        public void AmdPicksNewestFsr()
        {
            Assert.AreEqual("amd.fsr4", UpscalerForCard.Pick(AMD, EVERYTHING));
        }

        [Test]
        public void OldAmdPicksFsr1()
        {
            Assert.AreEqual("amd.fsr1", UpscalerForCard.Pick(AMD, OLD_UNITY));
        }

        [Test]
        public void IntelPicksStp()
        {
            Assert.AreEqual("unity.stp", UpscalerForCard.Pick(INTEL, EVERYTHING));
        }

        [Test]
        public void UnknownNoStpPicksFsr1()
        {
            Assert.AreEqual("amd.fsr1", UpscalerForCard.Pick(0x1234, FSR1_ONLY));
        }

        [Test]
        public void NothingInstalledPicksOff()
        {
            Assert.AreEqual("off", UpscalerForCard.Pick(NVIDIA, new[] { "off" }));
        }
    }
}
