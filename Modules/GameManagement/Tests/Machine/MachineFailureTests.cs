using System;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>Ticket 11b-A: a handler or an effect that throws, and a handler that asks again forever, must not break the machine (F02, F04, F05).</summary>
    public class MachineFailureTests
    {
        private MachineTestRig rig;
        private GameStateMachine machine;

        [SetUp]
        public void Build()
        {
            rig = new MachineTestRig();
            machine = rig.Machine;
            GameHud.ResetForNewPlaySession();
        }

        [TearDown]
        public void CleanUp()
        {
            GameCursorController.StopUsingMachineCursor();
            GameHud.ResetForNewPlaySession();
            rig.Dispose();
        }

        private string StackNames()
        {
            return string.Join(",", machine.Stack.Select(_state => _state.name));
        }

        [Test]
        public void F02_ThrowingChangedHandlerOnLeftStillClosesEveryStateAndAppliesTheNewTop()
        {
            machine.Changed += _record =>
            {
                if (_record.Kind == TransitionKind.Left)
                {
                    throw new InvalidOperationException("boom from a Left handler");
                }
            };
            machine.Request(rig.Play);
            machine.Request(rig.Pause);
            machine.Request(rig.Settings_);
            LogAssert.Expect(LogType.Error, new Regex("boom from a Left handler"));

            machine.Leave(rig.Pause);

            Assert.AreEqual("Play", StackNames());
            Assert.AreEqual(1f, rig.Sink.Last.TimeScale, "Effects follow the new top, Play.");
            LogAssert.Expect(LogType.Error, new Regex("boom from a Left handler"));
            machine.Request(rig.GameOver);
            Assert.AreEqual("GameOver", StackNames(), "The queue is not stuck: the next request runs at once.");
        }

        [Test]
        public void F02_ThrowingHandlerDoesNotBlockTheHandlersAfterIt()
        {
            int laterHandlerCalls = 0;
            machine.Changed += _record => throw new InvalidOperationException("boom from the first handler");
            machine.Changed += _record => laterHandlerCalls++;
            LogAssert.Expect(LogType.Error, new Regex("boom from the first handler"));

            machine.Request(rig.Play);

            Assert.Greater(laterHandlerCalls, 0);
            Assert.AreEqual("Play", StackNames());
        }

        [Test]
        public void F05_ThrowingEffectStepStillRunsTheStepsAfterIt()
        {
            ThrowingTimeScaleTarget time = new ThrowingTimeScaleTarget();
            UnityEffectSink sink = new UnityEffectSink(time, null);
            StateWithHud(rig.Play, false);
            GameStateMachine realMachine = new GameStateMachine(rig.Settings, rig.Clock, sink);
            LogAssert.Expect(LogType.Error, new Regex("effect"));

            realMachine.Request(rig.Play);

            Assert.IsFalse(GameHud.IsVisible, "The HUD step ran although the time step before it threw.");
        }

        [Test]
        public void F05_NextRequestWithTheSameEffectsSendsEveryEffectAgain()
        {
            CountingSink counting = new CountingSink(new UnityEffectSink(new FieldTimeScaleTarget(), null));
            StateWithHud(rig.Play, false);
            StateWithHud(rig.GameWin, false);
            rig.GameWin.Effects.TimeScale = rig.Play.Effects.TimeScale;
            GameStateMachine realMachine = new GameStateMachine(rig.Settings, rig.Clock, counting);
            GameHud.VisibilityChanged += ThrowOnce;
            LogAssert.Expect(LogType.Error, new Regex("effect"));

            realMachine.Request(rig.Play);
            realMachine.Request(rig.GameWin);

            Assert.AreEqual(2, counting.ApplyCalls, "The failed apply is sent again, even though the wanted effects did not change.");
            Assert.AreEqual(false, counting.LastEffects.HudVisible);
        }

        [Test]
        public void F05_MenusStillOpenAfterAnEffectStepThrew()
        {
            StateWithHud(rig.Play, false);
            GameStateMachine realMachine = new GameStateMachine(rig.Settings, rig.Clock, new UnityEffectSink(new FieldTimeScaleTarget(), null));
            int appliedCount = 0;
            realMachine.Applied += _state => appliedCount++;
            GameHud.VisibilityChanged += ThrowOnce;
            LogAssert.Expect(LogType.Error, new Regex("effect"));

            realMachine.Request(rig.Play);

            Assert.AreEqual(1, appliedCount, "Menus that wait for Applied must still open.");
        }

        [Test]
        public void F04_HandlerThatAnswersARefusalWithAnotherRequestEndsWithALoggedError()
        {
            machine.Changed += _record =>
            {
                if (_record.Kind == TransitionKind.Refused)
                {
                    machine.Request(_record.State, "refusal loop");
                }
            };
            machine.Request(rig.GameOver);
            LogAssert.Expect(LogType.Error, new Regex("step limit"));

            machine.Request(rig.Play);

            Assert.AreEqual("GameOver", StackNames());
            machine.Leave(rig.GameOver);
            Assert.AreEqual(string.Empty, StackNames(), "The queue was cleared, so the machine still answers.");
        }

        [Test]
        public void F04_EnterAndLeaveHandlersThatUndoEachOtherEndWithALoggedError()
        {
            machine.Changed += _record =>
            {
                if (_record.Kind == TransitionKind.Entered && _record.State == rig.Play)
                {
                    machine.Leave(rig.Play, "leave loop");
                }
                if (_record.Kind == TransitionKind.Left && _record.State == rig.Play)
                {
                    machine.Request(rig.Play, "enter loop");
                }
            };
            LogAssert.Expect(LogType.Error, new Regex("step limit"));

            machine.Request(rig.Play);

            Assert.Less(rig.Records.Count, 5000);
        }

        private void StateWithHud(StateSO _state, bool _isVisible)
        {
            _state.Effects.HudSource = StateEffectSource.Own;
            _state.Effects.HudVisible = _isVisible;
        }

        private void ThrowOnce(bool _isVisible)
        {
            GameHud.VisibilityChanged -= ThrowOnce;
            throw new InvalidOperationException("HUD subscriber threw");
        }

        private class ThrowingTimeScaleTarget : ITimeScaleTarget
        {
            public float TimeScale
            {
                get { return 1f; }
                set { throw new InvalidOperationException("time scale target threw"); }
            }
        }

        private class CountingSink : IGameEffectSink
        {
            private readonly IGameEffectSink inner;
            public int ApplyCalls;
            public GameEffects LastEffects;

            public CountingSink(IGameEffectSink _inner)
            {
                inner = _inner;
            }

            public void Apply(GameEffects _effects)
            {
                ApplyCalls++;
                LastEffects = _effects;
                inner.Apply(_effects);
            }
        }
    }
}
