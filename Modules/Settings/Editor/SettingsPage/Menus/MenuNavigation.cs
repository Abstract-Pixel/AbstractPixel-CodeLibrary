namespace AbstractPixel.Settings.Editor
{
    /// <summary>How a Settings menu can be moved with arrows, D-pad and stick.</summary>
    internal enum MenuNavigation
    {
        /// <summary>The menu has AutoSpatialNavigation. This is the one to have.</summary>
        Spatial,

        /// <summary>The menu only has the retired AutoVerticalNavigation. It still works, but Fix navigation adds the new one.</summary>
        OlderOnly,

        /// <summary>The menu has no navigation script, so a controller cannot use it.</summary>
        None
    }
}
