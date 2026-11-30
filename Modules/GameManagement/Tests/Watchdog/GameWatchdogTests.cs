using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>The Unity-facing watchdog with a fake world: what it reads, what it logs, and that it never writes.</summary>
    public class GameWatchdogTests
    {
        private MachineTestRig rig;
        private FakeWatchdogWorld world;
        private GameWatchdog watchdog;

        [SetUp]
        public void SetUp()
        {
            rig = new MachineTestRig();
            world = new FakeWatchdogWorld();
            watchdog = new GameWatchdog(rig.Machine, rig.Settings, world);
            watchdog.Start();
        }

        [TearDown]
        public void TearDown()
        {
            watchdog.Stop();
            rig.Dispose();
        }

        private void RunFor(float _seconds)
        {
            float end = world.Now + _seconds;
            while (world.Now < end)
            {
                world.Now += 0.5f;
                watchdog.Step();
            }
        }

        [Test]
        public void TimeStuckAtZeroWhilePlayIsOnTopWarnsOnceNamingTheState()
        {
            rig.Machine.Request(rig.Play);
            world.TimeScale = 0f;

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"\[Game management\].*'Play'.*time scale is 0 but the state wants 1"));
            RunFor(10f);
        }

        [Test]
        public void F20_AMatchingGameBuildsNoTextInSixHundredSteps()
        {
            rig.Play.Effects.CursorSource = StateEffectSource.Own;
            rig.Play.Effects.Cursor = GameCursorMode.LockedHidden;
            rig.Play.Effects.HudSource = StateEffectSource.Own;
            rig.Play.Effects.HudVisible = true;
            rig.Machine.Request(rig.Play);
            world.IsCursorVisible = false;
            world.IsCursorLocked = true;
            world.IsHudVisible = true;

            for (int step = 0; step < 600; step++)
            {
                world.Now += 0.5f;
                watchdog.Step();
            }

            Assert.AreEqual(0, watchdog.TextBuildCount);
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void F20_AMismatchBuildsTheTextOncePerEpisode()
        {
            rig.Play.Effects.CursorSource = StateEffectSource.Own;
            rig.Play.Effects.Cursor = GameCursorMode.LockedHidden;
            rig.Machine.Request(rig.Play);
            world.IsCursorVisible = true;
            world.IsCursorLocked = false;

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"cursor is visible and free"));
            RunFor(60f);

            Assert.AreEqual(1, watchdog.TextBuildCount);
        }

        [Test]
        public void ACursorShownWhilePlayHidesItWarns()
        {
            rig.Play.Effects.CursorSource = StateEffectSource.Own;
            rig.Play.Effects.Cursor = GameCursorMode.LockedHidden;
            rig.Machine.Request(rig.Play);
            world.IsCursorVisible = true;
            world.IsCursorLocked = false;

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"cursor is visible and free but the state wants hidden and locked"));
            RunFor(10f);
        }

        [Test]
        public void AMapRuleBrokenWhilePauseIsOnTopWarnsNamingTheStateTheMapAndTheRule()
        {
            InputActionAsset asset = ScriptableObject.CreateInstance<InputActionAsset>();
            InputActionMap ui = asset.AddActionMap("UI");
            ui.AddAction("Click");
            InputActionMap player = asset.AddActionMap("Player");
            player.AddAction("Move");
            rig.Settings.InputSource = InputSourceKind.ChosenAsset;
            rig.Settings.InputActions = asset;
            rig.Pause.Effects.InputSource = StateEffectSource.Own;
            rig.Pause.Effects.UseInputMapRules = true;
            rig.Pause.Effects.InputMapRules.Add(new InputMapRule(ui.id.ToString(), "UI", InputMapSwitch.On));
            rig.Pause.Effects.InputMapRules.Add(new InputMapRule(player.id.ToString(), "Player", InputMapSwitch.Off));
            watchdog.Start();
            rig.Machine.Request(rig.Play);
            rig.Machine.Request(rig.Pause);
            world.MapRuleBreaks = "UI is off, Player is on";

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"'Pause'.*input maps is UI is off, Player is on but the state wants Pause: UI on, Player off"));
            RunFor(10f);

            Object.DestroyImmediate(asset);
        }

        [Test]
        public void MapRulesThatAreKeptNeverWarn()
        {
            InputActionAsset asset = ScriptableObject.CreateInstance<InputActionAsset>();
            InputActionMap ui = asset.AddActionMap("UI");
            ui.AddAction("Click");
            rig.Settings.InputSource = InputSourceKind.ChosenAsset;
            rig.Settings.InputActions = asset;
            rig.Pause.Effects.InputSource = StateEffectSource.Own;
            rig.Pause.Effects.UseInputMapRules = true;
            rig.Pause.Effects.InputMapRules.Add(new InputMapRule(ui.id.ToString(), "UI", InputMapSwitch.On));
            watchdog.Start();
            rig.Machine.Request(rig.Play);
            rig.Machine.Request(rig.Pause);
            world.MapRuleBreaks = null;
            world.TimeScale = 0f;

            RunFor(10f);

            LogAssert.NoUnexpectedReceived();
            Object.DestroyImmediate(asset);
        }

        [Test]
        public void ACursorEffectTheStateLeavesAsKeepNeverWarns()
        {
            rig.Machine.Request(rig.Play);
            world.IsCursorVisible = true;
            world.IsCursorLocked = false;

            RunFor(10f);

            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void NoStateWithTimeAtZeroWarnsRuleB()
        {
            world.TimeScale = 0f;

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"Time looks stuck"));
            RunFor(10f);
        }

        [TestCase(NoStateTimeScale.KeepLast)]
        [TestCase(NoStateTimeScale.SetToOne)]
        public void NoStateAndTimeStillAtZeroWarnsForBothNoStateSettings(NoStateTimeScale _setting)
        {
            rig.Settings.NoStateTimeScale = _setting;
            watchdog.Start();
            world.TimeScale = 0f;

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"Time looks stuck"));
            RunFor(10f);
        }

        [Test]
        public void AnEaseASceneChangeAndADelayAreSilent()
        {
            rig.Machine.Request(rig.Play);
            world.TimeScale = 0f;

            world.IsEasing = true;
            RunFor(10f);
            world.IsEasing = false;
            world.IsSceneChanging = true;
            RunFor(10f);
            world.IsSceneChanging = false;
            rig.GameOver.StateExecutionDelay = 100f;
            rig.Machine.Request(rig.GameOver);
            RunFor(10f);

            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void ASceneEventRestartsTheGraceTimer()
        {
            rig.Machine.Request(rig.Play);
            world.TimeScale = 0f;
            RunFor(2.5f);
            world.RaiseSceneEvent();

            RunFor(3f);

            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void TheSettingOffSilencesTheWatchdog()
        {
            rig.Settings.WarnWhenEffectsDiffer = false;
            rig.Machine.Request(rig.Play);
            world.TimeScale = 0f;

            RunFor(20f);

            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void ANewSettingsAssetWarnsByDefault()
        {
            Assert.IsTrue(ScriptableObject.CreateInstance<GameManagementSettings>().WarnWhenEffectsDiffer);
        }

        [Test]
        public void TheWatchdogNeverCallsTheSinkOrAddsMachineSteps()
        {
            rig.Machine.Request(rig.Play);
            int appliedBefore = rig.Sink.Applied.Count;
            int journalBefore = rig.Machine.Journal.Version;
            world.TimeScale = 0f;

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"time scale"));
            RunFor(10f);

            Assert.AreEqual(appliedBefore, rig.Sink.Applied.Count, "sink calls");
            Assert.AreEqual(journalBefore, rig.Machine.Journal.Version, "machine steps");
        }
    }
}
