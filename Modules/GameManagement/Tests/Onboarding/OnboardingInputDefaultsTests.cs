using System.Collections.Generic;
using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>What Setup gives each new state for input: which keys open and close it, and which maps it switches.</summary>
    public class OnboardingInputDefaultsTests
    {
        private InputActionAsset asset;
        private readonly List<InputActionReference> references = new List<InputActionReference>();
        private readonly Dictionary<string, InputActionReference> byName = new Dictionary<string, InputActionReference>();

        [SetUp]
        public void SetUp()
        {
            asset = ScriptableObject.CreateInstance<InputActionAsset>();
            InputActionMap player = asset.AddActionMap("Player");
            player.AddAction("Jump");
            InputActionMap ui = asset.AddActionMap("UI");
            ui.AddAction("Pause");
            ui.AddAction("Back");
            foreach (InputActionMap map in asset.actionMaps)
            {
                foreach (InputAction action in map.actions)
                {
                    InputActionReference created = InputActionReference.Create(action);
                    references.Add(created);
                    byName[action.name] = created;
                }
            }
        }

        [TearDown]
        public void TearDown()
        {
            foreach (InputActionReference reference in references)
            {
                Object.DestroyImmediate(reference);
            }
            Object.DestroyImmediate(asset);
        }

        private static StateSO NewState()
        {
            return ScriptableObject.CreateInstance<StateSO>();
        }

        private InputActionReference Reference(string _name)
        {
            return byName[_name];
        }

        [Test]
        public void PauseTogglesWithPauseAndLeavesWithBack()
        {
            StateSO state = NewState();

            OnboardingInputDefaults.Apply(state, "Pause", asset, references, new List<string>());

            CollectionAssert.AreEqual(new[] { Reference("Pause") }, state.ToggleActions);
            CollectionAssert.AreEqual(new[] { Reference("Back") }, state.LeaveActions);
            Object.DestroyImmediate(state);
        }

        [Test]
        public void SettingsOnlyLeavesWithBackAndKeepsItsInputEffectInherited()
        {
            StateSO state = NewState();

            OnboardingInputDefaults.Apply(state, "Settings", asset, references, new List<string>());

            Assert.AreEqual(0, state.ToggleActions.Count);
            CollectionAssert.AreEqual(new[] { Reference("Back") }, state.LeaveActions);
            Assert.AreEqual(StateEffectSource.SameAsParent, state.Effects.InputSource);
            Object.DestroyImmediate(state);
        }

        [Test]
        public void PlaySwitchesPlayerOnAndUiOffOnTheProjectDefaultAsset()
        {
            StateSO state = NewState();

            OnboardingInputDefaults.Apply(state, "Play", asset, references, new List<string>());

            StateEffectSettings effects = state.Effects;
            Assert.AreEqual(StateEffectSource.Own, effects.InputSource);
            Assert.AreEqual(InputAssetChoice.ProjectDefault, effects.InputAssetChoice);
            Assert.IsTrue(effects.UseInputMapRules);
            Assert.AreEqual(InputMapSwitch.On, effects.InputMapRules.Find(_rule => _rule.MapName == "Player").Switch);
            Assert.AreEqual(InputMapSwitch.Off, effects.InputMapRules.Find(_rule => _rule.MapName == "UI").Switch);
            Assert.AreEqual(0, state.ToggleActions.Count);
            Object.DestroyImmediate(state);
        }

        [Test]
        public void MenusSwitchPlayerOffAndUiOn()
        {
            StateSO state = NewState();

            OnboardingInputDefaults.Apply(state, "Main Menu", asset, references, new List<string>());

            StateEffectSettings effects = state.Effects;
            Assert.AreEqual(InputMapSwitch.Off, effects.InputMapRules.Find(_rule => _rule.MapName == "Player").Switch);
            Assert.AreEqual(InputMapSwitch.On, effects.InputMapRules.Find(_rule => _rule.MapName == "UI").Switch);
            Object.DestroyImmediate(state);
        }

        [Test]
        public void AnAssetWithNeitherMapLeavesInputInheritedInsteadOfOwnWithNoRules()
        {
            InputActionAsset other = ScriptableObject.CreateInstance<InputActionAsset>();
            other.AddActionMap("Gameplay").AddAction("Fire");
            StateSO state = NewState();

            OnboardingInputDefaults.Apply(state, "Play", other, new List<InputActionReference>(), new List<string>());

            Assert.AreEqual(StateEffectSource.SameAsParent, state.Effects.InputSource);
            Assert.AreEqual(0, state.Effects.InputMapRules.Count);
            Object.DestroyImmediate(state);
            Object.DestroyImmediate(other);
        }

        [Test]
        public void OnlyTheMapsTheAssetHasGetARule()
        {
            InputActionAsset other = ScriptableObject.CreateInstance<InputActionAsset>();
            other.AddActionMap("UI").AddAction("Click");
            StateSO state = NewState();

            OnboardingInputDefaults.Apply(state, "Play", other, new List<InputActionReference>(), new List<string>());

            Assert.AreEqual(1, state.Effects.InputMapRules.Count);
            Assert.AreEqual("UI", state.Effects.InputMapRules[0].MapName);
            Object.DestroyImmediate(state);
            Object.DestroyImmediate(other);
        }

        [Test]
        public void MissingActionsAreSkippedWithANoteThatNamesTheFix()
        {
            StateSO state = NewState();
            List<string> notes = new List<string>();

            OnboardingInputDefaults.Apply(state, "Pause", asset, new List<InputActionReference>(), notes);

            Assert.AreEqual(0, state.ToggleActions.Count);
            Assert.AreEqual(0, state.LeaveActions.Count);
            Assert.AreEqual(2, notes.Count);
            StringAssert.Contains("Pause", notes[0]);
            StringAssert.Contains("Toggle with these actions", notes[0]);
            Object.DestroyImmediate(state);
        }

        [Test]
        public void NoInputAssetChangesNothing()
        {
            StateSO state = NewState();

            OnboardingInputDefaults.Apply(state, "Pause", null, new List<InputActionReference>(), new List<string>());

            Assert.AreEqual(StateEffectSource.SameAsParent, state.Effects.InputSource);
            Assert.AreEqual(0, state.ToggleActions.Count);
            Object.DestroyImmediate(state);
        }

        [Test]
        public void TheSetupPagesSayWhichAssetEveryStateUses()
        {
            StringAssert.Contains("Project default", OnboardingPlan.InputNote);
            StringAssert.Contains("Back leaves it", OnboardingPlan.InputNote);
            string uxml = System.IO.File.ReadAllText(System.IO.Path.Combine(Application.dataPath, "..", "LocalPackages/AbstractPixelLibrary/Modules/GameManagement/Editor/Onboarding/Window/Pages/OnboardingInput.uxml"));
            StringAssert.Contains("This is the input asset every state uses unless it picks its own.", uxml);
        }
    }
}
