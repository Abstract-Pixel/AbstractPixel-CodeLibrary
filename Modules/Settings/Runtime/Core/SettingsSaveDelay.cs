namespace AbstractPixel.Settings
{
    /// <summary>
    /// Decides when the Settings Manager saves: about one second after the last change. A slider dragged for several
    /// seconds then writes the file once, after the player lets go, instead of every frame.
    /// </summary>
    internal sealed class SettingsSaveDelay
    {
        internal const double DelaySeconds = 1.0;

        double saveDueTime;

        internal bool HasUnsavedChange { get; private set; }

        internal void RecordChangeAt(double now)
        {
            HasUnsavedChange = true;
            saveDueTime = now + DelaySeconds;
        }

        /// <summary>True once per change, when the delay has passed. The caller saves when it says true.</summary>
        internal bool IsSaveDueAt(double now)
        {
            if (HasUnsavedChange == false)
            {
                return false;
            }
            if (now < saveDueTime)
            {
                return false;
            }
            HasUnsavedChange = false;
            return true;
        }

        /// <summary>For quitting: true when a change is still waiting, and forgets it so it is saved only once.</summary>
        internal bool TakeUnsavedChange()
        {
            bool hadUnsavedChange = HasUnsavedChange;
            HasUnsavedChange = false;
            return hadUnsavedChange;
        }
    }
}
