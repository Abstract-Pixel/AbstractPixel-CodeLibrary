namespace AbstractPixel.GameManagement
{
    /// <summary>Which input asset a state's map rules work on.</summary>
    public enum InputAssetChoice
    {
        /// <summary>The project's input asset from the settings (Project-wide actions or the chosen asset).</summary>
        ProjectDefault,
        /// <summary>The asset dragged into the state.</summary>
        Own,
    }
}
