using System;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>One scene part a Setting needs and the open scene does not have yet: an Applier on a host object.</summary>
    internal class MissingPart
    {
        internal MissingPart(Type applierType, GameObject host)
        {
            ApplierType = applierType;
            Host = host;
        }

        internal Type ApplierType { get; }
        internal GameObject Host { get; }

        /// <summary>For example "FOV Setting Applier on Main Camera".</summary>
        internal string Label => ObjectNames.NicifyVariableName(ApplierType.Name) + " on " + Host.name;
    }
}
