using System.Linq;
using AbstractPixel.GameManagement.Debugging;
using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.GameManagement.Tests
{
    public class RequesterLabelTests
    {
        private MachineTestRig rig;
        private GameObject requester;

        [SetUp]
        public void SetUp()
        {
            rig = new MachineTestRig();
            requester = new GameObject("Settings Reactor");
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

        private TransitionRecord Ask(string _name, Object _object)
        {
            rig.Machine.Request(rig.Play, _name, _object);
            return rig.Machine.Journal.Records.Last();
        }

        [Test]
        public void TheOriginIsTheComponentKindInPlainWords()
        {
            Assert.AreEqual("State Button", RequesterLabel.OriginOf(typeof(StateButtonRequester)));
            Assert.AreEqual("Back", RequesterLabel.OriginOf(typeof(BackRequester)));
            Assert.AreEqual("Next State", RequesterLabel.OriginOf(typeof(NextStateRequester)));
        }

        [Test]
        public void NoKindGivesNoOrigin()
        {
            Assert.AreEqual(string.Empty, RequesterLabel.OriginOf(null));
        }

        [Test]
        public void TheLabelHasTheNameFirstAndTheOriginAfterIt()
        {
            TransitionRecord record = Ask("Settings Reactor", requester.AddComponent<NextStateRequester>());
            RequesterLabel label = RequesterLabel.From(record);
            Assert.AreEqual("Settings Reactor", label.Name);
            Assert.AreEqual("Next State", label.Origin);
            Assert.AreEqual("Settings Reactor (Next State)", label.Full);
        }

        [Test]
        public void APlainNameHasNoOriginAndNoBrackets()
        {
            RequesterLabel label = RequesterLabel.From(Ask("Scene change", null));
            Assert.AreEqual("Scene change", label.Full);
            Assert.AreEqual(string.Empty, label.Origin);
        }

        [Test]
        public void ARecordRemembersTheKindOfRequesterEvenAfterItIsDestroyed()
        {
            Component component = requester.AddComponent<BackRequester>();
            TransitionRecord record = Ask("x", component);
            Object.DestroyImmediate(requester);
            requester = null;
            Assert.AreEqual(typeof(BackRequester), record.RequesterType);
            Assert.AreEqual("Back", RequesterLabel.From(record).Origin);
        }

        [Test]
        public void ARequestWithNoObjectHasNoKind()
        {
            Assert.IsNull(Ask("x", null).RequesterType);
        }

        [Test]
        public void TheOverlayJournalGroupCarriesTheSameLabel()
        {
            Ask("Settings Reactor", requester.AddComponent<NextStateRequester>());
            DebuggerSnapshot snapshot = DebuggerSnapshot.From(rig.Machine, rig.Catalog);
            Assert.AreEqual("Settings Reactor", snapshot.Journal[0].RequesterName);
            Assert.AreEqual("Next State", snapshot.Journal[0].RequesterOrigin);
        }

        [Test]
        public void TheFooterNamesTheRequesterAndWhatAskedForIt()
        {
            TransitionRecord record = Ask("Settings Reactor", requester.AddComponent<NextStateRequester>());
            RowDetails details = RowDetails.From(record, rig.Catalog);
            Assert.AreEqual("Settings Reactor (Next State)", details.RequesterText);
        }

        [Test]
        public void TheFooterSaysWhenNoRequesterWasNamed()
        {
            RowDetails details = RowDetails.From(Ask("", null), rig.Catalog);
            Assert.AreEqual("No requester was named.", details.RequesterText);
        }

        [Test]
        public void TheFooterShowsTheReasonOfARefusal()
        {
            rig.Machine.Request(rig.GameOver, "a");
            rig.Machine.Request(rig.Play, "b");
            TransitionRecord refusal = rig.Machine.Journal.Records.Last();
            Assert.AreEqual(refusal.Reason, RowDetails.From(refusal, rig.Catalog).ReasonText);
        }

        [Test]
        public void TheReasonIsLeftOutWhenTheFooterAlreadySaysNoEffectChanged()
        {
            rig.Machine.Request(rig.Play, "a");
            rig.Machine.Request(rig.Pause, "b");
            rig.Machine.Request(rig.Settings_, "c");
            TransitionRecord applied = rig.Machine.Journal.Records.Last(_record => _record.Kind == TransitionKind.Applied);
            RowDetails details = RowDetails.From(applied, rig.Catalog);
            Assert.AreEqual("No effect changed.", details.Message);
            Assert.AreEqual(string.Empty, details.ReasonText);
        }

        [Test]
        public void ThePresentToggleKeyAndActionAreBothNamed()
        {
            string hint = DebuggerToggleHint.For("F8", "Backquote", "Toggle");
            StringAssert.Contains("F8 in the Editor", hint);
            StringAssert.Contains("Backquote (action Toggle)", hint);
        }

        [Test]
        public void WithNoActionTheHintSaysWhereToSetOne()
        {
            string hint = DebuggerToggleHint.For("F8", null, null);
            StringAssert.Contains("F8 in the Editor", hint);
            StringAssert.Contains("no action set", hint);
            StringAssert.Contains("Project Settings > Game Management > Debugger", hint);
        }

        [Test]
        public void WithNoKeyAtAllTheHintSaysToSetAnAction()
        {
            StringAssert.Contains("No toggle input", DebuggerToggleHint.For(null, null, null));
        }
    }
}
