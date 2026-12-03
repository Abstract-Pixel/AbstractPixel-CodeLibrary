using System;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>The saved width of one resizable docs panel. Each panel has its own, so resizing one never moves another.</summary>
    /// <remarks>The width is kept in EditorPrefs, so it survives reloads and new windows.</remarks>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public class DocsPanelWidth
    {
        /// <summary>The width of the history row in the toolbar.</summary>
        public static readonly DocsPanelWidth History = new DocsPanelWidth("AbstractPixel.Docs.HistoryWidth", 260f, 600f, 420f);

        /// <summary>The width of the "On this page" panel.</summary>
        public static readonly DocsPanelWidth Rail = new DocsPanelWidth("AbstractPixel.Docs.RailWidth", 200f, 600f, 300f);

        /// <summary>Raised after this width changes. Every window that shows the panel listens.</summary>
        public event Action Changed;

        private readonly string key;
        private readonly float minWidth;
        private readonly float maxWidth;
        private readonly float defaultWidth;
        private float previewWidth;
        private bool hasPreview;

        private DocsPanelWidth(string _key, float _min, float _max, float _default)
        {
            key = _key;
            minWidth = _min;
            maxWidth = _max;
            defaultWidth = _default;
        }

        /// <summary>The width to draw now: the dragged width while dragging, else the saved one.</summary>
        public float Current
        {
            get { return hasPreview ? previewWidth : Mathf.Clamp(EditorPrefs.GetFloat(key, defaultWidth), minWidth, maxWidth); }
        }

        /// <summary>Applies the width while dragging, without saving it.</summary>
        public void Preview(float _width)
        {
            previewWidth = Mathf.Clamp(_width, minWidth, maxWidth);
            hasPreview = true;
            Changed?.Invoke();
        }

        /// <summary>Saves the dragged width.</summary>
        public void Commit()
        {
            if (!hasPreview)
            {
                return;
            }
            EditorPrefs.SetFloat(key, previewWidth);
            hasPreview = false;
            Changed?.Invoke();
        }
    }
}
