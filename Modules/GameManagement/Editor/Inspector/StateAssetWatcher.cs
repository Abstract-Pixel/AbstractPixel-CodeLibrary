using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>An invisible element that reports a change to any of the assets a view shows, wherever the change came from.
    /// Keep one per page or view and call <see cref="Watch"/> as often as you like: the same assets cost nothing.
    /// It disposes the serialized objects it opened when the list changes and when it leaves the panel.</summary>
    internal class StateAssetWatcher : VisualElement
    {
        private readonly Action changed;
        private readonly HashSet<Object> wanted = new HashSet<Object>();
        private readonly List<SerializedObject> opened = new List<SerializedObject>();

        public StateAssetWatcher(Action _changed)
        {
            changed = _changed;
            style.display = DisplayStyle.None;
            // Elements cannot be watched while out of a panel; the list is remembered and opened again on return.
            RegisterCallback<DetachFromPanelEvent>(_event => Close());
            RegisterCallback<AttachToPanelEvent>(_event => Open());
        }

        /// <summary>How many serialized objects are open right now. Tests read it.</summary>
        internal int OpenObjects => opened.Count;

        public void Watch(IEnumerable<Object> _assets)
        {
            HashSet<Object> next = new HashSet<Object>(_assets);
            next.RemoveWhere(_asset => _asset == null);
            if (wanted.SetEquals(next) && (opened.Count == next.Count || panel == null))
            {
                return;
            }
            wanted.Clear();
            wanted.UnionWith(next);
            Close();
            Open();
        }

        /// <summary>Stops watching and disposes everything now. The list is forgotten.</summary>
        public void Release()
        {
            wanted.Clear();
            Close();
        }

        private void Open()
        {
            if (opened.Count > 0)
            {
                return;
            }
            foreach (Object asset in wanted)
            {
                // One element per asset: an element tracks only one object.
                SerializedObject data = new SerializedObject(asset);
                opened.Add(data);
                VisualElement tracker = new VisualElement();
                Add(tracker);
                tracker.TrackSerializedObjectValue(data, _data => changed());
            }
        }

        private void Close()
        {
            Clear();
            foreach (SerializedObject data in opened)
            {
                data.Dispose();
            }
            opened.Clear();
        }
    }
}
