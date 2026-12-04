using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The numbers behind the range control: lowest, highest and the Default between them.
    /// Every change returns a new range in which the Default is still inside, snapped to whole numbers when asked.
    /// </summary>
    internal readonly struct RangeWithDefault
    {
        public float Lowest { get; }
        public float Highest { get; }
        public float Default { get; }
        public bool IsWholeNumbers { get; }

        // True when the last change pushed the Default to stay inside the range, so the page can say so.
        public bool DefaultWasMoved { get; }

        public RangeWithDefault(float lowest, float highest, float defaultValue, bool isWholeNumbers)
        {
            Lowest = lowest;
            Highest = highest;
            Default = defaultValue;
            IsWholeNumbers = isWholeNumbers;
            DefaultWasMoved = false;
        }

        private RangeWithDefault(RangeWithDefault values, bool defaultWasMoved)
        {
            Lowest = values.Lowest;
            Highest = values.Highest;
            Default = values.Default;
            IsWholeNumbers = values.IsWholeNumbers;
            DefaultWasMoved = defaultWasMoved;
        }

        /// <summary>Where the Default marker sits on the bar: 0 at the lowest end, 1 at the highest.</summary>
        public float DefaultShare
        {
            get
            {
                if (Highest <= Lowest)
                {
                    return 0f;
                }
                return Mathf.InverseLerp(Lowest, Highest, Default);
            }
        }

        public RangeWithDefault WithLowest(float lowest)
        {
            float snappedLowest = Mathf.Min(Snap(lowest), Highest);
            return Build(snappedLowest, Highest, Default);
        }

        public RangeWithDefault WithHighest(float highest)
        {
            float snappedHighest = Mathf.Max(Snap(highest), Lowest);
            return Build(Lowest, snappedHighest, Default);
        }

        public RangeWithDefault WithDefault(float defaultValue)
        {
            RangeWithDefault result = Build(Lowest, Highest, defaultValue);
            // Dragging the marker past an end is the developer's own move, not something to warn about.
            return new RangeWithDefault(result, false);
        }

        public RangeWithDefault DefaultAtShare(float share)
        {
            return WithDefault(Mathf.Lerp(Lowest, Highest, Mathf.Clamp01(share)));
        }

        private RangeWithDefault Build(float lowest, float highest, float wantedDefault)
        {
            float keptDefault = Mathf.Clamp(Snap(wantedDefault), lowest, highest);
            bool wasMoved = !Mathf.Approximately(keptDefault, Snap(wantedDefault));
            return new RangeWithDefault(new RangeWithDefault(lowest, highest, keptDefault, IsWholeNumbers), wasMoved);
        }

        private float Snap(float value)
        {
            if (!IsWholeNumbers)
            {
                return value;
            }
            return Mathf.Round(value);
        }
    }
}
