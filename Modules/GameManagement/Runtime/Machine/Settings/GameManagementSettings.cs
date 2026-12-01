using System;
using UnityEngine;

namespace AbstractPixel.GameManagement
{
    /// <summary>The one game management settings asset per project.</summary>
    /// <remarks>
    /// - It can live in any folder; the Editor finds it by type and keeps it in Player Settings' Preloaded Assets,
    ///   the same method as the scene system.
    /// - Edited in Project Settings &gt; Abstract Pixel &gt; Game Management (Session 6).
    /// </remarks>
    public class GameManagementSettings : ScriptableObject
    {
        /// <summary>The folder where setup creates the settings, catalog and states.</summary>
        public const string DefaultFolder = "Assets/GameManagement";

        /// <summary>The ordered list of every state. A state higher in the list ranks higher.</summary>
        [Tooltip("The ordered list of every state.")]
        public GameStateCatalog Catalog;

        /// <summary>On: errors in the state list stop a build. Warnings never do.</summary>
        [Tooltip("Errors in the state list stop a build. Warnings never do.")]
        public bool CheckStatesBeforeBuild = true;

        /// <summary>The time scale while no state is active. Keep last is the default.</summary>
        [Tooltip("Time scale while no state is active. Keep last is the default: a scene change then cannot let loaded shared scenes run early.")]
        public NoStateTimeScale NoStateTimeScale = NoStateTimeScale.KeepLast;

        /// <summary>How many steps the journal keeps for the debugger.</summary>
        [Tooltip("How many transitions the journal keeps for the debugger.")]
        [Min(8)] public int JournalSize = 128;

        /// <summary>The input action that shows and hides the in-game debugger.</summary>
        [Tooltip("Shows and hides the in-game debugger, whatever input maps the state switches off. In the Editor, F8 works too (change it in Edit > Shortcuts).")]
        public UnityEngine.InputSystem.InputActionReference DebuggerToggleAction;

        /// <summary>Off: only the Editor and Development Builds hold the debugger. On: release builds hold it too.</summary>
        [Tooltip("Off: only the Editor and Development Builds hold the debugger. On: release builds hold it too.")]
        public bool IncludeDebuggerInReleaseBuilds;

        /// <summary>On: the watchdog warns once when the game stays different from what the top state wants.</summary>
        [Tooltip("Warns once in the console when time, the cursor, the HUD or the input maps stay different from what the top state wants for 3 seconds. Editor and Development Builds only. Old settings assets read as on.")]
        public bool WarnWhenEffectsDiffer = true;

        /// <summary>Which input actions states switch on and off. None leaves input alone.</summary>
        [Tooltip("Which input actions states switch on and off. None leaves input alone.")]
        public InputSourceKind InputSource = InputSourceKind.None;

        /// <summary>The input action asset used when the input source is Chosen Asset.</summary>
        [Tooltip("The asset used when the input source is Chosen Asset.")]
        public UnityEngine.InputSystem.InputActionAsset InputActions;
    }
}
