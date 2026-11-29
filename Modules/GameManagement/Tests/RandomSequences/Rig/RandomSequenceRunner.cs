using System;
using NUnit.Framework;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>Runs seeded random sequences against a fresh machine each and checks the five invariants after every step.</summary>
    /// <remarks>
    /// - A failure throws with the seed, the sequence number and the steps so far, so it replays with <see cref="RunSequence"/>.
    /// - After each step: (b) sub-states sit on parents, (d) refusals changed nothing, (e) the journal stays within its size,
    ///   and (c) the applied effects match the stack whenever no delay is waiting.
    /// - At the end of a sequence the delay is skipped, (c) is checked once more, and (a) Leave calls must reach a state that does not stop time, or no state.
    /// </remarks>
    public class RandomSequenceRunner
    {
        private const int MaxLeavesToEscape = 30;

        private readonly RandomCatalog catalog;

        /// <summary>Optional: runs after every step and returns a problem sentence or null. Lets a test prove that a failure names its seed.</summary>
        public Func<GameStateMachine, string> ExtraCheck;

        /// <summary>The deepest stack seen so far, over every sequence run. Shows that the generator reaches nested sub-states.</summary>
        public int MaxStackDepth { get; private set; }

        /// <summary>How many requests the machine refused, over every sequence run.</summary>
        public int RefusalCount { get; private set; }

        /// <summary>How many steps ended while a state waited for its delay.</summary>
        public int StepsInDelay { get; private set; }

        public RandomSequenceRunner(RandomCatalog _catalog)
        {
            catalog = _catalog;
        }

        /// <summary>Runs the sequences 0 to count - 1 of one seed. Returns how many steps it ran.</summary>
        public int Run(int _seed, int _sequenceCount, int _sequenceLength)
        {
            for (int index = 0; index < _sequenceCount; index++)
            {
                RunSequence(_seed, index, _sequenceLength);
            }
            return _sequenceCount * _sequenceLength;
        }

        /// <summary>Runs one sequence alone. Use it to replay the sequence a failure message names.</summary>
        public void RunSequence(int _seed, int _sequenceIndex, int _sequenceLength)
        {
            SequenceState state = new SequenceState(catalog, _seed, _sequenceIndex);
            for (int i = 0; i < _sequenceLength; i++)
            {
                RandomStep step = state.Generator.Next();
                state.Trace.Add(step.ToString());
                state.Fire(step);
                FailIfBroken(state, state.CheckAfterStep(ExtraCheck), i);
                MaxStackDepth = Math.Max(MaxStackDepth, state.Machine.Stack.Count);
                StepsInDelay += state.Machine.IsInDelay ? 1 : 0;
            }
            RefusalCount += state.RefusalCount;
            state.FinishDelay();
            FailIfBroken(state, state.CheckEffects(), _sequenceLength);
            FailIfBroken(state, state.CheckSoftLock(MaxLeavesToEscape), _sequenceLength);
        }

        private static void FailIfBroken(SequenceState _state, string _problem, int _stepIndex)
        {
            if (_problem == null)
            {
                return;
            }
            string steps = string.Join(" then ", _state.Trace);
            string message = $"Random sequence broke an invariant. Seed {_state.Seed}, sequence {_state.SequenceIndex}, after step {_stepIndex + 1}. "
                + $"Replay with RunSequence({_state.Seed}, {_state.SequenceIndex}, length). Problem: {_problem} Steps: {steps}.";
            throw new AssertionException(message);
        }
    }
}
