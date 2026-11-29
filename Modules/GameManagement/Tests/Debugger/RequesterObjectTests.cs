using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.GameManagement.Tests
{
    public class RequesterObjectTests
    {
        private MachineTestRig rig;
        private GameObject requester;

        [SetUp]
        public void SetUp()
        {
            rig = new MachineTestRig();
            GameStates.Use(rig.Machine);
            requester = new GameObject("Play Button");
        }

        [TearDown]
        public void TearDown()
        {
            GameStates.ResetForNewPlaySession();
            rig.Dispose();
            if (requester != null)
            {
                Object.DestroyImmediate(requester);
            }
        }

        private TransitionRecord Newest()
        {
            TransitionRecord newest = null;
            foreach (TransitionRecord record in rig.Machine.Journal.Records)
            {
                newest = record;
            }
            return newest;
        }

        [Test]
        public void ARequestRecordsTheObjectThatAskedForIt()
        {
            rig.Machine.Request(rig.Play, "Play Button", requester);
            Assert.AreSame(requester, Newest().RequesterObject);
            Assert.IsTrue(Newest().HadRequesterObject);
        }

        [Test]
        public void ARefusalRecordsTheObjectToo()
        {
            rig.Machine.Request(rig.Play, "first");
            rig.Machine.Request(rig.GameOver, "second", requester);
            rig.Machine.Request(rig.MainMenu, "Play Button", requester);
            Assert.AreEqual(TransitionKind.Refused, Newest().Kind);
            Assert.AreSame(requester, Newest().RequesterObject);
        }

        [Test]
        public void LeavingRecordsTheObjectToo()
        {
            rig.Machine.Request(rig.Play, "first");
            rig.Machine.Leave(rig.Play, "Play Button", requester);
            Assert.AreEqual(TransitionKind.Left, Newest().Kind);
            Assert.AreSame(requester, Newest().RequesterObject);
        }

        [Test]
        public void ARequestWithNoObjectRecordsNone()
        {
            rig.Machine.Request(rig.Play, "Scene change");
            Assert.IsNull(Newest().RequesterObject);
            Assert.IsFalse(Newest().HadRequesterObject);
        }

        [Test]
        public void TheObjectOfOneRequestIsNotRememberedByTheNext()
        {
            rig.Machine.Request(rig.Play, "Play Button", requester);
            rig.Machine.Request(rig.Pause, "no object");
            Assert.IsNull(Newest().RequesterObject);
        }

        [Test]
        public void ADestroyedObjectReadsAsNoneButIsRememberedAsHavingExisted()
        {
            rig.Machine.Request(rig.Play, "Play Button", requester);
            Object.DestroyImmediate(requester);
            requester = null;
            Assert.IsNull(Newest().RequesterObject);
            Assert.IsTrue(Newest().HadRequesterObject);
        }

        [Test]
        public void TheMachineLetsGoOfTheRequesterOnceTheRequestIsDone()
        {
            rig.Machine.Request(rig.Play, "Play Button", requester);

            FieldInfo held = typeof(GameStateMachine).GetField("stepRequesterObject", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(held, "The machine's field for the requester being handled was renamed: update this test.");
            Assert.IsNull(held.GetValue(rig.Machine), "The machine still holds the requester after the request, so it keeps the object alive.");
        }

        [Test]
        public void TheRequesterComponentsPassThemselves()
        {
            Transform component = requester.transform;
            StateRequestRules.Perform(rig.Play, StateRequestKind.Enter, component);
            Assert.AreSame(component, Newest().RequesterObject);
            Assert.AreEqual("Play Button", Newest().Requester);
        }
    }
}
