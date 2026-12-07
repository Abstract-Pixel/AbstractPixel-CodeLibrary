using System;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The "Current value" line of an opened Setting. Locked by default, like a [ReadOnly] field. In Play mode it follows
    /// the running game, and ticking Edit lets the developer change it through SettingsActions.Set, so the game applies,
    /// raises Changed and saves exactly as if the player had moved the Row.
    /// </summary>
    internal sealed class CurrentValueRow : VisualElement
    {
        private const long REFRESH_MILLISECONDS = 300;

        private readonly Type settingType;
        private readonly Toggle edit = new Toggle();
        private readonly VisualElement field;

        internal CurrentValueRow(ISettingBackend backend)
        {
            settingType = backend.GetType();
            AddToClassList("settings-current-row");
            style.flexDirection = FlexDirection.Row;
            field = MakeField(backend.BoxedValue);
            field.style.flexGrow = 1;
            field.SetEnabled(false);
            Add(field);
            // The text sits right of the box, so the box needs no label column.
            edit.text = "Edit";
            edit.style.marginLeft = 8;
            edit.tooltip = "Unlocks the value so you can change it while the game plays. It is applied and saved like a player's change.";
            edit.SetEnabled(EditorApplication.isPlaying);
            edit.RegisterValueChangedCallback(_change => field.SetEnabled(_change.newValue && EditorApplication.isPlaying));
            Add(edit);
            tooltip = EditorApplication.isPlaying
                ? "The value the running game uses now."
                : "The value the game uses. It changes only while the game plays: press Play to see it live and to edit it.";
            schedule.Execute(ReadFromGame).Every(REFRESH_MILLISECONDS);
        }

        private VisualElement MakeField(object value)
        {
            if (value is float number)
            {
                FloatField floatField = new FloatField("Current value");
                floatField.SetValueWithoutNotify(number);
                floatField.RegisterValueChangedCallback(_change => WriteToGame(_change.newValue));
                return floatField;
            }
            if (value is int whole)
            {
                IntegerField intField = new IntegerField("Current value");
                intField.SetValueWithoutNotify(whole);
                intField.RegisterValueChangedCallback(_change => WriteToGame(_change.newValue));
                return intField;
            }
            if (value is bool isOn)
            {
                Toggle toggle = new Toggle("Current value");
                toggle.SetValueWithoutNotify(isOn);
                toggle.RegisterValueChangedCallback(_change => WriteToGame(_change.newValue));
                return toggle;
            }
            TextField text = new TextField("Current value");
            text.SetValueWithoutNotify(value == null ? "" : value.ToString());
            return text;
        }

        // Locked: follow the game. Unlocked: leave the field alone so typing is never overwritten.
        private void ReadFromGame()
        {
            edit.SetEnabled(EditorApplication.isPlaying);
            if (!EditorApplication.isPlaying)
            {
                edit.SetValueWithoutNotify(false);
                field.SetEnabled(false);
                return;
            }
            if (edit.value)
            {
                return;
            }
            ISettingBackend running = SettingsActions.Get(settingType);
            if (running == null)
            {
                return;
            }
            Show(running.BoxedValue);
        }

        private void Show(object value)
        {
            if (field is FloatField floatField && value is float number)
            {
                floatField.SetValueWithoutNotify(number);
            }
            else if (field is IntegerField intField && value is int whole)
            {
                intField.SetValueWithoutNotify(whole);
            }
            else if (field is Toggle toggle && value is bool isOn)
            {
                toggle.SetValueWithoutNotify(isOn);
            }
            else if (field is TextField text)
            {
                text.SetValueWithoutNotify(value == null ? "" : value.ToString());
            }
        }

        private void WriteToGame(object newValue)
        {
            if (!EditorApplication.isPlaying || !edit.value)
            {
                return;
            }
            ISettingBackend running = SettingsActions.Get(settingType);
            if (running == null)
            {
                UnityEngine.Debug.LogWarning("[Settings] Current value: the running game has no " + settingType.Name + ". Is a Settings Manager in the scene?");
                return;
            }
            SettingsActions.Set(running, newValue);
        }
    }
}
