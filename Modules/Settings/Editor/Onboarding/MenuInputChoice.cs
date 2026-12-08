namespace AbstractPixel.Settings.Editor
{
    /// <summary>What the setup asked about the menu: who opens it and which inputs it supports. All inputs start on.</summary>
    internal sealed class MenuInputChoice
    {
        /// <summary>True when game management opens and closes the menu. False: the developer's own button does.</summary>
        internal bool GameManagementOpensMenu;
        internal bool Keyboard = true;
        internal bool Controller = true;
        internal bool Mouse = true;

        internal bool AnyInput
        {
            get { return Keyboard || Controller || Mouse; }
        }
    }
}
