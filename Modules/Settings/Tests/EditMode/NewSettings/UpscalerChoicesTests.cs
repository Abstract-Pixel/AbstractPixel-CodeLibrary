using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    internal class UpscalerChoicesTests
    {
        [Test]
        public void OldUnityListsThree()
        {
            UpscalerChoices choices = UpscalerChoices.ForOldUnity(true);

            CollectionAssert.AreEqual(new[] { UpscalerChoices.OFF_ID, "amd.fsr1", "unity.stp" }, choices.Ids);
            CollectionAssert.AreEqual(new[] { "Off", "FSR 1", "STP" }, choices.DisplayNames);
        }

        [Test]
        public void NewUnityListsInstalled()
        {
            string[] registered = { "unity.auto", "unity.bilinear", "unity.point", "amd.fsr1", "unity.stp", "nvidia.dlss4" };

            UpscalerChoices choices = UpscalerChoices.FromRegistered(registered, true);

            CollectionAssert.AreEqual(new[] { UpscalerChoices.OFF_ID, "amd.fsr1", "unity.stp", "nvidia.dlss4" }, choices.Ids);
            CollectionAssert.AreEqual(new[] { "Off", "FSR 1", "STP", "DLSS 4" }, choices.DisplayNames);
        }

        [Test]
        public void UnknownIdIsNotFound()
        {
            UpscalerChoices choices = UpscalerChoices.ForOldUnity(true);

            Assert.AreEqual(2, choices.PositionOf("unity.stp"));
            Assert.AreEqual(-1, choices.PositionOf("nvidia.dlss4"));
        }

        [Test]
        public void StpIsNotOfferedWhenTheBuildHasNoStpResources()
        {
            string[] registered = { "unity.auto", "amd.fsr1", "unity.stp", "nvidia.dlss4" };

            UpscalerChoices oldChoices = UpscalerChoices.ForOldUnity(false);
            UpscalerChoices newChoices = UpscalerChoices.FromRegistered(registered, false);

            CollectionAssert.AreEqual(new[] { UpscalerChoices.OFF_ID, "amd.fsr1" }, oldChoices.Ids);
            CollectionAssert.AreEqual(new[] { UpscalerChoices.OFF_ID, "amd.fsr1", "nvidia.dlss4" }, newChoices.Ids);
            Assert.AreEqual(-1, oldChoices.PositionOf("unity.stp"), "A saved STP must fall back to Off.");
        }

        [Test]
        public void TemporalUpscalersAreKnown()
        {
            Assert.IsTrue(UpscalerChoices.IsTemporal("unity.stp"));
            Assert.IsTrue(UpscalerChoices.IsTemporal("nvidia.dlss4"));
            Assert.IsTrue(UpscalerChoices.IsTemporal("amd.fsr3"));
            Assert.IsFalse(UpscalerChoices.IsTemporal("amd.fsr1"));
            Assert.IsFalse(UpscalerChoices.IsTemporal(UpscalerChoices.OFF_ID));
        }
    }
}
