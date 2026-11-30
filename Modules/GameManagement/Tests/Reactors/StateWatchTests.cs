using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AbstractPixel.GameManagement.Tests
{
    public class StateWatchTests
    {
        private MachineTestRig rig;
        private List<string> heard;

        [SetUp]
        public void SetUp()
        {
            rig = new MachineTestRig();
            GameStates.Use(rig.Machine);
            heard = new List<string>();
        }

        [TearDown]
        public void TearDown()
        {
            GameStates.ResetForNewPlaySession();
            rig.Dispose();
        }

        private StateWatch Watch(StateSO _state)
        {
            StateWatch watch = new StateWatch(_state);
            watch.Entered += () => heard.Add("Entered");
            watch.Applied += () => heard.Add("Applied");
            watch.Left += () => heard.Add("Left");
            watch.Covered += () => heard.Add("Covered");
            watch.Uncovered += () => heard.Add("Uncovered");
            return watch;
        }

        [Test]
        public void ReportsEnteredAppliedAndLeft()
        {
            StateWatch watch = Watch(rig.Play);
            watch.Bind();
            rig.Machine.Request(rig.Play);
            rig.Machine.Leave(rig.Play);
            watch.Unbind();
            CollectionAssert.AreEqual(new[] { "Entered", "Applied", "Left" }, heard);
        }

        [Test]
        public void AppliedWaitsForTheExecutionDelay()
        {
            rig.GameOver.StateExecutionDelay = 1.4f;
            StateWatch watch = Watch(rig.GameOver);
            watch.Bind();
            rig.Machine.Request(rig.GameOver);
            CollectionAssert.AreEqual(new[] { "Entered" }, heard);
            rig.Clock.Advance(1.5);
            rig.Machine.Tick();
            CollectionAssert.AreEqual(new[] { "Entered", "Applied" }, heard);
            watch.Unbind();
        }

        [Test]
        public void ASubStateOnTopCoversItsParentAndLeavingItUncoversIt()
        {
            rig.Machine.Request(rig.Play);
            rig.Machine.Request(rig.Pause);
            StateWatch watch = Watch(rig.Pause);
            watch.Bind();
            heard.Clear();
            rig.Machine.Request(rig.Settings_);
            CollectionAssert.AreEqual(new[] { "Covered" }, heard);
            rig.Machine.Leave(rig.Settings_);
            // Pause's effects apply again when Settings leaves, so an Applied may come too; the order of cover events is what counts.
            CollectionAssert.AreEqual(new[] { "Covered", "Uncovered" }, heard.FindAll(_word => _word.EndsWith("overed")));
            watch.Unbind();
        }

        [Test]
        public void SyncOnBindUnderASubStateReportsCovered()
        {
            rig.Machine.Request(rig.Play);
            rig.Machine.Request(rig.Pause);
            rig.Machine.Request(rig.Settings_);
            StateWatch watch = Watch(rig.Pause);
            watch.Bind();
            watch.Unbind();
            CollectionAssert.AreEqual(new[] { "Entered", "Applied", "Covered" }, heard);
        }

        [Test]
        public void SyncOnBindReportsAnAlreadyActiveState()
        {
            rig.Machine.Request(rig.Play);
            StateWatch watch = Watch(rig.Play);
            watch.Bind();
            watch.Unbind();
            CollectionAssert.AreEqual(new[] { "Entered", "Applied" }, heard);
        }

        [Test]
        public void SyncDuringTheDelayReportsOnlyEntered()
        {
            rig.GameOver.StateExecutionDelay = 1.4f;
            rig.Machine.Request(rig.GameOver);
            StateWatch watch = Watch(rig.GameOver);
            watch.Bind();
            watch.Unbind();
            CollectionAssert.AreEqual(new[] { "Entered" }, heard);
        }

        [Test]
        public void F23_BindWithAThrowingHandlerDoesNotThrowAndOthersStillRun()
        {
            rig.Machine.Request(rig.Play);
            StateWatch watch = Watch(rig.Play);
            watch.Entered += () => throw new System.InvalidOperationException("boom from an Entered handler");
            watch.Entered += () => heard.Add("Entered after the throw");

            LogAssert.Expect(LogType.Error, new Regex("boom from an Entered handler"));
            Assert.DoesNotThrow(() => watch.Bind(), "OnEnable calls Bind, so a throw here would stop the component from enabling.");
            watch.Unbind();

            CollectionAssert.AreEqual(new[] { "Entered", "Entered after the throw", "Applied" }, heard);
        }

        [Test]
        public void OtherStatesAreIgnored()
        {
            StateWatch watch = Watch(rig.Pause);
            watch.Bind();
            rig.Machine.Request(rig.Play);
            watch.Unbind();
            Assert.IsEmpty(heard);
        }
    }
}
