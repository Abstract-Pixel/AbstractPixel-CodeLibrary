using AbstractPixel.Core.Editor;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Makes everything the setup window collected. Nothing existing is written over; if a step fails, everything
    /// this run made is deleted again and the error says what to fix.</summary>
    public static class OnboardingBuilder
    {
        public static OnboardingResult Run(OnboardingChoices _choices)
        {
            OnboardingResult result = new OnboardingResult();
            Object[] preloadedBefore = PlayerSettings.GetPreloadedAssets();
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Set up game management");
            try
            {
                Build(_choices, result);
            }
            catch (System.Exception)
            {
                Undo.RevertAllDownToGroup(group);
                RemoveEverythingMade(result);
                PlayerSettings.SetPreloadedAssets(preloadedBefore);
                throw;
            }
            Undo.CollapseUndoOperations(group);
            return result;
        }

        private static void Build(OnboardingChoices _choices, OnboardingResult _result)
        {
            GameManagementSettings settings = _choices.SettingsExist ? GameManagementSettingsAssets.FindProjectSettings() : null;
            if (_choices.SettingsExist && (settings == null || settings.Catalog == null))
            {
                throw new System.InvalidOperationException("This project's game management settings or its state list are gone. Open Project Settings > Abstract Pixel > Game Management and use Create settings first.");
            }
            string folder = _choices.SettingsExist ? Path.GetDirectoryName(AssetDatabase.GetAssetPath(settings)).Replace('\\', '/') : OnboardingChoices.CleanFolder(_choices.SettingsFolder);
            string problem = OnboardingChoices.FolderProblem(folder);
            if (problem != null)
            {
                throw new System.InvalidOperationException("The settings folder '" + folder + "' cannot be used: " + problem);
            }

            bool isNew = settings == null;
            if (isNew)
            {
                settings = CreateSettings(folder, _choices, _result);
            }
            _result.Settings = settings;

            string stateFolder = MakeFolder(folder + "/" + OnboardingMenuInfo.StateFolderName, _result);
            OnboardingStateMaker states = new OnboardingStateMaker(stateFolder, settings.Catalog, _result, InputSourceFactory.ProjectAssetOf(settings));
            StateSO play = FindOrMakePlay(settings.Catalog, states);
            Dictionary<OnboardingMenuKind, StateSO> menuStates = MakeStates(_choices, settings.Catalog, states, play);
            StateSO settingsState = MakeSettingsState(_choices, settings.Catalog, states, menuStates);

            bool copiesAny = _choices.NewMenus().Exists(_menu => !_menu.UseOwnMenu) || (_choices.MakesSettingsMenu && !_choices.UseOwnSettingsMenu);
            string menuFolder = copiesAny ? MakeFolder(folder + "/" + OnboardingMenuInfo.MenuFolderName, _result) : null;
            OnboardingMenuMaker maker = new OnboardingMenuMaker(menuFolder, _result);
            MakeMenus(_choices, maker, menuStates, SharedWiring(menuStates, play, settingsState));
            MakeSettingsMenu(_choices, maker, menuFolder, settingsState);

            _result.ToDo.AddRange(OnboardingPlan.ToDoItems(_choices));
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (isNew)
            {
                GameManagementSettingsAssets.Use(settings);
            }
        }

        private static GameManagementSettings CreateSettings(string _folder, OnboardingChoices _choices, OnboardingResult _result)
        {
            MakeFolder(_folder, _result);
            GameManagementSettings settings = GameManagementSettingsAssets.Create(_folder);
            _result.CreatedPaths.Add(AssetDatabase.GetAssetPath(settings.Catalog));
            _result.CreatedPaths.Add(AssetDatabase.GetAssetPath(settings));
            settings.InputSource = _choices.InputSource;
            settings.InputActions = _choices.InputSource == InputSourceKind.ChosenAsset ? _choices.InputActions : null;
            return settings;
        }

        // Records the outermost folder made, so deleting it later removes every folder this run added and nothing else.
        private static string MakeFolder(string _folder, OnboardingResult _result)
        {
            string outermost = GameManagementSettingsAssets.EnsureFolder(_folder);
            if (outermost != null)
            {
                _result.CreatedPaths.Add(outermost);
            }
            if (!AssetDatabase.IsValidFolder(_folder))
            {
                throw new System.InvalidOperationException("The folder '" + _folder + "' could not be made. A file with the same name as one of its parts may be in the way. Pick another settings folder.");
            }
            return _folder;
        }

        private static StateSO FindOrMakePlay(GameStateCatalog _catalog, OnboardingStateMaker _states)
        {
            StateSO play = OnboardingStateMaker.FindListed(_catalog, OnboardingMenuInfo.PlayStateName);
            if (play == null)
            {
                play = _states.Make(OnboardingMenuInfo.PlayStateName, new List<StateSO>());
            }
            return play;
        }

        private static Dictionary<OnboardingMenuKind, StateSO> MakeStates(OnboardingChoices _choices, GameStateCatalog _catalog, OnboardingStateMaker _states, StateSO _play)
        {
            Dictionary<OnboardingMenuKind, StateSO> menuStates = new Dictionary<OnboardingMenuKind, StateSO>();
            foreach (OnboardingMenuChoice menu in _choices.TickedMenus())
            {
                string name = OnboardingMenuInfo.StateName(menu.Kind);
                if (menu.Locked)
                {
                    StateSO existing = OnboardingStateMaker.FindMenuState(_catalog, menu.Kind);
                    if (existing == null)
                    {
                        throw new System.InvalidOperationException("The " + name + " menu is ticked as already set up, but its state '" + name
                            + "' is not in the state list. Add the state to the list in Project Settings > Abstract Pixel > Game Management, or untick " + name + ".");
                    }
                    menuStates[menu.Kind] = existing;
                    continue;
                }
                List<StateSO> parents = new List<StateSO>();
                if (menu.Kind == OnboardingMenuKind.Pause)
                {
                    parents.Add(_play);
                }
                menuStates[menu.Kind] = _states.Make(name, parents);
            }
            return menuStates;
        }

        // Settings is a sub-state: its parents are the menus that asked for a Settings button (Main Menu, Pause).
        private static StateSO MakeSettingsState(OnboardingChoices _choices, GameStateCatalog _catalog, OnboardingStateMaker _states, Dictionary<OnboardingMenuKind, StateSO> _menuStates)
        {
            StateSO settingsState = OnboardingStateMaker.FindListed(_catalog, OnboardingMenuInfo.SettingsStateName);
            List<StateSO> settingsParents = _choices.SettingsParents().ConvertAll(_menu => _menuStates[_menu.Kind]);
            if (settingsState == null && settingsParents.Count > 0)
            {
                return _states.Make(OnboardingMenuInfo.SettingsStateName, settingsParents);
            }
            if (settingsState != null)
            {
                AddMissingParents(settingsState, settingsParents);
            }
            return settingsState;
        }

        private static void AddMissingParents(StateSO _state, List<StateSO> _parents)
        {
            foreach (StateSO parent in _parents)
            {
                if (!_state.Parents.Contains(parent))
                {
                    Undo.RecordObject(_state, "Set up game management");
                    _state.Parents.Add(parent);
                    EditorUtility.SetDirty(_state);
                }
            }
        }

        private static void MakeMenus(OnboardingChoices _choices, OnboardingMenuMaker _maker, Dictionary<OnboardingMenuKind, StateSO> _menuStates, OnboardingMenuWiring _shared)
        {
            foreach (OnboardingMenuChoice menu in _choices.NewMenus())
            {
                StateSO state = _menuStates[menu.Kind];
                if (menu.UseOwnMenu)
                {
                    if (menu.OwnPrefab != null)
                    {
                        _maker.AddReactorToOwn(menu.OwnPrefab, state);
                    }
                    continue;
                }
                OnboardingMenuWiring wiring = new OnboardingMenuWiring();
                wiring.Kind = menu.Kind;
                wiring.State = state;
                wiring.Play = _shared.Play;
                wiring.MainMenu = _shared.MainMenu;
                wiring.Settings = _shared.Settings;
                wiring.HasSettingsButton = menu.WantsSettings;
                _maker.Copy(OnboardingMenuInfo.LibraryPrefabPath(menu.Kind), wiring);
            }
        }

        // The states every copied menu can point its buttons at.
        private static OnboardingMenuWiring SharedWiring(Dictionary<OnboardingMenuKind, StateSO> _menuStates, StateSO _play, StateSO _settingsState)
        {
            OnboardingMenuWiring shared = new OnboardingMenuWiring();
            shared.Play = _play;
            shared.MainMenu = _menuStates.ContainsKey(OnboardingMenuKind.MainMenu) ? _menuStates[OnboardingMenuKind.MainMenu] : null;
            shared.Settings = _settingsState;
            return shared;
        }

        private static void MakeSettingsMenu(OnboardingChoices _choices, OnboardingMenuMaker _maker, string _menuFolder, StateSO _settingsState)
        {
            if (!_choices.MakesSettingsMenu)
            {
                return;
            }
            if (_choices.UseOwnSettingsMenu)
            {
                if (_choices.OwnSettingsPrefab != null)
                {
                    _maker.AddReactorToOwn(_choices.OwnSettingsPrefab, _settingsState, _addBack: true);
                }
                return;
            }
            ISettingsScreenMaker screenMaker = SettingsScreenHook.Find();
            if (screenMaker != null)
            {
                // The Settings module makes (or finds) its own menu; onboarding only hands it to the Settings state.
                _maker.UseSettingsScreen(screenMaker.MakeSettingsScreen(_menuFolder, SettingsScreenHook.SearchFolders), _settingsState);
                return;
            }
            OnboardingMenuWiring settingsWiring = new OnboardingMenuWiring();
            settingsWiring.IsSettingsMenu = true;
            settingsWiring.State = _settingsState;
            _maker.Copy(OnboardingMenuInfo.LibrarySettingsPrefabPath, settingsWiring);
        }

        private static void RemoveEverythingMade(OnboardingResult _result)
        {
            for (int index = _result.CreatedPaths.Count - 1; index >= 0; index--)
            {
                AssetDatabase.DeleteAsset(_result.CreatedPaths[index]);
            }
            _result.CreatedPaths.Clear();
            AssetDatabase.SaveAssets();
        }
    }
}
