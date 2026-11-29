using NUnit.Framework;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>The watchdog's rules in plain C#: values in, a warning or nothing out. No Play mode.</summary>
    public class WatchdogRuleTests
    {
        private WatchdogRule rule;

        [SetUp]
        public void SetUp()
        {
            rule = new WatchdogRule();
        }

        private static WatchdogFrame PlayFrame(float _now, float _observedTime, float _wantedTime)
        {
            return new WatchdogFrame
            {
                Now = _now,
                HasTopState = true,
                ObservedTimeScale = _observedTime,
                WantedTimeScale = _wantedTime,
            };
        }

        private static WatchdogFrame NoStateFrame(float _now, float _observedTime, float? _wantedTime)
        {
            return new WatchdogFrame
            {
                Now = _now,
                HasTopState = false,
                ObservedTimeScale = _observedTime,
                WantedTimeScale = _wantedTime,
            };
        }

        private static WatchdogReading Differs(string _observed, string _wanted)
        {
            return new WatchdogReading { IsWatched = true, Matches = false, Observed = _observed, Wanted = _wanted };
        }

        // Feeds the same frame every 0.5 s from the start time to the end time and returns every warning raised.
        private System.Collections.Generic.List<WatchdogWarning> Run(WatchdogFrame _frame, float _from, float _to)
        {
            System.Collections.Generic.List<WatchdogWarning> warnings = new System.Collections.Generic.List<WatchdogWarning>();
            for (float now = _from; now <= _to; now += 0.5f)
            {
                _frame.Now = now;
                WatchdogWarning? warning = rule.Evaluate(_frame);
                if (warning.HasValue)
                {
                    warnings.Add(warning.Value);
                }
            }
            return warnings;
        }

        [Test]
        public void RuleATimeDiffersWarnsAfterTheGracePeriod()
        {
            System.Collections.Generic.List<WatchdogWarning> warnings = Run(PlayFrame(0f, 0f, 1f), 0f, 4f);

            Assert.AreEqual(1, warnings.Count);
            Assert.AreEqual(WatchdogRuleKind.EffectsDiffer, warnings[0].Rule);
            StringAssert.Contains("time scale", warnings[0].Differences[0]);
        }

        [Test]
        public void RuleACursorHudAndMapsAreEachWatched()
        {
            WatchdogFrame cursor = PlayFrame(0f, 1f, 1f);
            cursor.Cursor = Differs("visible", "hidden");
            WatchdogFrame hud = PlayFrame(0f, 1f, 1f);
            hud.Hud = Differs("shown", "hidden");
            WatchdogFrame maps = PlayFrame(0f, 1f, 1f);
            maps.Maps = Differs("UI off", "UI on");

            Assert.AreEqual(1, Run(cursor, 0f, 4f).Count, "cursor");
            rule = new WatchdogRule();
            Assert.AreEqual(1, Run(hud, 0f, 4f).Count, "hud");
            rule = new WatchdogRule();
            Assert.AreEqual(1, Run(maps, 0f, 4f).Count, "maps");
        }

        [Test]
        public void AUnwatchedEffectNeverWarns()
        {
            WatchdogFrame frame = PlayFrame(0f, 0f, 0f);
            frame.WantedTimeScale = null;
            frame.Cursor = new WatchdogReading { IsWatched = false, Matches = false };

            Assert.AreEqual(0, Run(frame, 0f, 10f).Count);
        }

        [Test]
        public void SilentJustBeforeAndWarnsJustAfterTheGraceEdge()
        {
            WatchdogFrame frame = PlayFrame(0f, 0f, 1f);
            Assert.IsNull(rule.Evaluate(frame));

            frame.Now = 3.0f;
            Assert.IsNull(rule.Evaluate(frame), "exactly the grace period is not yet longer than it");

            frame.Now = 3.01f;
            Assert.IsNotNull(rule.Evaluate(frame));
        }

        [Test]
        public void TimeCountsAsEqualWithinOneHundredth()
        {
            Assert.AreEqual(0, Run(PlayFrame(0f, 0.0099f, 0f), 0f, 6f).Count);
            rule = new WatchdogRule();
            Assert.AreEqual(1, Run(PlayFrame(0f, 0.0101f, 0f), 0f, 6f).Count);
        }

        [Test]
        public void SilentWhileAnEaseOrADelayOrASceneChangeRuns()
        {
            WatchdogFrame frame = PlayFrame(0f, 0f, 1f);
            frame.IsSettling = true;

            Assert.AreEqual(0, Run(frame, 0f, 20f).Count);
        }

        [Test]
        public void TheGraceTimerStartsOverWhenTheSettlingEnds()
        {
            WatchdogFrame settling = PlayFrame(0f, 0f, 1f);
            settling.IsSettling = true;
            Run(settling, 0f, 10f);

            WatchdogFrame after = PlayFrame(0f, 0f, 1f);

            Assert.AreEqual(0, Run(after, 10.5f, 12.5f).Count, "less than the grace period since the ease ended");
            Assert.AreEqual(1, Run(after, 13f, 15f).Count);
        }

        [Test]
        public void AMachineEventRestartsTheGraceTimer()
        {
            WatchdogFrame frame = PlayFrame(0f, 0f, 1f);
            Run(frame, 0f, 2.5f);
            rule.NoteEvent();

            Assert.AreEqual(0, Run(frame, 3f, 5.5f).Count);
            Assert.AreEqual(1, Run(frame, 6f, 7f).Count);
        }

        [Test]
        public void OneWarningPerEpisodeAndAgainOnlyAfterAMatch()
        {
            WatchdogFrame bad = PlayFrame(0f, 0f, 1f);
            WatchdogFrame good = PlayFrame(0f, 1f, 1f);

            Assert.AreEqual(1, Run(bad, 0f, 30f).Count, "one episode, one warning");
            Run(good, 31f, 32f);
            Assert.AreEqual(1, Run(bad, 33f, 40f).Count, "a new episode after a match");
        }

        [Test]
        public void SettlingDoesNotRearmAnEpisode()
        {
            WatchdogFrame bad = PlayFrame(0f, 0f, 1f);
            WatchdogFrame settling = PlayFrame(0f, 0f, 1f);
            settling.IsSettling = true;

            Run(bad, 0f, 10f);
            Run(settling, 10.5f, 12f);

            Assert.AreEqual(0, Run(bad, 12.5f, 30f).Count);
        }

        [Test]
        public void RuleBTimeStuckAtZeroWithNoStateWarns()
        {
            System.Collections.Generic.List<WatchdogWarning> warnings = Run(NoStateFrame(0f, 0f, null), 0f, 4f);

            Assert.AreEqual(1, warnings.Count);
            Assert.AreEqual(WatchdogRuleKind.StuckAtZero, warnings[0].Rule);
        }

        [Test]
        public void RuleBWithTheSetToOneSettingStillWarnsWhenTimeIsZero()
        {
            Assert.AreEqual(1, Run(NoStateFrame(0f, 0f, 1f), 0f, 4f).Count);
        }

        [Test]
        public void RuleBIsSilentWhenTimeRunsOrWhenASceneChangeIsOpen()
        {
            Assert.AreEqual(0, Run(NoStateFrame(0f, 1f, null), 0f, 10f).Count, "time runs");
            rule = new WatchdogRule();
            WatchdogFrame scene = NoStateFrame(0f, 0f, null);
            scene.IsSettling = true;
            Assert.AreEqual(0, Run(scene, 0f, 10f).Count, "scene change");
        }

        [Test]
        public void RuleBDoesNotCheckCursorHudOrMaps()
        {
            WatchdogFrame frame = NoStateFrame(0f, 1f, null);
            frame.Cursor = Differs("visible", "hidden");

            Assert.AreEqual(0, Run(frame, 0f, 10f).Count);
        }

        [Test]
        public void TheMessageSaysWhatWhereAndHowToFix()
        {
            WatchdogWarning warning = Run(PlayFrame(0f, 0f, 1f), 0f, 4f)[0];

            string message = WatchdogMessage.Build(warning, "Play", 3f);

            StringAssert.StartsWith("[Game management]", message);
            StringAssert.Contains("Play", message);
            StringAssert.Contains("time scale", message);
            StringAssert.Contains("script", message);
        }
    }
}
