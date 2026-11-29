using System.Collections.Generic;
using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>F06: a state with an unusable input action gets a Problems row that names the state and the slot.</summary>
    public class StateInputProblemTests
    {
        private InputActionAsset asset;
        private InputActionReference goodReference;
        private InputActionReference deletedReference;
        private GameStateCatalog catalog;
        private StateSO play;

        [SetUp]
        public void SetUp()
        {
            asset = ScriptableObject.CreateInstance<InputActionAsset>();
            asset.AddActionMap("Driving").AddAction("Steer");
            goodReference = InputActionReference.Create(asset.FindAction("Driving/Steer"));
            deletedReference = ScriptableObject.CreateInstance<InputActionReference>();
            catalog = ScriptableObject.CreateInstance<GameStateCatalog>();
            play = ScriptableObject.CreateInstance<StateSO>();
            play.name = "Play";
            play.Effects = new StateEffectSettings { InputSource = StateEffectSource.Own };
            catalog.States.Add(play);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(goodReference);
            Object.DestroyImmediate(deletedReference);
            Object.DestroyImmediate(catalog);
            Object.DestroyImmediate(play);
            Object.DestroyImmediate(asset);
        }

        [Test]
        public void F06_AGoodActionAndADeletedOneGiveAWarningThatNamesTheStateAndSlot()
        {
            play.Effects.InputMaps.Add(goodReference);
            play.Effects.InputMaps.Add(deletedReference);

            List<StateProblem> problems = StateListValidator.Find(catalog);

            Assert.AreEqual(1, problems.Count);
            Assert.AreEqual(StateProblemKind.BrokenInputAction, problems[0].Kind);
            Assert.AreSame(play, problems[0].State);
            Assert.AreEqual(1, problems[0].Slot, "the deleted action sits in the second slot (index 1)");
            StringAssert.Contains("Play", problems[0].Message);
            StringAssert.Contains("slot 2", problems[0].Message);
            Assert.IsFalse(problems[0].IsError, "the good map still works");
        }

        [Test]
        public void F06_OnlyDeletedActionsAreAnError()
        {
            play.Effects.InputMaps.Add(deletedReference);

            List<StateProblem> problems = StateListValidator.Find(catalog);

            Assert.AreEqual(1, problems.Count);
            Assert.IsTrue(problems[0].IsError, "no action can be used, so the input maps stay as they were");
        }

        [Test]
        public void F06_TheFixRemovesOnlyTheUnusableActions()
        {
            play.Effects.InputMaps.Add(deletedReference);
            play.Effects.InputMaps.Add(goodReference);
            play.Effects.InputMaps.Add(null);

            StateListValidator.Fix(catalog, StateListValidator.Find(catalog)[0]);

            CollectionAssert.AreEqual(new[] { goodReference }, play.Effects.InputMaps);
            Assert.IsEmpty(StateListValidator.Find(catalog));
        }

        [Test]
        public void F06_AnEmptyActionListIsNotAProblem()
        {
            Assert.IsEmpty(StateListValidator.Find(catalog));
        }
    }
}
