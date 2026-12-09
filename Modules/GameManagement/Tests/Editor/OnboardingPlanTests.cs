using System.Collections.Generic;
using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;

namespace AbstractPixel.GameManagement.Tests
{
    public class OnboardingPlanTests
    {
        [TestCase("Assets/GameManagement", null)]
        [TestCase("Assets", null)]
        [TestCase("Assets/My Game/Settings/", null)]
        [TestCase("", "Type a folder inside Assets/.")]
        [TestCase("   ", "Type a folder inside Assets/.")]
        [TestCase("Packages/com.abstractpixel.library", "Must be inside Assets/.")]
        [TestCase("Library/Cache", "Must be inside Assets/.")]
        [TestCase("Assets/../Outside", "Use / between folders and no : * ? \" < > | characters.")]
        [TestCase("Assets/A:B", "Use / between folders and no : * ? \" < > | characters.")]
        public void FolderProblem_NamesWhatIsWrong(string _folder, string _expected)
        {
            Assert.AreEqual(_expected, OnboardingChoices.FolderProblem(_folder));
        }

        [Test]
        public void ListRank_PutsSubStatesAboveTheirParents()
        {
            Assert.Less(OnboardingMenuInfo.ListRank("Settings"), OnboardingMenuInfo.ListRank("Pause"));
            Assert.Less(OnboardingMenuInfo.ListRank("Pause"), OnboardingMenuInfo.ListRank("Play"));
            Assert.Less(OnboardingMenuInfo.ListRank("Game Over"), OnboardingMenuInfo.ListRank("Settings"));
            Assert.AreEqual(-1, OnboardingMenuInfo.ListRank("Shop"));
        }

        [Test]
        public void Defaults_TickMainMenuPauseAndGameOverOnly()
        {
            OnboardingChoices choices = new OnboardingChoices();
            List<string> names = OnboardingPlan.NewStateNames(choices, false);
            CollectionAssert.AreEqual(new[] { "Play", "Main Menu", "Pause", "Game Over", "Settings" }, names);
        }

        [Test]
        public void SettingsState_NeedsAMenuThatAsksForIt()
        {
            OnboardingChoices choices = new OnboardingChoices();
            choices.Get(OnboardingMenuKind.Pause).IncludeSettings = false;
            CollectionAssert.DoesNotContain(OnboardingPlan.NewStateNames(choices, false), "Settings");
            Assert.IsFalse(choices.MakesSettingsMenu);
        }

        [Test]
        public void SettingsState_IgnoresAMenuThatCannotHaveOne()
        {
            OnboardingChoices choices = new OnboardingChoices();
            choices.Get(OnboardingMenuKind.Pause).IncludeSettings = false;
            choices.Get(OnboardingMenuKind.GameOver).IncludeSettings = true;
            Assert.AreEqual(0, choices.SettingsParents().Count);
        }

        [Test]
        public void LockedMenus_AreNotMadeAgain()
        {
            OnboardingChoices choices = new OnboardingChoices();
            choices.Get(OnboardingMenuKind.MainMenu).Locked = true;
            CollectionAssert.DoesNotContain(OnboardingPlan.NewStateNames(choices, true), "Main Menu");
            CollectionAssert.DoesNotContain(OnboardingPlan.NewStateNames(choices, true), "Play");
        }

        // batch, playing, tests running, shown this session, turned off, project has settings -> opens
        [TestCase(false, false, false, false, false, false, true)]
        [TestCase(true, false, false, false, false, false, false)]
        [TestCase(false, true, false, false, false, false, false)]
        [TestCase(false, false, true, false, false, false, false)]
        [TestCase(false, false, false, true, false, false, false)]
        [TestCase(false, false, false, false, true, false, false)]
        [TestCase(false, false, false, false, false, true, false)]
        public void AutoOpen_OnlyOpensOncePerSessionInANewProjectOutsideBatchPlayAndTests(bool _batch, bool _playing, bool _tests, bool _shown, bool _off, bool _hasSettings, bool _expected)
        {
            Assert.AreEqual(_expected, OnboardingAutoOpen.ShouldOpen(_batch, _playing, _tests, _shown, _off, _hasSettings));
        }

        [Test]
        public void ExistingMenus_AreRecognisedWhateverTheSpacingAndCapitalsOfTheirStateName()
        {
            GameStateCatalog catalog = UnityEngine.ScriptableObject.CreateInstance<GameStateCatalog>();
            GameManagementSettings settings = UnityEngine.ScriptableObject.CreateInstance<GameManagementSettings>();
            settings.Catalog = catalog;
            foreach (string name in new[] { "MainMenu", "game over", "Play", "SETTINGS" })
            {
                StateSO state = UnityEngine.ScriptableObject.CreateInstance<StateSO>();
                state.name = name;
                catalog.States.Add(state);
            }

            OnboardingChoices choices = OnboardingChoices.ForExistingSettings(settings);

            Assert.IsTrue(choices.Get(OnboardingMenuKind.MainMenu).Locked);
            Assert.IsTrue(choices.Get(OnboardingMenuKind.GameOver).Locked);
            Assert.IsFalse(choices.Get(OnboardingMenuKind.Pause).Locked);
            Assert.IsTrue(choices.SettingsStateExists);
            foreach (StateSO state in catalog.States)
            {
                UnityEngine.Object.DestroyImmediate(state);
            }
            UnityEngine.Object.DestroyImmediate(catalog);
            UnityEngine.Object.DestroyImmediate(settings);
        }

        [Test]
        public void ExistingMenus_AreRecognisedByTheNamesAProjectGivesItsStates()
        {
            GameStateCatalog catalog = UnityEngine.ScriptableObject.CreateInstance<GameStateCatalog>();
            GameManagementSettings settings = UnityEngine.ScriptableObject.CreateInstance<GameManagementSettings>();
            settings.Catalog = catalog;
            foreach (string name in new[] { "PauseStateSO", "StartStateSO", "GameOverStateSO", "PlayStateSO" })
            {
                StateSO state = UnityEngine.ScriptableObject.CreateInstance<StateSO>();
                state.name = name;
                catalog.States.Add(state);
            }

            OnboardingChoices choices = OnboardingChoices.ForExistingSettings(settings);

            Assert.IsTrue(choices.Get(OnboardingMenuKind.MainMenu).Locked, "StartStateSO is the main menu.");
            Assert.IsTrue(choices.Get(OnboardingMenuKind.Pause).Locked);
            Assert.IsTrue(choices.Get(OnboardingMenuKind.GameOver).Locked);
            Assert.IsFalse(choices.Get(OnboardingMenuKind.GameWin).Locked);
            Assert.IsFalse(choices.SettingsStateExists);
            foreach (StateSO state in catalog.States)
            {
                UnityEngine.Object.DestroyImmediate(state);
            }
            UnityEngine.Object.DestroyImmediate(catalog);
            UnityEngine.Object.DestroyImmediate(settings);
        }

        [Test]
        public void ReadyLines_ListTheChoicesInPlainWords()
        {
            OnboardingChoices choices = new OnboardingChoices();
            choices.SettingsFolder = "Assets/My Game/";
            choices.Get(OnboardingMenuKind.GameOver).UseOwnMenu = true;
            List<string> lines = OnboardingPlan.ReadyLines(choices, false);
            Assert.AreEqual("Settings asset in Assets/My Game", lines[0]);
            Assert.AreEqual("5 new states in the state list: Play, Main Menu, Pause, Game Over, Settings", lines[1]);
            Assert.AreEqual("Main Menu and Pause menus, copied from the library", lines[2]);
            Assert.AreEqual("Settings menu, copied from the library, opening over Pause", lines[3]);
            Assert.AreEqual("Game Over: only the state, you make the menu", lines[4]);
        }

        [Test]
        public void ToDoItems_ListEveryOwnMenuAndNothingElse()
        {
            OnboardingChoices choices = new OnboardingChoices();
            choices.Get(OnboardingMenuKind.GameOver).UseOwnMenu = true;
            choices.UseOwnSettingsMenu = true;
            List<OnboardingToDo> items = OnboardingPlan.ToDoItems(choices);
            Assert.AreEqual(2, items.Count);
            Assert.AreEqual("Game Over", items[0].MenuName);
            Assert.AreEqual("Settings", items[1].MenuName);
        }

        [Test]
        public void ToDoItems_IsEmptyWhenEveryMenuIsCopied()
        {
            Assert.AreEqual(0, OnboardingPlan.ToDoItems(new OnboardingChoices()).Count);
        }

        [Test]
        public void StillYoursSteps_NameThePauseKeyTheMenusInTheSceneAndTheStartRequester()
        {
            List<OnboardingStep> steps = OnboardingPlan.StillYoursSteps();
            Assert.AreEqual(3, steps.Count);
            StringAssert.Contains("Toggle input actions", steps[0].Text);
            StringAssert.Contains("Pause", steps[0].Name);
            StringAssert.Contains("scene", steps[1].Text);
            Assert.AreEqual("Scene Start Requester", steps[2].Name);
            foreach (OnboardingStep step in steps)
            {
                Assert.Less(step.Text.Length, 100, "one short line per step: " + step.Name);
            }
        }

        [Test]
        public void RankNote_SaysAHigherStateOutranksALowerOne()
        {
            StringAssert.Contains("outranks", OnboardingPlan.RankNote);
            StringAssert.Contains("Game Over", OnboardingPlan.RankNote);
        }

        [Test]
        public void TextMeshProWarning_IsOnlyShownWhenTheEssentialsAreMissing()
        {
            Assert.IsNull(OnboardingPlan.TextMeshProWarning(false));
            StringAssert.Contains("will not show", OnboardingPlan.TextMeshProWarning(true));
            StringAssert.Contains("Import TMP Essential Resources", OnboardingPlan.TextMeshProSteps()[0].Text);
        }

        [Test]
        public void ReadyLines_SettingsCopy()
        {
            OnboardingChoices choices = new OnboardingChoices();
            choices.SettingsModuleFound = true;
            List<string> lines = OnboardingPlan.ReadyLines(choices, false);
            Assert.AreEqual("Settings menu, copied from the Settings module, opening over Pause. Create Settings will find it and not copy it again", lines[3]);
        }

        [Test]
        public void ReadyLines_ExistingMenu()
        {
            OnboardingChoices choices = new OnboardingChoices();
            choices.SettingsModuleFound = true;
            choices.ExistingSettingsMenuPath = "Assets/Game/Settings Menu.prefab";
            List<string> lines = OnboardingPlan.ReadyLines(choices, false);
            Assert.AreEqual("Settings menu: your existing one (Assets/Game/Settings Menu.prefab), opening over Pause. Nothing new is copied", lines[3]);
        }

        [Test]
        public void ReadyLines_AreTheThreePartsInOrder()
        {
            OnboardingChoices choices = new OnboardingChoices();
            List<string> expected = new List<string> { OnboardingPlan.SettingsLine(choices), OnboardingPlan.StatesLine(choices, false) };
            expected.AddRange(OnboardingPlan.MenuLines(choices));
            CollectionAssert.AreEqual(expected, OnboardingPlan.ReadyLines(choices, false));
        }

        [Test]
        public void StatesLine_SaysHowManyAndWhich()
        {
            OnboardingChoices choices = new OnboardingChoices();
            Assert.AreEqual("5 new states in the state list: Play, Main Menu, Pause, Game Over, Settings", OnboardingPlan.StatesLine(choices, false));
        }

        [Test]
        public void MenuLines_AreEmptyWhenNoMenuIsNew()
        {
            OnboardingChoices choices = new OnboardingChoices();
            choices.Get(OnboardingMenuKind.MainMenu).Ticked = false;
            choices.Get(OnboardingMenuKind.Pause).Ticked = false;
            choices.Get(OnboardingMenuKind.GameOver).Ticked = false;
            Assert.AreEqual(0, OnboardingPlan.MenuLines(choices).Count);
        }

        [TestCase(InputSourceKind.None, "The new states leave input alone.")]
        [TestCase(InputSourceKind.ProjectWideActions, "The new states switch the project-wide input actions on and off.")]
        [TestCase(InputSourceKind.ChosenAsset, "Pick an Input Actions asset: the new states need one.")]
        public void InputLine_FollowsTheChosenSource(InputSourceKind _source, string _expected)
        {
            OnboardingChoices choices = new OnboardingChoices();
            choices.InputSource = _source;
            Assert.AreEqual(_expected, OnboardingPlan.InputLine(choices));
        }
    }
}
