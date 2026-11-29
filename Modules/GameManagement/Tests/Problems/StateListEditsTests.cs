using NUnit.Framework;
using AbstractPixel.GameManagement.Editor;
using UnityEngine;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>F16: "Add to list" puts the new state at the lowest rank, which is the last index.</summary>
    public class StateListEditsTests
    {
        private MachineTestRig rig;

        [SetUp]
        public void SetUp()
        {
            rig = new MachineTestRig();
            rig.Catalog.States.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            rig.Dispose();
        }

        [Test]
        public void F16_AddPutsTheNewStateLastAndKeepsTheOthersRanks()
        {
            rig.Catalog.States.AddRange(new[] { rig.GameOver, rig.MainMenu, rig.Play });

            StateListEdits.Add(rig.Catalog, rig.Pause);

            Assert.AreEqual(4, rig.Catalog.States.Count);
            Assert.AreSame(rig.Pause, rig.Catalog.States[3], "the new state is last: the lowest rank");
            Assert.AreSame(rig.GameOver, rig.Catalog.States[0]);
            Assert.AreSame(rig.MainMenu, rig.Catalog.States[1]);
            Assert.AreSame(rig.Play, rig.Catalog.States[2]);
            Assert.IsTrue(rig.Catalog.Outranks(rig.GameOver, rig.Pause), "the others still outrank the new state");
            Assert.IsTrue(rig.Catalog.Outranks(rig.Play, rig.Pause));
        }

        [Test]
        public void F16_AddingAListedStateChangesNothing()
        {
            rig.Catalog.States.AddRange(new[] { rig.GameOver, rig.Play });

            StateListEdits.Add(rig.Catalog, rig.Play);

            Assert.AreEqual(2, rig.Catalog.States.Count);
            Assert.AreSame(rig.Play, rig.Catalog.States[1]);
        }
    }
}
