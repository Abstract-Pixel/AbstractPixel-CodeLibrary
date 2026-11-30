using System.Collections.Generic;
using System.Linq;
using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>The edits the state inspector's input map list makes: Leave, On and Off per map, and the old list turned into rules.</summary>
    public class StateInputMapRuleEditingTests
    {
        private InputActionAsset asset;
        private InputActionMap player;
        private InputActionMap ui;
        private InputActionMap extra;
        private StateSO state;

        [SetUp]
        public void SetUp()
        {
            asset = ScriptableObject.CreateInstance<InputActionAsset>();
            asset.name = "Actions";
            player = asset.AddActionMap("Player");
            player.AddAction("Move");
            ui = asset.AddActionMap("UI");
            ui.AddAction("Click");
            extra = asset.AddActionMap("Extra");
            extra.AddAction("Other");
            state = ScriptableObject.CreateInstance<StateSO>();
            state.name = "Pause";
            state.Effects.InputSource = StateEffectSource.Own;
        }

        [TearDown]
        public void TearDown()
        {
            asset.Disable();
            Object.DestroyImmediate(asset);
            Object.DestroyImmediate(state);
        }

        private static InputActionReference ReferenceTo(InputAction _action)
        {
            return InputActionReference.Create(_action);
        }

        [Test]
        public void ASwitchCanBeSetChangedAndLeftAndOnlyTheListedMapHasARule()
        {
            StateInputMapRuleEditing.SetSwitch(state, ui, InputMapSwitch.On);
            Assert.AreEqual(InputMapSwitch.On, StateInputMapRuleEditing.SwitchOf(state.Effects, ui));
            Assert.IsNull(StateInputMapRuleEditing.SwitchOf(state.Effects, player), "an unlisted map reads as Leave");

            StateInputMapRuleEditing.SetSwitch(state, ui, InputMapSwitch.Off);
            Assert.AreEqual(InputMapSwitch.Off, StateInputMapRuleEditing.SwitchOf(state.Effects, ui));
            Assert.AreEqual(1, state.Effects.InputMapRules.Count, "changing a switch never adds a second rule");

            StateInputMapRuleEditing.SetSwitch(state, ui, null);
            Assert.AreEqual(0, state.Effects.InputMapRules.Count, "Leave removes the rule");
        }

        [Test]
        public void SettingASwitchMakesTheStateUseRulesSoTheOldAllOffListNeverApplies()
        {
            StateInputMapRuleEditing.SetSwitch(state, ui, InputMapSwitch.On);
            Assert.IsTrue(state.Effects.UseInputMapRules);
        }

        [Test]
        public void ARuleIsFoundByIdEvenAfterTheMapWasRenamed()
        {
            state.Effects.InputMapRules.Add(new InputMapRule(ui.id.ToString(), "Old name", InputMapSwitch.Off));
            Assert.AreEqual(InputMapSwitch.Off, StateInputMapRuleEditing.SwitchOf(state.Effects, ui));
        }

        [Test]
        public void ConvertTurnsTheOldListIntoOnRulesAndOffRulesForEveryOtherMapAndKeepsTheMeaning()
        {
            state.Effects.InputMaps = new List<InputActionReference> { ReferenceTo(player.actions[0]) };
            Assert.IsTrue(StateInputMapRuleEditing.IsLegacy(state.Effects));

            StateInputMapRuleEditing.Convert(state, asset);

            Assert.IsFalse(StateInputMapRuleEditing.IsLegacy(state.Effects));
            Assert.AreEqual(InputMapSwitch.On, StateInputMapRuleEditing.SwitchOf(state.Effects, player));
            Assert.AreEqual(InputMapSwitch.Off, StateInputMapRuleEditing.SwitchOf(state.Effects, ui));
            Assert.AreEqual(InputMapSwitch.Off, StateInputMapRuleEditing.SwitchOf(state.Effects, extra));
            GameEffects wanted = StateEffectResolver.Resolve(new[] { state }, NoStateTimeScale.KeepLast, asset);
            CollectionAssert.AreEquivalent(new[] { player }, wanted.MapsOn.ToArray());
            CollectionAssert.AreEquivalent(new[] { ui, extra }, wanted.MapsOff.ToArray());
        }

        [Test]
        public void ConvertWithNoAssetKeepsTheOnRulesAndWritesNoOffRules()
        {
            state.Effects.InputMaps = new List<InputActionReference> { ReferenceTo(ui.actions[0]) };

            StateInputMapRuleEditing.Convert(state, null);

            Assert.AreEqual(1, state.Effects.InputMapRules.Count);
            Assert.AreEqual(InputMapSwitch.On, state.Effects.InputMapRules[0].Switch);
        }

        [Test]
        public void AStateWithNoListedActionsIsNotLegacy()
        {
            Assert.IsFalse(StateInputMapRuleEditing.IsLegacy(state.Effects));
        }
    }
}
