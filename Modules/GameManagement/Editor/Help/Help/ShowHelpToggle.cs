using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>The one "Show help" switch for all help boxes. It sits in the state inspector's header row and on the settings page.</summary>
    internal class ShowHelpToggle : Toggle
    {
        public ShowHelpToggle() : base("Show help")
        {
            tooltip = "On: long help texts show as small boxes you can close. Off: they are all hidden. Turning it on again brings back the ones you closed. Also in Edit > Preferences > Abstract Pixel > Game Management.";
            SetValueWithoutNotify(HelpBoxPreferences.ShowHelp);
            this.RegisterValueChangedCallback(_change => HelpBoxPreferences.ShowHelp = _change.newValue);
            HelpBoxPreferences.Changed += Follow;
            RegisterCallback<AttachToPanelEvent>(_event =>
            {
                HelpBoxPreferences.Changed -= Follow;
                HelpBoxPreferences.Changed += Follow;
                Follow();
            });
            RegisterCallback<DetachFromPanelEvent>(_event => HelpBoxPreferences.Changed -= Follow);
        }

        private void Follow()
        {
            SetValueWithoutNotify(HelpBoxPreferences.ShowHelp);
        }
    }
}
