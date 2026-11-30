using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AbstractPixel.GameManagement.PlayModeTests
{
    /// <summary>
    /// F30 in a real Play session. Coroutines and scene events do not run in EditMode, so the ordering fix of the Scene Start Requester
    /// is checked here: after a scene change the driver leaves the states first, and only then does the requester ask for its state.
    /// </summary>
    public class SceneStartOrderingPlayTests
    {
        private sealed class QuietSink : IGameEffectSink
        {
            public void Apply(GameEffects _effects)
            {
            }
        }

        private StateSO play;
        private GameStateCatalog catalog;
        private GameManagementSettings settings;
        private GameObject host;
        private Scene extraScene;

        [SetUp]
        public void SetUp()
        {
            play = ScriptableObject.CreateInstance<StateSO>();
            play.name = "Play";
            play.DisableStateOnSceneChange = true;
            catalog = ScriptableObject.CreateInstance<GameStateCatalog>();
            catalog.States.Add(play);
            settings = ScriptableObject.CreateInstance<GameManagementSettings>();
            settings.Catalog = catalog;
        }

        [TearDown]
        public void TearDown()
        {
            GameStates.ResetForNewPlaySession();
            if (host != null)
            {
                Object.Destroy(host);
            }
            Object.Destroy(settings);
            Object.Destroy(catalog);
            Object.Destroy(play);
        }

        // Unity does not promise which scene-change handler runs first, so both orders are tried.
        [UnityTest]
        public IEnumerator F30_AfterASceneChangeTheStateIsLeftFirstAndThenRequestedAgain([Values(true, false)] bool _requesterListensFirst)
        {
            // A driver made earlier in the session would listen before the requester and hide the race. Remove it, so the requester
            // is made first and its scene-change handler runs before the new driver's. That is the order that used to drop the state:
            // ask first (already active), leave second.
            GameStates.ResetForNewPlaySession();
            foreach (GameStateDriver oldDriver in Resources.FindObjectsOfTypeAll<GameStateDriver>())
            {
                Object.DestroyImmediate(oldDriver.gameObject);
            }
            GameStateMachine machine = new GameStateMachine(settings, new RealtimeGameClock(), new QuietSink());
            if (_requesterListensFirst)
            {
                MakeRequester();
                GameStates.Use(machine);
            }
            else
            {
                GameStates.Use(machine);
                MakeRequester();
            }
            machine.Request(play);
            Assert.IsTrue(machine.IsActive(play), "Play is active before the scene change.");

            List<TransitionKind> afterTheChange = new List<TransitionKind>();
            machine.Changed += _record =>
            {
                if (_record.State == play && _record.Kind != TransitionKind.Applied)
                {
                    afterTheChange.Add(_record.Kind);
                }
            };

            extraScene = SceneManager.CreateScene("F30 extra scene");
            SceneManager.SetActiveScene(extraScene);
            CollectionAssert.DoesNotContain(afterTheChange, TransitionKind.Entered,
                "The requester asked in the same frame as the scene change. It must wait one frame, so the leave has surely run first.");
            yield return null;
            yield return null;

            Assert.IsTrue(machine.IsActive(play), "Play is active again after the scene change.");
            CollectionAssert.AreEqual(new[] { TransitionKind.Left, TransitionKind.Entered }, afterTheChange,
                "The scene change must leave Play first. If Entered came first, the leave dropped the state the requester had just asked for.");

            yield return SceneManager.UnloadSceneAsync(extraScene);
        }

        private void MakeRequester()
        {
            host = new GameObject("Scene start requester");
            SceneStartRequester requester = host.AddComponent<SceneStartRequester>();
            typeof(StateRequesterBase).GetField("state", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(requester, play);
            requester.FireOnEverySceneChange = true;
            Object.DontDestroyOnLoad(host);
        }
    }
}
