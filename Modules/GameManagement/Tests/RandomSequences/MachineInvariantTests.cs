using System.Collections.Generic;
using NUnit.Framework;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>Ticket 11b-D: each rule must say no to a bad case. A rule that never fails would let the random run pass for nothing.</summary>
    public class MachineInvariantTests
    {
        private RandomCatalog catalog;
        private StateSO play;
        private StateSO pause;
        private StateSO settings;
        private StateSO mainMenu;

        [SetUp]
        public void Build()
        {
            catalog = new RandomCatalog();
            play = Find("Play");
            pause = Find("Pause");
            settings = Find("Settings");
            mainMenu = Find("MainMenu");
        }

        [TearDown]
        public void CleanUp()
        {
            catalog.Dispose();
        }

        private StateSO Find(string _name)
        {
            foreach (StateSO state in catalog.States)
            {
                if (state.name == _name)
                {
                    return state;
                }
            }
            throw new KeyNotFoundException(_name);
        }

        [Test]
        public void RAND_SubStates_ANestedStackOnItsParentsPasses()
        {
            StateSO confirm = Find("Confirm");

            Assert.IsNull(MachineInvariants.SubStatesSitOnParents(new[] { play, pause, settings, confirm }));
            Assert.IsNull(MachineInvariants.SubStatesSitOnParents(new[] { mainMenu, settings }));
            Assert.IsNull(MachineInvariants.SubStatesSitOnParents(new StateSO[0]));
        }

        [Test]
        public void RAND_SubStates_ASubStateOnTheWrongParentFails()
        {
            string problem = MachineInvariants.SubStatesSitOnParents(new[] { play, settings });

            StringAssert.Contains("Settings", problem);
            StringAssert.Contains("not one of its parents", problem);
        }

        [Test]
        public void RAND_SubStates_ASubStateAtTheBottomFails()
        {
            string problem = MachineInvariants.SubStatesSitOnParents(new[] { pause });

            StringAssert.Contains("bottom", problem);
        }

        [Test]
        public void RAND_Effects_MatchingEffectsPass()
        {
            EffectWorld world = WorldAfter(new GameEffects { TimeScale = 0f, Cursor = GameCursorMode.Free, HudVisible = false });
            GameEffects machineApplied = new GameEffects { TimeScale = 0f, Cursor = GameCursorMode.Free, HudVisible = false };

            Assert.IsNull(MachineInvariants.AppliedEffectsMatchStack(new[] { mainMenu }, NoStateTimeScale.KeepLast, world, machineApplied));
        }

        [Test]
        public void RAND_Effects_AWrongTimeScaleInTheGameFails()
        {
            EffectWorld world = WorldAfter(new GameEffects { TimeScale = 1f, Cursor = GameCursorMode.Free, HudVisible = false });
            GameEffects machineApplied = new GameEffects { TimeScale = 0f, Cursor = GameCursorMode.Free, HudVisible = false };

            string problem = MachineInvariants.AppliedEffectsMatchStack(new[] { mainMenu }, NoStateTimeScale.KeepLast, world, machineApplied);

            StringAssert.Contains("time scale", problem);
        }

        [Test]
        public void RAND_Effects_AMachineThatSaysItAppliedTheWrongCursorFails()
        {
            EffectWorld world = WorldAfter(new GameEffects { TimeScale = 0f, Cursor = GameCursorMode.Free, HudVisible = false });
            GameEffects machineApplied = new GameEffects { TimeScale = 0f, Cursor = GameCursorMode.LockedHidden, HudVisible = false };

            string problem = MachineInvariants.AppliedEffectsMatchStack(new[] { mainMenu }, NoStateTimeScale.KeepLast, world, machineApplied);

            StringAssert.Contains("cursor", problem);
        }

        [Test]
        public void RAND_Effects_NothingAppliedYetFailsWhenAStateWantsSomething()
        {
            string problem = MachineInvariants.AppliedEffectsMatchStack(new[] { mainMenu }, NoStateTimeScale.KeepLast, new EffectWorld(), new GameEffects());

            StringAssert.Contains("nothing", problem);
        }

        [Test]
        public void RAND_Refusal_ARefusalThatLeftEverythingAloneIsFine()
        {
            StateSO[] stack = { play };
            TransitionRecord refusal = Refusal(stack, stack);

            Assert.IsNull(MachineInvariants.RefusalChangedNothing(refusal, stack, stack, 3, 3));
        }

        [Test]
        public void RAND_Refusal_ARefusalThatChangedTheStackFails()
        {
            StateSO[] before = { play };
            StateSO[] after = { play, pause };
            TransitionRecord refusal = Refusal(before, after);

            string problem = MachineInvariants.RefusalChangedNothing(refusal, after, before, 3, 3);

            StringAssert.Contains("changed the stack", problem);
        }

        [Test]
        public void RAND_Refusal_ARefusalThatSentEffectsFails()
        {
            StateSO[] stack = { play };
            TransitionRecord refusal = Refusal(stack, stack);

            string problem = MachineInvariants.RefusalChangedNothing(refusal, stack, stack, 4, 3);

            StringAssert.Contains("changed the effects", problem);
        }

        [Test]
        public void RAND_Refusal_ARefusedRequestThatDidNothingElseIsFine()
        {
            TransitionRecord[] records = { new TransitionRecord { Kind = TransitionKind.Refused, State = settings } };

            Assert.IsNull(MachineInvariants.RefusedRequestDidNothingElse(records, settings));
        }

        [Test]
        public void RAND_Refusal_ARefusalThatAlsoLeftAStateFails()
        {
            TransitionRecord[] records =
            {
                new TransitionRecord { Kind = TransitionKind.Left, State = pause },
                new TransitionRecord { Kind = TransitionKind.Refused, State = settings }
            };

            string problem = MachineInvariants.RefusedRequestDidNothingElse(records, settings);

            StringAssert.Contains("also made the machine do 'Left'", problem);
        }

        [Test]
        public void RAND_Refusal_AnAcceptedRequestWithManyRecordsIsFine()
        {
            TransitionRecord[] records =
            {
                new TransitionRecord { Kind = TransitionKind.Left, State = pause },
                new TransitionRecord { Kind = TransitionKind.Entered, State = play },
                new TransitionRecord { Kind = TransitionKind.Applied, State = play }
            };

            Assert.IsNull(MachineInvariants.RefusedRequestDidNothingElse(records, settings));
        }

        [Test]
        public void RAND_Refusal_AKeptRequestRefusedAfterAnAcceptedOneIsFine()
        {
            TransitionRecord[] records =
            {
                new TransitionRecord { Kind = TransitionKind.Left, State = pause },
                new TransitionRecord { Kind = TransitionKind.Entered, State = play },
                new TransitionRecord { Kind = TransitionKind.Refused, State = settings }
            };

            Assert.IsNull(MachineInvariants.RefusedRequestDidNothingElse(records, play));
        }

        [Test]
        public void RAND_Journal_StaysWithinItsSize()
        {
            TransitionJournal journal = new TransitionJournal(8);
            for (int i = 0; i < 20; i++)
            {
                journal.Add(new TransitionRecord { Time = i });
            }

            Assert.IsNull(MachineInvariants.JournalStaysWithinSize(journal, 8));
        }

        [Test]
        public void RAND_Journal_MoreRecordsThanItsSizeFails()
        {
            TransitionJournal journal = new TransitionJournal(8);
            for (int i = 0; i < 8; i++)
            {
                journal.Add(new TransitionRecord { Time = i });
            }

            string problem = MachineInvariants.JournalStaysWithinSize(journal, 5);

            StringAssert.Contains("holds 8 records", problem);
        }

        private static EffectWorld WorldAfter(GameEffects _effects)
        {
            RecordingEffectSink sink = new RecordingEffectSink();
            sink.Apply(_effects);
            EffectWorld world = new EffectWorld();
            world.Update(sink);
            return world;
        }

        private static TransitionRecord Refusal(StateSO[] _before, StateSO[] _after)
        {
            return new TransitionRecord { Kind = TransitionKind.Refused, StackBefore = _before, StackAfter = _after };
        }
    }
}
