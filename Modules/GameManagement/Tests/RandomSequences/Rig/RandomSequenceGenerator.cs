using System;
using System.Collections.Generic;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>Picks random steps from a seed. The same seed always gives the same steps, so a failure replays.</summary>
    public class RandomSequenceGenerator
    {
        private readonly Random random;
        private readonly IReadOnlyList<StateSO> states;
        private readonly StateSO stranger;

        /// <param name="_seed">Fixes every choice.</param>
        /// <param name="_states">The catalog's states: requests and leaves pick from these.</param>
        /// <param name="_stranger">A state that is not in the catalog, now and then asked for to cause refusals.</param>
        public RandomSequenceGenerator(int _seed, IReadOnlyList<StateSO> _states, StateSO _stranger)
        {
            random = new Random(_seed);
            states = _states;
            stranger = _stranger;
        }

        /// <summary>Mixes the run's seed with a sequence number into one seed, so any single sequence replays alone.</summary>
        public static int SequenceSeed(int _runSeed, int _sequenceIndex)
        {
            unchecked
            {
                return (_runSeed * 1000003) ^ (_sequenceIndex * 7919 + 17);
            }
        }

        public RandomStep Next()
        {
            int roll = random.Next(100);
            if (roll < 45)
            {
                return new RandomStep { Kind = RandomStepKind.Request, State = PickRequestedState() };
            }
            if (roll < 60)
            {
                return new RandomStep { Kind = RandomStepKind.Leave, State = PickState() };
            }
            if (roll < 70)
            {
                return new RandomStep { Kind = RandomStepKind.Back };
            }
            if (roll < 78)
            {
                return new RandomStep { Kind = RandomStepKind.SkipDelay };
            }
            if (roll < 84)
            {
                return new RandomStep { Kind = RandomStepKind.SceneChange };
            }
            return new RandomStep { Kind = RandomStepKind.AdvanceClock, Seconds = random.NextDouble() * 0.6 };
        }

        private StateSO PickRequestedState()
        {
            int roll = random.Next(100);
            if (roll < 2)
            {
                return null;
            }
            if (roll < 5)
            {
                return stranger;
            }
            return PickState();
        }

        private StateSO PickState()
        {
            return states[random.Next(states.Count)];
        }
    }
}
