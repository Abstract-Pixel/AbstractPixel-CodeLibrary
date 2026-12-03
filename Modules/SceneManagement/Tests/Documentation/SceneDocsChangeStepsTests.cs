using AbstractPixel.EditorModules.Documentation;
using NUnit.Framework;

namespace AbstractPixel.SceneManagement.Documentation.Tests
{
    public class SceneDocsChangeStepsTests
    {
        [Test]
        public void TheSceneChangeStepsNeverOverlapAtRestOrWhileMoving()
        {
            Assert.IsNull(DocsStepThroughLayout.FirstOverlap(SceneDocsChangeSteps.All()));
        }
    }
}
