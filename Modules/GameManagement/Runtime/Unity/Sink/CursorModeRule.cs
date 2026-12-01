namespace AbstractPixel.GameManagement
{
    /// <summary>Turns a <see cref="GameCursorMode"/> into Unity's visible and locked flags.</summary>
    public static class CursorModeRule
    {
        /// <summary>True when the mode shows the cursor.</summary>
        public static bool IsVisible(GameCursorMode _mode)
        {
            return _mode == GameCursorMode.Free || _mode == GameCursorMode.LockedVisible;
        }

        /// <summary>True when the mode keeps the cursor locked to the game window.</summary>
        public static bool IsLocked(GameCursorMode _mode)
        {
            return _mode == GameCursorMode.LockedHidden || _mode == GameCursorMode.LockedVisible;
        }
    }
}
