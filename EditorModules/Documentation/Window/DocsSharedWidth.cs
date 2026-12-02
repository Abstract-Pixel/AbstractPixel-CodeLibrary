using System;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>One width shared by the history row and the "On this page" rail, so their left edges line up. Dragging either one moves both.</summary>
    /// <remarks>The width is kept in EditorPrefs, so it survives reloads and new windows.</remarks>
    public static class DocsSharedWidth
    {
        public const float MinWidth = 260f;
        public const float MaxWidth = 600f;
        public const float DefaultWidth = 420f;
        private const string WidthKey = "AbstractPixel.Docs.SharedWidth";

        /// <summary>Raised after the width changes. Every window that shows the row or the rail listens.</summary>
        public static event Action Changed;

        public static float Value
        {
            get { return Mathf.Clamp(EditorPrefs.GetFloat(WidthKey, DefaultWidth), MinWidth, MaxWidth); }
        }

        /// <summary>Applies the width while dragging, without saving it.</summary>
        public static void Preview(float _width)
        {
            previewWidth = Mathf.Clamp(_width, MinWidth, MaxWidth);
            hasPreview = true;
            Changed?.Invoke();
        }

        /// <summary>The width to draw now: the dragged width while dragging, else the saved one.</summary>
        public static float Current
        {
            get { return hasPreview ? previewWidth : Value; }
        }

        /// <summary>Saves the dragged width.</summary>
        public static void Commit()
        {
            if (!hasPreview)
            {
                return;
            }
            EditorPrefs.SetFloat(WidthKey, previewWidth);
            hasPreview = false;
            Changed?.Invoke();
        }

        private static float previewWidth;
        private static bool hasPreview;
    }
}
