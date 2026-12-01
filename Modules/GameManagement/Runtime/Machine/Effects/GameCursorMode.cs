using System;
using System.Collections.Generic;
using UnityEngine;

namespace AbstractPixel.GameManagement
{
    /// <summary>The cursor while a state is on top. Replaces the old two cursor bools.</summary>
    public enum GameCursorMode
    {
        /// <summary>The cursor is visible and can leave the window.</summary>
        Free,
        /// <summary>The cursor is hidden and locked to the window. Use it for play.</summary>
        LockedHidden,
        /// <summary>The cursor is visible but locked to the middle of the window.</summary>
        LockedVisible,
        /// <summary>The cursor is hidden but can leave the window.</summary>
        FreeHidden
    }
}
