using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>F22: a Next State Requester that leaves a state and goes to the same state gets a Problems row that names it.</summary>
    public class NextStateRuleProblemTests
    {
        private StateSO pause;
        private StateSO play;

        [SetUp]
        public void SetUp()
        {
            pause = ScriptableObject.CreateInstance<StateSO>();
            pause.name = "Pause";
            play = ScriptableObject.CreateInstance<StateSO>();
            play.name = "Play";
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(pause);
            Object.DestroyImmediate(play);
        }

        [Test]
        public void F22_SameStateNamesTheStateAndSaysToPickAnotherTarget()
        {
            string message = NextStateRuleProblems.Find(pause, pause);

            Assert.IsNotNull(message);
            StringAssert.Contains("Pause", message);
            StringAssert.Contains("another", message);
        }

        [Test]
        public void F22_DifferentStatesHaveNoProblem()
        {
            Assert.IsNull(NextStateRuleProblems.Find(pause, play));
        }

        [Test]
        public void F22_EmptyFieldsHaveNoProblem()
        {
            Assert.IsNull(NextStateRuleProblems.Find(null, null));
            Assert.IsNull(NextStateRuleProblems.Find(pause, null));
            Assert.IsNull(NextStateRuleProblems.Find(null, pause));
        }
    }
}
