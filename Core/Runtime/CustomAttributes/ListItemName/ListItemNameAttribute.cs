using System;
using UnityEngine;

namespace AbstractPixel.Core
{
    /// <summary>
    /// Put on a list or array field so each item is labelled "[1] Low", "[2] Medium" … in the Inspector instead of
    /// "Element 0". The name comes from a string list beside it (same position); with no name the label is "[n]".
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
    public class ListItemNameAttribute : PropertyAttribute
    {
        /// <summary>The serialized name of the string list that holds the item names, on the same object.</summary>
        public string NamesField { get; private set; }

        public ListItemNameAttribute(string _namesField)
        {
            NamesField = _namesField;
        }
    }
}
