using System.Collections.Generic;
using System.IO;
using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>The one button that adds a Pause action to the input asset, and the Back fallback to the UI Cancel action.</summary>
    public class OnboardingPauseActionTests
    {
        private const string Folder = "Assets/GmTempPauseActionTests";
        private const string AssetPath = Folder + "/Temp Input.inputactions";
        private InputActionAsset asset;

        [SetUp]
        public void SetUp()
        {
            Directory.CreateDirectory(Folder);
            InputActionAsset made = ScriptableObject.CreateInstance<InputActionAsset>();
            made.AddActionMap("Player").AddAction("Jump");
            made.AddActionMap("UI").AddAction("Cancel");
            File.WriteAllText(AssetPath, made.ToJson());
            Object.DestroyImmediate(made);
            AssetDatabase.ImportAsset(AssetPath, ImportAssetOptions.ForceSynchronousImport);
            asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(AssetPath);
        }

        [TearDown]
        public void TearDown()
        {
            AssetDatabase.DeleteAsset(Folder);
            AssetDatabase.Refresh();
        }

        [Test]
        public void ThereIsNoPauseActionUntilItIsAdded()
        {
            Assert.IsTrue(OnboardingPauseAction.IsMissing(OnboardingInputDefaults.ReferencesOf(asset)));
        }

        [Test]
        public void AddingMakesPauseInTheGameManagementMapWithEscAndStart()
        {
            InputActionReference added = OnboardingPauseAction.AddTo(asset);

            Assert.IsNotNull(added);
            Assert.AreEqual("Pause", added.action.name);
            Assert.AreEqual("GameManagement", added.action.actionMap.name);
            List<string> paths = new List<string>();
            foreach (InputBinding binding in added.action.bindings)
            {
                paths.Add(binding.path);
            }
            CollectionAssert.AreEquivalent(new[] { "<Keyboard>/escape", "<Gamepad>/start" }, paths);
            Assert.IsFalse(OnboardingPauseAction.IsMissing(OnboardingInputDefaults.ReferencesOf(asset)));
            StringAssert.Contains("GameManagement", File.ReadAllText(AssetPath));
        }

        // Project-wide actions are switched on in the Editor; the Input System refuses edits to a switched-on asset.
        [Test]
        public void AddsWhileActionsAreOn()
        {
            asset.Enable();

            InputActionReference added = OnboardingPauseAction.AddTo(asset);

            Assert.IsNotNull(added);
            Assert.AreEqual("Pause", added.action.name);
            Assert.IsTrue(asset.FindActionMap("Player", false).enabled, "the asset is switched on again afterwards");
            asset.Disable();
        }

        [Test]
        public void AddingTwiceKeepsOneAction()
        {
            OnboardingPauseAction.AddTo(asset);
            OnboardingPauseAction.AddTo(asset);

            int count = 0;
            foreach (InputActionReference reference in OnboardingInputDefaults.ReferencesOf(asset))
            {
                count += reference.action.name == "Pause" ? 1 : 0;
            }
            int actions = 0;
            foreach (InputAction action in asset.FindActionMap("GameManagement", false).actions)
            {
                actions += action.name == "Pause" ? 1 : 0;
            }
            Assert.AreEqual(1, actions, "actions in the map");
            Assert.AreEqual(1, count, "references");
        }

        [Test]
        public void ExistingMapsAreNotTouched()
        {
            OnboardingPauseAction.AddTo(asset);

            Assert.IsNotNull(asset.FindActionMap("Player", false).FindAction("Jump", false));
            Assert.IsNotNull(asset.FindActionMap("UI", false).FindAction("Cancel", false));
            Assert.AreEqual(3, asset.actionMaps.Count);
        }

        [Test]
        public void AnExistingGameManagementMapIsUsed()
        {
            asset.AddActionMap("GameManagement").AddAction("Other");
            File.WriteAllText(AssetPath, asset.ToJson());
            AssetDatabase.ImportAsset(AssetPath, ImportAssetOptions.ForceSynchronousImport);
            asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(AssetPath);

            OnboardingPauseAction.AddTo(asset);

            Assert.AreEqual(3, asset.actionMaps.Count);
            Assert.IsNotNull(asset.FindActionMap("GameManagement", false).FindAction("Other", false));
            Assert.IsNotNull(asset.FindActionMap("GameManagement", false).FindAction("Pause", false));
        }

        [Test]
        public void FillingThePauseStateAddsTheActionOnce()
        {
            InputActionReference added = OnboardingPauseAction.AddTo(asset);
            StateSO pause = ScriptableObject.CreateInstance<StateSO>();

            OnboardingPauseAction.FillToggle(pause, added);
            OnboardingPauseAction.FillToggle(pause, added);

            CollectionAssert.AreEqual(new[] { added }, pause.ToggleActions);
            Object.DestroyImmediate(pause);
        }

        [Test]
        public void TheButtonNamesTheAsset()
        {
            Assert.AreEqual("Add a Pause action (Esc and gamepad Start) to Temp Input", OnboardingPauseAction.ButtonText(asset));
        }

        [Test]
        public void UndoRemovesTheAddedAction()
        {
            Undo.IncrementCurrentGroup();
            OnboardingPauseAction.AddTo(asset);

            Undo.PerformUndo();
            asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(AssetPath);

            Assert.IsTrue(OnboardingPauseAction.IsMissing(OnboardingInputDefaults.ReferencesOf(asset)));
            StringAssert.DoesNotContain("\"Pause\"", File.ReadAllText(AssetPath));
        }

        [Test]
        public void BackFallsBackToTheUiCancelAction()
        {
            List<InputActionReference> references = OnboardingInputDefaults.ReferencesOf(asset);
            StateSO state = ScriptableObject.CreateInstance<StateSO>();
            List<string> notes = new List<string>();

            OnboardingInputDefaults.Apply(state, "Settings", asset, references, notes);

            Assert.AreEqual(1, state.LeaveActions.Count);
            Assert.AreEqual("Cancel", state.LeaveActions[0].action.name);
            Assert.AreEqual(0, notes.Count);
            Object.DestroyImmediate(state);
        }

        [Test]
        public void TheSkippedNoteForPauseSaysWhatToDoInOneLine()
        {
            StateSO state = ScriptableObject.CreateInstance<StateSO>();
            List<string> notes = new List<string>();

            OnboardingInputDefaults.Apply(state, "Pause", asset, OnboardingInputDefaults.ReferencesOf(asset), notes);

            Assert.AreEqual(1, notes.Count);
            StringAssert.Contains("Pause", notes[0]);
            StringAssert.Contains("Add a Pause action", notes[0]);
            Assert.IsFalse(notes[0].Contains("\n"));
            Object.DestroyImmediate(state);
        }
    }
}
