using System;
using System.Collections.Generic;
using System.Linq;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>Everything one random sequence needs: its machine, clock, sink, generator and what the Changed handler saw.</summary>
    public class SequenceState
    {
        private readonly GameManagementSettings settings;
        private readonly FakeGameClock clock = new FakeGameClock();
        private readonly RecordingEffectSink sink = new RecordingEffectSink();
        private readonly EffectWorld world = new EffectWorld();
        private readonly GameStateMachine machine;
        private readonly List<string> handlerProblems = new List<string>();
        private StateSO[] stackAtLastRecord = new StateSO[0];
        private int sinkCallsAtLastRecord;
        private readonly List<TransitionRecord> recordsOfStep = new List<TransitionRecord>();

        public readonly int Seed;
        public readonly int SequenceIndex;
        public readonly RandomSequenceGenerator Generator;
        public readonly List<string> Trace = new List<string>();

        public int RefusalCount { get; private set; }

        public GameStateMachine Machine
        {
            get { return machine; }
        }

        public SequenceState(RandomCatalog _catalog, int _seed, int _sequenceIndex)
        {
            Seed = _seed;
            SequenceIndex = _sequenceIndex;
            settings = _catalog.Settings;
            Generator = new RandomSequenceGenerator(RandomSequenceGenerator.SequenceSeed(_seed, _sequenceIndex), _catalog.States, _catalog.Stranger);
            machine = new GameStateMachine(_catalog.Settings, clock, sink);
            machine.Changed += CheckRecord;
        }

        public void Fire(RandomStep _step)
        {
            recordsOfStep.Clear();
            FireStep(_step);
            if (_step.Kind == RandomStepKind.Request)
            {
                string problem = MachineInvariants.RefusedRequestDidNothingElse(recordsOfStep, _step.State);
                if (problem != null)
                {
                    handlerProblems.Add(problem);
                }
            }
        }

        private void FireStep(RandomStep _step)
        {
            switch (_step.Kind)
            {
                case RandomStepKind.Request:
                    machine.Request(_step.State, "random");
                    break;
                case RandomStepKind.Leave:
                    machine.Leave(_step.State, "random");
                    break;
                case RandomStepKind.Back:
                    machine.Leave(machine.Top, "random back");
                    break;
                case RandomStepKind.SkipDelay:
                    machine.SkipDelay();
                    break;
                case RandomStepKind.SceneChange:
                    machine.LeaveOnSceneChange();
                    break;
                case RandomStepKind.AdvanceClock:
                    clock.Advance(_step.Seconds);
                    machine.Tick();
                    break;
            }
        }

        /// <summary>Ends any waiting delay, the way the clock would after enough time.</summary>
        public void FinishDelay()
        {
            machine.SkipDelay();
        }

        /// <summary>Checks (b), (d), (e) after any step, and (c) when no delay is waiting. Returns the first problem or null.</summary>
        public string CheckAfterStep(Func<GameStateMachine, string> _extraCheck)
        {
            if (handlerProblems.Count > 0)
            {
                return handlerProblems[0];
            }
            string problem = MachineInvariants.SubStatesSitOnParents(machine.Stack)
                ?? MachineInvariants.JournalStaysWithinSize(machine.Journal, Math.Max(8, settings.JournalSize));
            if (problem == null && !machine.IsInDelay)
            {
                problem = CheckEffects();
            }
            if (problem == null && _extraCheck != null)
            {
                problem = _extraCheck(machine);
            }
            return problem;
        }

        public string CheckEffects()
        {
            world.Update(sink);
            return MachineInvariants.AppliedEffectsMatchStack(machine.Stack, settings.NoStateTimeScale, world, machine.AppliedEffects);
        }

        /// <summary>(a) Leave calls must get out: to a state whose time scale is not 0, or to no state at all.</summary>
        public string CheckSoftLock(int _maxLeaves)
        {
            for (int leaves = 0; leaves <= _maxLeaves; leaves++)
            {
                world.Update(sink);
                if (machine.Top == null || world.TimeScale != 0f)
                {
                    return null;
                }
                machine.Leave(machine.Top, "soft-lock check");
            }
            return $"Soft-lock: after {_maxLeaves} Leave calls the machine still has time stopped. Stack: {MachineInvariants.Describe(machine.Stack)}.";
        }

        private void CheckRecord(TransitionRecord _record)
        {
            recordsOfStep.Add(_record);
            world.Update(sink);
            if (_record.Kind == TransitionKind.Refused)
            {
                RefusalCount++;
                string problem = MachineInvariants.RefusalChangedNothing(_record, machine.Stack, stackAtLastRecord, sink.Applied.Count, sinkCallsAtLastRecord);
                if (problem != null)
                {
                    handlerProblems.Add(problem);
                }
            }
            stackAtLastRecord = machine.Stack.ToArray();
            sinkCallsAtLastRecord = sink.Applied.Count;
        }
    }
}
