namespace AbstractPixel.GameManagement
{
    /// <summary>Which input actions the machine switches. None leaves input alone.</summary>
    public enum InputSourceKind
    {
        /// <summary>Leave input alone.</summary>
        None,
        /// <summary>Use the Input System project-wide actions.</summary>
        ProjectWideActions,
        /// <summary>Use the asset set in the settings as Input Actions.</summary>
        ChosenAsset
    }
}
