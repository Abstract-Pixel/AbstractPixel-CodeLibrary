using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>Refused requests wait for the higher state to go. A request with no requester name must not wipe out another one.</summary>
    public class PendingRequestsTests
    {
        private StateSO high;
        private StateSO play;
        private StateSO settings;

        [SetUp]
        public void SetUp()
        {
            high = ScriptableObject.CreateInstance<StateSO>();
            play = ScriptableObject.CreateInstance<StateSO>();
            settings = ScriptableObject.CreateInstance<StateSO>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(high);
            Object.DestroyImmediate(play);
            Object.DestroyImmediate(settings);
        }

        private static MachineStep Step(StateSO _state, string _requester)
        {
            return new MachineStep { Kind = MachineStepKind.Request, State = _state, Requester = _requester };
        }

        [Test]
        public void PendingRequests_NamelessRequestsForDifferentStatesAreBothKept()
        {
            PendingRequests pending = new PendingRequests();

            pending.Keep(Step(play, null), high);
            pending.Keep(Step(settings, null), high);

            Assert.AreEqual(2, pending.Count);
        }

        [Test]
        public void PendingRequests_NamelessRequestsForTheSameStateStayOne()
        {
            PendingRequests pending = new PendingRequests();

            pending.Keep(Step(play, null), high);
            pending.Keep(Step(play, string.Empty), high);

            Assert.AreEqual(1, pending.Count);
        }

        [Test]
        public void PendingRequests_SameNamedRequesterStillReplacesItsOlderRequest()
        {
            PendingRequests pending = new PendingRequests();

            pending.Keep(Step(play, "Level loader"), high);
            pending.Keep(Step(settings, "Level loader"), high);

            Assert.AreEqual(1, pending.Count);
        }
    }
}
