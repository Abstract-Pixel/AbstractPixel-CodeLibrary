using AbstractPixel.EditorModules.Documentation;
using AbstractPixel.SaveSystem.Documentation;
using NUnit.Framework;

namespace AbstractPixel.SaveSystem.Tests
{
    public class SaveSystemSaveStepsTests
    {
        [Test]
        public void TheSaveStepsNeverOverlapAtRestOrWhileMoving()
        {
            Assert.IsNull(DocsStepThroughLayout.FirstOverlap(SaveSystemSaveSteps.All()));
        }

        [Test]
        public void TheLiveDataStaysInPlaceInEveryStep()
        {
            foreach (DocsStepThroughStep step in SaveSystemSaveSteps.All())
            {
                bool liveIsThere = false;
                foreach (DocsStagePlace place in step.Places)
                {
                    liveIsThere |= place.Label == "Live data" && place.Column == 0 && place.Row == 1;
                }
                Assert.IsTrue(liveIsThere, "Step '" + step.Title + "' must still show the live data where it was.");
            }
        }
    }
}
