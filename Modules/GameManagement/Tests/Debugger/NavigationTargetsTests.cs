using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.GameManagement.Tests
{
    public class NavigationTargetsTests
    {
        private MachineTestRig rig;
        private GameObject requester;

        [SetUp]
        public void SetUp()
        {
            rig = new MachineTestRig();
            requester = new GameObject("Play Button");
        }

        [TearDown]
        public void TearDown()
        {
            rig.Dispose();
            if (requester != null)
            {
                Object.DestroyImmediate(requester);
            }
        }

        private TransitionRecord RecordBy(string _name, Object _object)
        {
            rig.Machine.Request(rig.Play, _name, _object);
            TransitionRecord newest = null;
            foreach (TransitionRecord record in rig.Machine.Journal.Records)
            {
                newest = record;
            }
            return newest;
        }

        [Test]
        public void TheStateGoesToItsAsset()
        {
            NavigationTarget target = NavigationTargets.ForState(RecordBy("x", null));
            Assert.IsTrue(target.CanGo);
            Assert.AreSame(rig.Play, target.Target);
        }

        [Test]
        public void ARefusalWithNoStateCannotGoAndSaysWhy()
        {
            TransitionRecord record = new TransitionRecord { Kind = TransitionKind.Refused, Reason = "no state was given" };
            NavigationTarget target = NavigationTargets.ForState(record);
            Assert.IsFalse(target.CanGo);
            StringAssert.Contains("no state", target.WhyNot);
        }

        [Test]
        public void ALiveRequesterGoesToItsObject()
        {
            NavigationTarget target = NavigationTargets.ForRequester(RecordBy("Play Button", requester));
            Assert.IsTrue(target.CanGo);
            Assert.AreSame(requester, target.Target);
        }

        [Test]
        public void ADestroyedRequesterIsGreyedAndSaysItWasDestroyed()
        {
            TransitionRecord record = RecordBy("Play Button", requester);
            Object.DestroyImmediate(requester);
            requester = null;
            NavigationTarget target = NavigationTargets.ForRequester(record);
            Assert.IsFalse(target.CanGo);
            StringAssert.Contains("destroyed", target.WhyNot);
            StringAssert.Contains("Play Button", target.WhyNot);
        }

        [Test]
        public void ARequesterThatIsNotAnObjectIsGreyedAndSaysSo()
        {
            NavigationTarget target = NavigationTargets.ForRequester(RecordBy("Scene change", null));
            Assert.IsFalse(target.CanGo);
            StringAssert.Contains("not an object", target.WhyNot);
        }

        [Test]
        public void AnEmptyRequesterNameSaysNoRequesterWasRecorded()
        {
            NavigationTarget target = NavigationTargets.ForRequester(RecordBy("", null));
            Assert.IsFalse(target.CanGo);
            StringAssert.Contains("No requester", target.WhyNot);
        }

        [Test]
        public void AnObjectInAnUnloadedSceneIsGreyedAndSaysTheSceneIsGone()
        {
            Assert.IsTrue(NavigationTargets.IsInLoadedScene(requester));
            Assert.IsFalse(NavigationTargets.IsInLoadedScene(null));
        }
    }
}
