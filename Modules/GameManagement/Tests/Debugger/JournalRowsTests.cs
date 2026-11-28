using System.Collections.Generic;
using System.Linq;
using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;

namespace AbstractPixel.GameManagement.Tests
{
    public class JournalRowsTests
    {
        private MachineTestRig rig;

        [SetUp]
        public void SetUp()
        {
            rig = new MachineTestRig();
            rig.Machine.Request(rig.Play, "a");
            rig.Clock.Advance(1);
            rig.Machine.Request(rig.Pause, "b");
            rig.Clock.Advance(1);
            rig.Machine.Request(rig.MainMenu, "c");
            rig.Machine.Request(rig.GameOver, "d");
            rig.Machine.Request(rig.Play, "refused: GameOver is higher");
        }

        [TearDown]
        public void TearDown()
        {
            rig.Dispose();
        }

        private List<JournalRow> Rows(JournalOutcomes _shown, bool _newestFirst)
        {
            return JournalRows.Build(rig.Machine.Journal.Records.ToList(), _shown, _newestFirst);
        }

        [Test]
        public void NewestFirstPutsTheLastRecordOnTopAndNumbersItOne()
        {
            List<JournalRow> rows = Rows(JournalOutcomes.All, true);
            Assert.AreEqual(1, rows[0].Number);
            Assert.AreEqual(rows.Count, rows[rows.Count - 1].Number);
            Assert.AreSame(rig.Machine.Journal.Records.Last(), rows[0].Record);
        }

        [Test]
        public void OldestFirstReversesTheOrderButKeepsEachNumber()
        {
            List<JournalRow> newest = Rows(JournalOutcomes.All, true);
            List<JournalRow> oldest = Rows(JournalOutcomes.All, false);
            CollectionAssert.AreEqual(newest.Select(_row => _row.Number).Reverse(), oldest.Select(_row => _row.Number));
            CollectionAssert.AreEqual(newest.Select(_row => _row.Record).Reverse(), oldest.Select(_row => _row.Record));
        }

        [Test]
        public void RefusedAloneShowsOnlyRefusals()
        {
            List<JournalRow> rows = Rows(JournalOutcomes.Refused, true);
            Assert.IsNotEmpty(rows);
            Assert.IsTrue(rows.All(_row => _row.Record.Kind == TransitionKind.Refused));
        }

        [Test]
        public void AFilteredRowKeepsTheNumberItHasInTheFullJournal()
        {
            List<JournalRow> all = Rows(JournalOutcomes.All, true);
            List<JournalRow> refused = Rows(JournalOutcomes.Refused, true);
            foreach (JournalRow row in refused)
            {
                Assert.AreEqual(all.Find(_row => _row.Record == row.Record).Number, row.Number);
            }
        }

        [Test]
        public void SeveralOutcomesCanBeShownAtOnce()
        {
            List<JournalRow> rows = Rows(JournalOutcomes.Entered | JournalOutcomes.Left, true);
            Assert.IsTrue(rows.All(_row => _row.Record.Kind == TransitionKind.Entered || _row.Record.Kind == TransitionKind.Left));
            Assert.IsNotEmpty(rows);
        }

        [Test]
        public void NoOutcomeShowsNothing()
        {
            Assert.IsEmpty(Rows(JournalOutcomes.None, true));
        }

        [Test]
        public void AnEmptyJournalGivesNoRows()
        {
            Assert.IsEmpty(JournalRows.Build(new List<TransitionRecord>(), JournalOutcomes.All, true));
        }
    }
}
