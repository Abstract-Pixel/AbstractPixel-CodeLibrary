using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Editor
{
    internal enum HierarchyBadgeKind
    {
        None,

        /// <summary>A saved script here, or its save file, has a setup problem SetupCheck found.</summary>
        SetupWrong,

        /// <summary>A Savable Bridge here is set up correctly, but nothing on it has been saved or loaded yet.</summary>
        SetUp,

        /// <summary>Something here is saved: on disk in edit mode, or written to its save file this play session.</summary>
        Saved,

        /// <summary>Something here was restored from its save file this play session, and hasn't been saved since.</summary>
        Loaded,

        /// <summary>Nothing saved on the GameObject itself, but something under it is.</summary>
        ChildrenSave
    }
}
