using System;
using UnityEngine;

namespace AbstractPixel.SaveSystem
{
    /// <summary>
    /// A save file picked in the inspector from a dropdown of the config's save file list. It stores the save file
    /// class's full name, the same name the list's rows are found by. In code, write <c>SaveFileReference.To&lt;GameSaveFiles.Ghosts&gt;()</c>.
    /// </summary>
    [Serializable]
    public struct SaveFileReference
    {
        [SerializeField] string classFullName;

        /// <summary>The picked save file class's full name, such as "GameSaveFiles+Ghosts".</summary>
        public string ClassFullName => SaveFileDefinition.CurrentClassName(classFullName);

        /// <summary>True when a save file is picked.</summary>
        public bool IsSet => !string.IsNullOrEmpty(classFullName);

        /// <summary>Points at a save file by its class's full name. Game code uses <see cref="To{TFile}"/>, which a typo cannot break.</summary>
        internal SaveFileReference(string saveFileClassFullName)
        {
            classFullName = saveFileClassFullName;
        }

        /// <summary>Points at a save file class. <example><c>SaveFileReference.To&lt;SaveFiles.Settings&gt;()</c></example></summary>
        public static SaveFileReference To<TFile>() where TFile : ISaveFile
        {
            return new SaveFileReference(typeof(TFile).FullName);
        }
    }
}
