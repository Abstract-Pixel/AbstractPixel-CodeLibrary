using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Editor
{
    internal readonly struct HierarchyBadgeInfo
    {
        public readonly HierarchyBadgeKind Kind;
        public readonly string Tooltip;

        public HierarchyBadgeInfo(HierarchyBadgeKind kind, string tooltip)
        {
            Kind = kind;
            Tooltip = tooltip;
        }
    }
}
