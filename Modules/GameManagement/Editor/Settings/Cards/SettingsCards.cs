using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>The lower cards of the Game Management settings page: between scenes, input and debugger.</summary>
    internal static class SettingsCards
    {
        internal static void BuildBetweenScenes(GameManagementSettings _settings)
        {
            VisualElement body = GameManagementSettingsProvider.Body(GameManagementSettingsProvider.Card("3. Between scenes", GameManagementDocTopics.BetweenScenesCard, out VisualElement _), _settings);
            DropdownField time = new DropdownField("When no state is active", new List<string> { "Keep last time scale", "Set time to 1" }, 0);
            time.tooltip = "What happens to time while no state is active, such as between scenes.";
            if (_settings != null)
            {
                time.SetValueWithoutNotify(time.choices[(int)_settings.NoStateTimeScale]);
                time.RegisterValueChangedCallback(_change =>
                {
                    Undo.RecordObject(_settings, "Change time between scenes");
                    _settings.NoStateTimeScale = (NoStateTimeScale)time.index;
                    EditorUtility.SetDirty(_settings);
                });
            }
            body.Add(time);
            body.Add(new ClosableHelpBox("gm-help-settings-time", "Keep last stops loaded shared scenes running before the new level is ready."));
        }

        internal static void BuildInput(GameManagementSettings _settings)
        {
            VisualElement body = GameManagementSettingsProvider.Body(GameManagementSettingsProvider.Card("4. Input", GameManagementDocTopics.InputCard, out VisualElement _), _settings);
            DropdownField source = new DropdownField("Input source", new List<string> { "None", "Project-wide actions", "Chosen asset" }, 0);
            source.tooltip = "Which input actions states switch on and off. None leaves input alone.";
            body.Add(source);
            body.Add(new ClosableHelpBox("gm-help-settings-input", "None: states leave input alone. Project-wide actions: use the actions asset set in Project Settings > Input System. Chosen asset: use an Input Actions asset you pick here."));
            if (_settings == null)
            {
                return;
            }
            InputSourceKind[] kinds = { InputSourceKind.None, InputSourceKind.ProjectWideActions, InputSourceKind.ChosenAsset };
            source.SetValueWithoutNotify(source.choices[System.Array.IndexOf(kinds, _settings.InputSource)]);
            source.RegisterValueChangedCallback(_change =>
            {
                Undo.RecordObject(_settings, "Change input source");
                _settings.InputSource = kinds[source.index];
                EditorUtility.SetDirty(_settings);
                GameManagementSettingsProvider.QueueRebuild();
            });
            if (_settings.InputSource == InputSourceKind.ChosenAsset)
            {
                body.Add(GameManagementSettingsProvider.Property(GameManagementSettingsProvider.pageData.Open(_settings), nameof(GameManagementSettings.InputActions), "Input actions", true));
                if (_settings.InputActions == null)
                {
                    body.Add(new HelpBox("Chosen asset is selected but no asset is picked, so states leave input alone. Pick one in Input actions.", HelpBoxMessageType.Warning));
                }
            }
            if (_settings.InputSource == InputSourceKind.ProjectWideActions && InputSystem.actions == null)
            {
                body.Add(new HelpBox("The project has no project-wide actions, so states leave input alone. Set them in Project Settings > Input System Package.", HelpBoxMessageType.Warning));
            }
        }

        internal static void BuildDebugger(GameManagementSettings _settings)
        {
            VisualElement body = GameManagementSettingsProvider.Body(GameManagementSettingsProvider.Card("5. Debugger", GameManagementDocTopics.DebuggerCard, out VisualElement _), _settings);
            if (_settings == null)
            {
                // No settings: the same three fields, empty and disabled with the card.
                ObjectField emptyAction = new ObjectField("Show or hide debugger");
                emptyAction.objectType = typeof(InputActionReference);
                body.Add(new IntegerField("Journal size"));
                body.Add(emptyAction);
                body.Add(new Toggle("Include the debugger in release builds"));
                body.Add(new Toggle("Warn when effects differ"));
                return;
            }
            SerializedObject data = GameManagementSettingsProvider.pageData.Open(_settings);
            body.Add(GameManagementSettingsProvider.Property(data, nameof(GameManagementSettings.JournalSize), "Journal size", false));
            // A bound ObjectField, not a PropertyField: Unity draws an action reference with an IMGUI drawer whose field sits out of line with the others.
            ObjectField action = new ObjectField("Show or hide debugger");
            action.objectType = typeof(InputActionReference);
            SerializedProperty actionProperty = data.FindProperty(nameof(GameManagementSettings.DebuggerToggleAction));
            action.tooltip = actionProperty.tooltip;
            action.BindProperty(actionProperty);
            body.Add(action);
            // A bound Toggle, not a PropertyField: that one draws a bool without wrapping, so this long label would be cut.
            Toggle release = new Toggle("Include the debugger in release builds");
            SerializedProperty releaseProperty = data.FindProperty(nameof(GameManagementSettings.IncludeDebuggerInReleaseBuilds));
            release.tooltip = releaseProperty.tooltip;
            release.BindProperty(releaseProperty);
            body.Add(release);
            Toggle warn = new Toggle("Warn when effects differ");
            SerializedProperty warnProperty = data.FindProperty(nameof(GameManagementSettings.WarnWhenEffectsDiffer));
            warn.tooltip = warnProperty.tooltip;
            warn.BindProperty(warnProperty);
            body.Add(warn);
        }
    }
}
