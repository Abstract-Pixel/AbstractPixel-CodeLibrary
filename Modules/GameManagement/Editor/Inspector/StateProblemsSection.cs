using System;
using System.Collections.Generic;
using AbstractPixel.Core.Editor.UI;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>The Problems block. It shows what the validator finds for this state and hides when there is nothing.</summary>
    internal class StateProblemsSection : Foldout
    {
        private readonly StateSO state;
        private readonly Action changed;

        public StateProblemsSection(StateSO _state, Action _changed)
        {
            state = _state;
            changed = _changed;
            value = false;
            viewDataKey = "gm-state-problems";
            AddToClassList("si-section");
        }

        public void Refresh(GameManagementSettings _settings, GameStateCatalog _catalog)
        {
            Clear();
            if (_catalog == null)
            {
                style.display = DisplayStyle.Flex;
                text = "Problems (1)";
                string message = _settings == null
                    ? "No game management settings, so this state is not checked and states are off."
                    : "The settings have no state list, so this state is not checked and every request for it is refused.";
                Add(EditorUI.HelpBoxWithButton(message, HelpBoxMessageType.Warning, "Set up", "Opens the Game Management settings page",
                    () => SettingsService.OpenProjectSettings(GameManagementSettingsProvider.PagePath)));
                return;
            }

            List<StateProblem> found = StateListValidator.FindForState(_catalog, state);
            bool isLegacy = StateInputMapRuleEditing.IsLegacy(state.Effects);
            StateProblem noAsset = StateInputProblems.FindNoAsset(state, InputSourceFactory.ProjectAssetOf(_settings));
            int count = found.Count + (isLegacy ? 1 : 0) + (noAsset != null ? 1 : 0);
            style.display = count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            text = "Problems (" + count + ")";
            if (isLegacy)
            {
                Add(LegacyInputBox(_settings));
            }
            if (noAsset != null)
            {
                Add(StateProblemBox.Create(noAsset, () => SettingsService.OpenProjectSettings(GameManagementSettingsProvider.PagePath)));
            }
            foreach (StateProblem problem in found)
            {
                HelpBox box = StateProblemBox.Create(problem, () =>
                {
                    StateListValidator.Fix(_catalog, problem);
                    changed();
                });
                Add(box);
            }
        }

        // The old action list still works, so this is a hint with a fix, never a block.
        private HelpBox LegacyInputBox(GameManagementSettings _settings)
        {
            InputActionAsset projectAsset = InputSourceFactory.ProjectAssetOf(_settings);
            string message = "The Input effect uses the old action list: each action stands for its whole map, and every map not listed is turned off. "
                + "Convert it to map rules to set each map to Leave, On or Off. The meaning stays the same.";
            if (projectAsset == null)
            {
                message += " No project input asset is set, so only the On rules can be written. Choose one in Setup first to also write the Off rules.";
            }
            return EditorUI.HelpBoxWithButton(message, HelpBoxMessageType.Warning, "Convert to map rules",
                "Turns the old list into map rules with the same meaning. Undo restores the list.",
                () =>
                {
                    StateInputMapRuleEditing.Convert(state, projectAsset);
                    changed();
                });
        }
    }
}
