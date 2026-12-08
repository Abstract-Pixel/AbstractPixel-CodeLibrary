namespace AbstractPixel.Settings
{
    /// <summary>What the Settings Menu Opener does with your open button while the menu is showing.</summary>
    public enum OpenButtonWhileOpen
    {
        /// <summary>The button stays as it is.</summary>
        Nothing = 0,

        /// <summary>The button itself is hidden, and shown again when the menu closes.</summary>
        HideButton = 1,

        /// <summary>A chosen object (for example the button's whole Canvas) is hidden, and shown again when the menu closes.</summary>
        HideObject = 2
    }
}
