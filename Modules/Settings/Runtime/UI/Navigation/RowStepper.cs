namespace AbstractPixel.Settings
{
    /// <summary>
    /// Picks the next row index when moving up or down a list. At either end it wraps to the other end, or stays put when
    /// wrapping is off. Has no Unity dependency so the rules can be tested without a scene.
    /// </summary>
    public static class RowStepper
    {
        /// <param name="_step">+1 for the next row down, -1 for the next row up.</param>
        public static int NextIndex(int _currentIndex, int _rowCount, int _step, bool _wrapAround)
        {
            if (_rowCount <= 0)
            {
                return -1;
            }

            int target = _currentIndex + _step;
            if (target >= 0 && target < _rowCount)
            {
                return target;
            }

            if (_wrapAround == false)
            {
                return _currentIndex;
            }

            if (target < 0)
            {
                return _rowCount - 1;
            }
            return 0;
        }
    }
}
