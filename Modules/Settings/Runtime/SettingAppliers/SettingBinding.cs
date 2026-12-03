using System;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Connects one Setting to an apply callback: waits for Settings to load, applies once, then applies again on
    /// every change until unbound. The part of an Applier that does not need a GameObject.
    /// </summary>
    internal sealed class SettingBinding<TSetting> where TSetting : class, ISettingBackend
    {
        private readonly Action<TSetting> apply;
        private TSetting boundSetting;
        private bool isWaitingForLoad;

        internal SettingBinding(Action<TSetting> apply)
        {
            this.apply = apply;
        }

        internal void Bind()
        {
            isWaitingForLoad = true;
            SettingsActions.WhenLoaded(BindOnceLoaded);
        }

        internal void Unbind()
        {
            // A WhenLoaded callback still waiting sees this flag and does nothing.
            isWaitingForLoad = false;
            if (boundSetting == null)
            {
                return;
            }
            boundSetting.BoxedValueChanged -= HandleSettingChanged;
            boundSetting = null;
        }

        private void BindOnceLoaded()
        {
            if (isWaitingForLoad == false)
            {
                return;
            }
            isWaitingForLoad = false;

            // Get logs an error naming the Registry when the Setting is missing.
            boundSetting = SettingsActions.Get<TSetting>();
            if (boundSetting == null)
            {
                return;
            }
            boundSetting.BoxedValueChanged += HandleSettingChanged;
            apply(boundSetting);
        }

        private void HandleSettingChanged(ISettingBackend changedSetting)
        {
            apply(boundSetting);
        }
    }
}
