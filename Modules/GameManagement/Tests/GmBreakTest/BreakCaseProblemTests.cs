using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>Ticket 13 stage 1 (break on purpose): setup mistakes the state inspector's Problems section must name.</summary>
    public class BreakCaseProblemTests
    {
        private StateSO state;
        private InputActionAsset asset;

        [SetUp]
        public void SetUp()
        {
            state = ScriptableObject.CreateInstance<StateSO>();
            state.name = "Pause";
            asset = ScriptableObject.CreateInstance<InputActionAsset>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(state);
            Object.DestroyImmediate(asset);
        }

        [Test]
        public void Case7_RulesWithNoProjectAssetGiveARowWithAFixHint()
        {
            state.Effects.InputMapRules.Add(new InputMapRule { MapName = "Player", Switch = InputMapSwitch.On });

            StateProblem problem = StateInputProblems.FindNoAsset(state, null);

            Assert.IsNotNull(problem);
            Assert.AreEqual(StateProblemKind.NoInputAsset, problem.Kind);
            StringAssert.Contains("Pause has input map rules, but no input asset", problem.Message);
            StringAssert.Contains("Setup", problem.Message);
            StringAssert.Contains("Own", problem.Message);
        }

        [Test]
        public void Case7_OwnChoiceWithNoAssetGivesTheRowToo()
        {
            state.Effects.InputMapRules.Add(new InputMapRule { MapName = "Player", Switch = InputMapSwitch.On });
            state.Effects.InputAssetChoice = InputAssetChoice.Own;

            Assert.IsNotNull(StateInputProblems.FindNoAsset(state, asset), "the project asset does not help a state that wants its own");
        }

        [Test]
        public void Case7_OwnChoiceTellsTheDeveloperToDragAnAssetNotToChooseOwn()
        {
            state.Effects.InputMapRules.Add(new InputMapRule { MapName = "Player", Switch = InputMapSwitch.On });
            state.Effects.InputAssetChoice = InputAssetChoice.Own;

            StateProblem problem = StateInputProblems.FindNoAsset(state, asset);

            StringAssert.Contains("Drag an input asset into this state's Own input asset field", problem.Message);
            StringAssert.DoesNotContain("set this state's input asset to Own", problem.Message);
        }

        [Test]
        public void Case7_AnAssetOrNoRulesGivesNoRow()
        {
            Assert.IsNull(StateInputProblems.FindNoAsset(state, null), "no rules, nothing to find");
            state.Effects.InputMapRules.Add(new InputMapRule { MapName = "Player", Switch = InputMapSwitch.On });
            Assert.IsNull(StateInputProblems.FindNoAsset(state, asset));
            state.Effects.InputAssetChoice = InputAssetChoice.Own;
            state.Effects.OwnInputAsset = asset;
            Assert.IsNull(StateInputProblems.FindNoAsset(state, null));
        }

        [Test]
        public void Case9_AStateThatStopsTimeWithNoKeyToLeaveGetsAWarningRow()
        {
            state.Effects.TimeScaleSource = StateEffectSource.Own;
            state.Effects.TimeScale = 0f;

            StateProblem problem = StateTimeProblems.FindStuckTime(state);

            Assert.IsNotNull(problem);
            Assert.AreEqual(StateProblemKind.TimeStopsForever, problem.Kind);
            Assert.IsFalse(problem.IsError, "a menu button can still leave it");
            StringAssert.Contains("Pause stops time", problem.Message);
            StringAssert.Contains("Leave action", problem.Message);
            GameStateCatalog catalog = ScriptableObject.CreateInstance<GameStateCatalog>();
            catalog.States.Add(state);
            Assert.IsTrue(StateListValidator.FindForState(catalog, state).Exists(_p => _p.Kind == StateProblemKind.TimeStopsForever));
            Object.DestroyImmediate(catalog);
        }

        [Test]
        public void Case9_ALeaveKeyOrRunningTimeGivesNoRow()
        {
            Assert.IsNull(StateTimeProblems.FindStuckTime(state), "time scale follows the parent");
            state.Effects.TimeScaleSource = StateEffectSource.Own;
            state.Effects.TimeScale = 0f;
            InputActionReference leave = ScriptableObject.CreateInstance<InputActionReference>();
            state.LeaveActions.Add(leave);
            Assert.IsNull(StateTimeProblems.FindStuckTime(state));
            state.LeaveActions.Clear();
            state.Effects.TimeScale = 1f;
            Assert.IsNull(StateTimeProblems.FindStuckTime(state));
            Object.DestroyImmediate(leave);
        }

        [Test]
        public void Case10_AMenuWithNoContentNamesTheFieldToFill()
        {
            StringAssert.Contains("'Pause Menu' has no content", RefusalText.MenuHasNoContent("Pause Menu"));
            StringAssert.Contains("Content field", RefusalText.MenuHasNoContent("Pause Menu"));
            GameObject menu = new GameObject("Pause Menu");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"State Menu on 'Pause Menu' has no content"));

            menu.AddComponent<StateMenuReactor>();
            // EditMode does not call Awake on AddComponent; run it the way Unity would.
            typeof(StateMenuReactor).GetMethod("Awake", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .Invoke(menu.GetComponent<StateMenuReactor>(), null);

            Object.DestroyImmediate(menu);
        }
    }
}
