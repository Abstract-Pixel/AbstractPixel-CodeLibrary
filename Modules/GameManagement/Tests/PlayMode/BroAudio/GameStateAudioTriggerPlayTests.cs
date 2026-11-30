using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AbstractPixel.GameManagement.PlayModeTests
{
    /// <summary>
    /// F12 in a real Play session: the real Game State Audio Trigger listens to a real state machine. The Lab has no BroAudio sound,
    /// so the trigger gets a fake loop in place of the BroAudio player. Everything between the machine and the loop is the real code.
    /// </summary>
    public class GameStateAudioTriggerPlayTests
    {
        private sealed class FakeLoop : ILoopHandle
        {
            public bool IsActive { get; private set; } = true;

            public int Stops { get; private set; }

            public void Stop()
            {
                IsActive = false;
                Stops++;
            }
        }

        private sealed class QuietSink : IGameEffectSink
        {
            public void Apply(GameEffects _effects)
            {
            }
        }

        private StateSO play;
        private StateSO pause;
        private StateSO settingsState;
        private GameStateCatalog catalog;
        private GameManagementSettings settings;
        private GameStateMachine machine;
        private GameObject host;
        private GameStateAudioTrigger trigger;
        private List<FakeLoop> pauseLoops;

        [SetUp]
        public void SetUp()
        {
            play = MakeState("Play");
            pause = MakeState("Pause");
            settingsState = MakeState("Settings");
            pause.Parents.Add(play);
            settingsState.Parents.Add(pause);
            catalog = ScriptableObject.CreateInstance<GameStateCatalog>();
            catalog.States.AddRange(new[] { settingsState, pause, play });
            settings = ScriptableObject.CreateInstance<GameManagementSettings>();
            settings.Catalog = catalog;
            machine = new GameStateMachine(settings, new RealtimeGameClock(), new QuietSink());
            GameStates.Use(machine);
            pauseLoops = new List<FakeLoop>();

            // Inactive while it is set up, so the first OnEnable already sees the fake.
            host = new GameObject("F12 trigger host");
            host.SetActive(false);
            trigger = host.AddComponent<GameStateAudioTrigger>();
            trigger.ActivationSoundsForTest = PlayActivationSounds;
        }

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(host);
            GameStates.ResetForNewPlaySession();
            Object.Destroy(settings);
            Object.Destroy(catalog);
            Object.Destroy(play);
            Object.Destroy(pause);
            Object.Destroy(settingsState);
        }

        private static StateSO MakeState(string _name)
        {
            StateSO state = ScriptableObject.CreateInstance<StateSO>();
            state.name = _name;
            return state;
        }

        private IEnumerable<ILoopHandle> PlayActivationSounds(StateSO _state)
        {
            List<ILoopHandle> started = new List<ILoopHandle>();
            if (_state == pause)
            {
                FakeLoop loop = new FakeLoop();
                pauseLoops.Add(loop);
                started.Add(loop);
            }
            return started;
        }

        [UnityTest]
        public IEnumerator F12_TheLoopOfPauseKeepsPlayingWhileSettingsIsOpenAndAfterBack()
        {
            host.SetActive(true);
            machine.Request(play);
            machine.Request(pause);
            yield return null;
            Assert.AreEqual(1, pauseLoops.Count, "Pause should start its loop once.");
            Assert.IsTrue(pauseLoops[0].IsActive);

            machine.Request(settingsState);
            yield return null;
            Assert.IsTrue(machine.IsActive(settingsState));
            Assert.IsTrue(pauseLoops[0].IsActive, "Opening Settings over Pause must not stop the loop of Pause.");

            machine.Leave(settingsState);
            yield return null;
            Assert.IsTrue(machine.IsActive(pause));
            Assert.IsTrue(pauseLoops[0].IsActive, "After Back the loop of Pause still plays.");
            Assert.AreEqual(0, pauseLoops[0].Stops, "The loop was never stopped on the way.");
            Assert.AreEqual(1, pauseLoops.Count, "No second copy of the loop was started.");
        }

        [UnityTest]
        public IEnumerator F12_TheLoopStopsWhenPauseItselfLeaves()
        {
            host.SetActive(true);
            machine.Request(play);
            machine.Request(pause);
            yield return null;

            machine.Leave(pause);
            yield return null;

            Assert.IsFalse(pauseLoops[0].IsActive, "Pause left, so its own loop must stop.");
        }

        [UnityTest]
        public IEnumerator F12_SwitchingTheTriggerOffStopsTheLoop()
        {
            host.SetActive(true);
            machine.Request(play);
            machine.Request(pause);
            yield return null;

            host.SetActive(false);
            yield return null;

            Assert.IsFalse(pauseLoops[0].IsActive, "OnDisable stops every loop the trigger started.");
        }
    }
}
