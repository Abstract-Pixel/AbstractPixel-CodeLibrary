using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using NUnit.Framework;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>
    /// Ticket 11b-D: seeded random sequences of Request, Leave, Back, SkipDelay, scene change and clock steps.
    /// After each step the five rules in <see cref="MachineInvariants"/> must hold. A failure prints its seed, so it replays.
    /// </summary>
    public class RandomMachineTests
    {
        private const int FixedSeed = 11042;
        private const int SequencesPerRun = 2000;
        private const int SequenceLength = 30;
        private const double SecondsAllowedPerRun = 10.0;

        private RandomCatalog catalog;
        private RandomSequenceRunner runner;

        public static IEnumerable<int> TwentySeeds()
        {
            return Enumerable.Range(1, 20).Select(_number => _number * 7919);
        }

        [SetUp]
        public void Build()
        {
            catalog = new RandomCatalog();
            runner = new RandomSequenceRunner(catalog);
        }

        [TearDown]
        public void CleanUp()
        {
            catalog.Dispose();
        }

        [Test]
        public void RAND_FixedSeed_2000SequencesOfLength30HoldAllFiveRules()
        {
            Stopwatch watch = Stopwatch.StartNew();

            int steps = runner.Run(FixedSeed, SequencesPerRun, SequenceLength);

            Assert.AreEqual(SequencesPerRun * SequenceLength, steps);
            Assert.Less(watch.Elapsed.TotalSeconds, SecondsAllowedPerRun, "The default run must stay under 10 seconds.");
        }

        [TestCaseSource(nameof(TwentySeeds))]
        public void RAND_TwentySeeds_HoldAllFiveRules(int _seed)
        {
            runner.Run(_seed, SequencesPerRun, SequenceLength);
        }

        /// <summary>Three seeds the checker picked after the builder's twenty, so the pass does not depend on one lucky set.</summary>
        [TestCase(31337)]
        [TestCase(90210)]
        [TestCase(424242)]
        public void RAND_CheckerSeeds_HoldAllFiveRules(int _seed)
        {
            runner.Run(_seed, SequencesPerRun, SequenceLength);
        }

        [Test]
        public void RAND_Generator_ReachesNestedSubStatesRefusalsAndDelays()
        {
            runner.Run(FixedSeed, SequencesPerRun, SequenceLength);

            Assert.GreaterOrEqual(runner.MaxStackDepth, 4, "Play > Pause > Settings > Confirm is the nested stack.");
            Assert.Greater(runner.RefusalCount, 1000, "Refusals are the test of rule (d), so the run must make many.");
            Assert.Greater(runner.StepsInDelay, 500, "Delays are what rule (c) waits for, so the run must hit many.");
        }

        [Test]
        public void RAND_Generator_UsesEveryKindOfStep()
        {
            RandomSequenceGenerator generator = new RandomSequenceGenerator(FixedSeed, catalog.States, catalog.Stranger);

            HashSet<RandomStepKind> kinds = new HashSet<RandomStepKind>();
            for (int i = 0; i < 500; i++)
            {
                kinds.Add(generator.Next().Kind);
            }

            Assert.AreEqual(System.Enum.GetValues(typeof(RandomStepKind)).Length, kinds.Count);
        }

        [Test]
        public void RAND_Generator_SameSeedGivesTheSameSteps()
        {
            string first = DescribeSteps(new RandomSequenceGenerator(77, catalog.States, catalog.Stranger), 60);
            string second = DescribeSteps(new RandomSequenceGenerator(77, catalog.States, catalog.Stranger), 60);
            string other = DescribeSteps(new RandomSequenceGenerator(78, catalog.States, catalog.Stranger), 60);

            Assert.AreEqual(first, second);
            Assert.AreNotEqual(first, other);
        }

        [Test]
        public void RAND_Failure_NamesTheSeedTheSequenceAndTheSteps()
        {
            runner.ExtraCheck = _machine => "pretend problem";

            AssertionException failure = Assert.Throws<AssertionException>(() => runner.Run(4242, 5, SequenceLength));

            StringAssert.Contains("Seed 4242, sequence 0, after step 1", failure.Message);
            StringAssert.Contains("pretend problem", failure.Message);
            StringAssert.Contains("RunSequence(4242, 0, length)", failure.Message);
            StringAssert.Contains("Steps: ", failure.Message);
        }

        [Test]
        public void RAND_Failure_ReplaysTheSameStepsFromTheSeed()
        {
            int stepsSeen = 0;
            string firstTrace = null;
            runner.ExtraCheck = _machine => stepsSeen++ == 6 ? "stop here" : null;
            AssertionException first = Assert.Throws<AssertionException>(() => runner.RunSequence(9, 3, SequenceLength));
            firstTrace = first.Message;

            stepsSeen = 0;
            AssertionException replay = Assert.Throws<AssertionException>(() => runner.RunSequence(9, 3, SequenceLength));

            Assert.AreEqual(firstTrace, replay.Message);
        }

        private static string DescribeSteps(RandomSequenceGenerator _generator, int _count)
        {
            List<string> steps = new List<string>();
            for (int i = 0; i < _count; i++)
            {
                steps.Add(_generator.Next().ToString());
            }
            return string.Join(";", steps);
        }
    }
}
