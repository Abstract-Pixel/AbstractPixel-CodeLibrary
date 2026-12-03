using System.Collections.Generic;
using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    public class LevelExposureTests
    {
        [Test]
        public void NoVolumeMeansNoExposure()
        {
            Assert.AreEqual(0f, LevelExposure.Resolve(new List<ExposureSource>()), 0.0001f);
        }

        [Test]
        public void OneVolumeGivesItsOwnExposure()
        {
            List<ExposureSource> volumes = new List<ExposureSource>
            {
                new ExposureSource(0f, 1f, true, -1.08f)
            };

            Assert.AreEqual(-1.08f, LevelExposure.Resolve(volumes), 0.0001f);
        }

        [Test]
        public void HigherPriorityWinsWhateverTheListOrder()
        {
            List<ExposureSource> volumes = new List<ExposureSource>
            {
                new ExposureSource(5f, 1f, true, 0.4f),
                new ExposureSource(1f, 1f, true, -1f)
            };

            Assert.AreEqual(0.4f, LevelExposure.Resolve(volumes), 0.0001f);
        }

        [Test]
        public void AVolumeWithoutExposureLeavesTheValueBelowIt()
        {
            List<ExposureSource> volumes = new List<ExposureSource>
            {
                new ExposureSource(0f, 1f, true, 0.25f),
                new ExposureSource(3f, 1f, false, 9f)
            };

            Assert.AreEqual(0.25f, LevelExposure.Resolve(volumes), 0.0001f);
        }

        [Test]
        public void PartWeightBlendsWithTheValueBelowLikeUnity()
        {
            List<ExposureSource> volumes = new List<ExposureSource>
            {
                new ExposureSource(0f, 1f, true, 1f),
                new ExposureSource(2f, 0.5f, true, -1f),
                new ExposureSource(1f, 1f, false, 0f)
            };

            Assert.AreEqual(0f, LevelExposure.Resolve(volumes), 0.0001f);
        }

        [Test]
        public void ShownExposureIsLevelExposurePlusOffset()
        {
            Assert.AreEqual(-0.08f, LevelExposure.WithOffset(-1.08f, 1f), 0.0001f);
        }
    }
}
