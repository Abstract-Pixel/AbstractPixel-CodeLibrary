using System.Collections.Generic;
using UnityEditor;
using Object = UnityEngine.Object;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Opens serialized objects for a page and disposes them all at once, so a rebuild leaves none open.</summary>
    internal class SerializedObjectBag
    {
        private readonly List<SerializedObject> opened = new List<SerializedObject>();

        internal int Count => opened.Count;

        public SerializedObject Open(Object _asset)
        {
            SerializedObject data = new SerializedObject(_asset);
            opened.Add(data);
            return data;
        }

        public void DisposeAll()
        {
            foreach (SerializedObject data in opened)
            {
                data.Dispose();
            }
            opened.Clear();
        }
    }
}
