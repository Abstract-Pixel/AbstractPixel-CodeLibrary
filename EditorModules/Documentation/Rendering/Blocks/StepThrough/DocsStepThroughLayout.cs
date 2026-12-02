using System.Collections.Generic;
using UnityEngine;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// The geometry of a step-through stage. Chips sit on a grid; a step may never put two chips in one cell, and no two
    /// chips may touch while they slide from one step to the next. Both rules are checked here, without any drawing,
    /// so a test can prove a module's step data is clean.
    /// </summary>
    public static class DocsStepThroughLayout
    {
        public const float CellWidth = 176f;
        public const float CellHeight = 56f;
        public const float ChipWidth = 156f;
        public const float ChipHeight = 44f;
        private const int SamplesPerMove = 24;

        /// <summary>The chip's rectangle, in stage pixels, when it stands in a cell.</summary>
        public static Rect RectOfCell(float _column, float _row)
        {
            return new Rect(_column * CellWidth, _row * CellHeight, ChipWidth, ChipHeight);
        }

        /// <summary>
        /// The share of its cell's width a chip fills, 0 to 1. The stage is as wide as the page allows, so a chip's width
        /// and left edge are drawn as shares of the stage; only the proportions matter for the overlap check.
        /// </summary>
        public static float ChipWidthShare
        {
            get { return ChipWidth / CellWidth; }
        }

        /// <summary>The stage's size for these steps: every column and row any chip uses.</summary>
        public static Vector2 StageSize(IReadOnlyList<DocsStepThroughStep> _steps, IReadOnlyList<DocsStageZone> _zones = null)
        {
            int columns = 1;
            int rows = 1;
            if (_zones != null)
            {
                foreach (DocsStageZone zone in _zones)
                {
                    columns = Mathf.Max(columns, zone.Column + zone.ColumnSpan);
                    rows = Mathf.Max(rows, zone.Row + zone.RowSpan);
                }
            }
            foreach (DocsStepThroughStep step in _steps)
            {
                foreach (DocsStagePlace place in step.Places)
                {
                    columns = Mathf.Max(columns, place.Column + 1);
                    rows = Mathf.Max(rows, place.Row + 1);
                }
            }
            return new Vector2(columns * CellWidth, rows * CellHeight);
        }

        /// <summary>A sentence naming the first problem in these steps, or null when none overlaps (at rest or mid-move).</summary>
        public static string FirstOverlap(IReadOnlyList<DocsStepThroughStep> _steps)
        {
            for (int index = 0; index < _steps.Count; index++)
            {
                string clash = SharedCell(_steps[index]);
                if (clash != null)
                {
                    return "Step " + (index + 1) + ": " + clash;
                }
                if (index + 1 < _steps.Count)
                {
                    string touch = TouchWhileMoving(_steps[index], _steps[index + 1]);
                    if (touch != null)
                    {
                        return "Between step " + (index + 1) + " and " + (index + 2) + ": " + touch;
                    }
                }
            }
            return null;
        }

        private static string SharedCell(DocsStepThroughStep _step)
        {
            HashSet<string> cells = new HashSet<string>();
            foreach (DocsStagePlace place in _step.Places)
            {
                string cell = place.Column + "," + place.Row;
                if (!cells.Add(cell))
                {
                    return "two chips share the cell " + cell + ".";
                }
            }
            return null;
        }

        // Slides every chip in a straight line and tests every pair at each sample. A chip that is only in one step
        // fades in or out where it stands.
        private static string TouchWhileMoving(DocsStepThroughStep _from, DocsStepThroughStep _to)
        {
            Dictionary<string, DocsStagePlace> before = Index(_from);
            Dictionary<string, DocsStagePlace> after = Index(_to);
            HashSet<string> ids = new HashSet<string>(before.Keys);
            ids.UnionWith(after.Keys);
            for (int sample = 0; sample <= SamplesPerMove; sample++)
            {
                float progress = sample / (float)SamplesPerMove;
                List<KeyValuePair<string, Rect>> rects = new List<KeyValuePair<string, Rect>>();
                foreach (string id in ids)
                {
                    rects.Add(new KeyValuePair<string, Rect>(id, RectAt(before, after, id, progress)));
                }
                for (int first = 0; first < rects.Count; first++)
                {
                    for (int second = first + 1; second < rects.Count; second++)
                    {
                        if (rects[first].Value.Overlaps(rects[second].Value))
                        {
                            return rects[first].Key + " and " + rects[second].Key + " touch.";
                        }
                    }
                }
            }
            return null;
        }

        private static Rect RectAt(Dictionary<string, DocsStagePlace> _before, Dictionary<string, DocsStagePlace> _after, string _id, float _progress)
        {
            DocsStagePlace from;
            DocsStagePlace to;
            bool wasThere = _before.TryGetValue(_id, out from);
            bool isThere = _after.TryGetValue(_id, out to);
            if (!wasThere)
            {
                return RectOfCell(to.Column, to.Row);
            }
            if (!isThere)
            {
                return RectOfCell(from.Column, from.Row);
            }
            float column = Mathf.Lerp(from.Column, to.Column, _progress);
            float row = Mathf.Lerp(from.Row, to.Row, _progress);
            return RectOfCell(column, row);
        }

        private static Dictionary<string, DocsStagePlace> Index(DocsStepThroughStep _step)
        {
            Dictionary<string, DocsStagePlace> byId = new Dictionary<string, DocsStagePlace>();
            foreach (DocsStagePlace place in _step.Places)
            {
                byId[place.ChipId] = place;
            }
            return byId;
        }
    }
}
