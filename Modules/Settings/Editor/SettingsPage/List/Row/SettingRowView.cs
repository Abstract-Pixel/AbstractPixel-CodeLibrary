using System;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// One Setting in the list: in-game tick box, arrow, ≡ handle, number badge and one joined box with the
    /// Setting's name, kind, Default, what it needs in a scene, and a ⋯ button. Built like game management's state rows.
    /// </summary>
    internal class SettingRowView : VisualElement
    {
        public event Action<bool> EnabledChanged;
        public event Action OpenClicked;
        public event Action<Button> MoreClicked;

        public VisualElement Handle { get; }
        public int GroupIndex { get; }
        public int SettingIndex { get; }

        public SettingRowView(ISettingBackend setting, int groupIndex, int settingIndex, RowLook look)
        {
            GroupIndex = groupIndex;
            SettingIndex = settingIndex;
            AddToClassList("settings-row");
            style.flexDirection = FlexDirection.Row;
            style.alignItems = Align.Center;
            EnableInClassList("settings-row-off", !setting.IsEnabled);
            EnableInClassList("settings-row-match", look.IsSearchMatch);
            EnableInClassList("settings-row-open", look.IsOpen);

            Toggle inGame = new Toggle();
            inGame.value = setting.IsEnabled;
            inGame.tooltip = "In this game. Untick to leave this Setting out: it is never applied or shown.";
            inGame.AddToClassList("settings-col-toggle");
            inGame.RegisterValueChangedCallback(_change => ShowEnabled(_change.newValue));
            Add(inGame);

            Label arrow = new Label(look.IsOpen ? "▼" : "▶");
            arrow.tooltip = look.IsOpen ? "Close this Setting." : "Open this Setting to change its name, value, saving and rules.";
            arrow.AddToClassList("settings-arrow");
            arrow.RegisterCallback<ClickEvent>(_click => OpenClicked?.Invoke());
            Add(arrow);

            Handle = new Label("≡");
            Handle.tooltip = "Drag to change the order. It is also the order of the Rows in the menu.";
            Handle.AddToClassList("gm-handle");
            Add(Handle);

            Label badge = new Label((settingIndex + 1).ToString());
            badge.tooltip = "Place in its Category, the same as in the menu.";
            badge.AddToClassList("gm-rank");
            Add(badge);

            string[] cells = { SettingRowText.Name(setting), SettingRowText.Kind(setting), SettingRowText.DefaultValue(setting), SettingRowText.NeedsInOpenScene(setting) };
            Add(SettingColumns.Body(cells, _button => MoreClicked?.Invoke(_button)));
        }

        // Fades the row at once: the page only rebuilds on the next Editor tick, which feels like a missed click.
        private void ShowEnabled(bool isEnabled)
        {
            EnableInClassList("settings-row-off", !isEnabled);
            EnabledChanged?.Invoke(isEnabled);
        }
    }
}
