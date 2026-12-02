using System.Collections.Generic;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>The one rule for how many history pages show inline: as many as the room allows, newest first, the current page always.</summary>
    public static class DocsTrailFit
    {
        /// <summary>
        /// _pageWidths is the width each page needs, oldest first. Pages that do not fit go behind the "N earlier" button,
        /// which needs _overflowWidth. Returns how many of the newest pages show inline (at least 1 when there are pages).
        /// </summary>
        public static int InlineCount(float _availableWidth, IReadOnlyList<float> _pageWidths, float _overflowWidth)
        {
            float used = 0f;
            int count = 0;
            for (int index = _pageWidths.Count - 1; index >= 0; index--)
            {
                bool olderPagesRemain = index > 0;
                float reserve = olderPagesRemain ? _overflowWidth : 0f;
                if (count > 0 && used + _pageWidths[index] + reserve > _availableWidth)
                {
                    break;
                }
                used += _pageWidths[index];
                count++;
            }
            return count;
        }
    }
}
