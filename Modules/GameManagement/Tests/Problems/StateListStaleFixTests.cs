using System.Collections.Generic;
using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>F17: a fix button made before the list changed must not act on whatever sits at the old index.</summary>
    public class StateListStaleFixTests
    {
        private GameStateCatalog catalog;
        private StateSO play;
        private StateSO pause;
        private StateSO menu;

        [SetUp]
        public void SetUp()
        {
            catalog = ScriptableObject.CreateInstance<GameStateCatalog>();
            play = Make("Play");
            pause = Make("Pause");
            menu = Make("Menu");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(catalog);
            Object.DestroyImmediate(play);
            Object.DestroyImmediate(pause);
            Object.DestroyImmediate(menu);
        }

        private static StateSO Make(string _name)
        {
            StateSO state = ScriptableObject.CreateInstance<StateSO>();
            state.name = _name;
            return state;
        }

        [Test]
        public void F17_AnOldEmptySlotFixAfterAStateWasRemovedRemovesNothingElseAndSaysTheListChanged()
        {
            catalog.States.Add(play);
            catalog.States.Add(null);
            catalog.States.Add(pause);
            List<StateProblem> problems = StateListValidator.Find(catalog);
            Assert.AreEqual(1, problems.Count);
            Assert.AreEqual(StateProblemKind.EmptySlot, problems[0].Kind);

            catalog.States.Remove(play);
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("list changed"));
            StateListValidator.Fix(catalog, problems[0]);

            Assert.AreEqual(2, catalog.States.Count);
            Assert.AreSame(pause, catalog.States[1]);
        }

        [Test]
        public void F17_AnOldEmptySlotFixAfterTheListGotShorterSaysTheListChanged()
        {
            catalog.States.Add(play);
            catalog.States.Add(pause);
            catalog.States.Add(null);
            List<StateProblem> problems = StateListValidator.Find(catalog);

            catalog.States.RemoveRange(1, 2);
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("list changed"));
            StateListValidator.Fix(catalog, problems[0]);

            Assert.AreEqual(1, catalog.States.Count);
            Assert.AreSame(play, catalog.States[0]);
        }

        [Test]
        public void F17_AnEmptySlotFixThatStillMatchesRemovesTheSlot()
        {
            catalog.States.Add(play);
            catalog.States.Add(null);
            List<StateProblem> problems = StateListValidator.Find(catalog);

            StateListValidator.Fix(catalog, problems[0]);

            Assert.AreEqual(1, catalog.States.Count);
            Assert.AreSame(play, catalog.States[0]);
        }

        [Test]
        public void F17_AnEditAtAnIndexThatNoLongerExistsRefusesWithOneMessageAndChangesNothing()
        {
            catalog.States.Add(play);

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("list changed"));
            StateListEdits.RemoveAt(catalog, 5);

            Assert.AreEqual(1, catalog.States.Count);
        }
    }
}
