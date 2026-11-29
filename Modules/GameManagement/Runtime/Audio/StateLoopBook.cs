using System;
using System.Collections.Generic;

namespace AbstractPixel.GameManagement
{
    /// <summary>Remembers which state started each looping sound, and stops a loop only when its own state leaves.</summary>
    /// <remarks>
    /// - A sub-state (Settings over Pause) entering or leaving never touches the loop of the state under it.
    /// - A loop that an exit sound starts belongs to no state. It stops at the next change.
    /// </remarks>
    internal class StateLoopBook
    {
        private readonly Dictionary<StateSO, List<ILoopHandle>> loopsByState = new Dictionary<StateSO, List<ILoopHandle>>();
        private readonly List<ILoopHandle> exitLoops = new List<ILoopHandle>();

        /// <param name="_playActivation">Plays the sounds of an entered state and returns the loops it started.</param>
        /// <param name="_playDeactivation">Optional. Plays the exit sounds of a state that left and returns the loops it started.</param>
        public void Update(TransitionRecord _record, Func<StateSO, IEnumerable<ILoopHandle>> _playActivation, Func<StateSO, IEnumerable<ILoopHandle>> _playDeactivation = null)
        {
            if (_record.Kind == TransitionKind.Entered)
            {
                StopAll(exitLoops);
                Own(_record.State, _playActivation(_record.State));
            }
            else if (_record.Kind == TransitionKind.Left)
            {
                StopAll(exitLoops);
                StopOwnedBy(_record.State);
                if (_playDeactivation != null)
                {
                    exitLoops.AddRange(_playDeactivation(_record.State));
                }
            }
        }

        /// <summary>Stops every loop, for example when the trigger is switched off.</summary>
        public void StopEverything()
        {
            foreach (List<ILoopHandle> loops in loopsByState.Values)
            {
                StopAll(loops);
            }
            loopsByState.Clear();
            StopAll(exitLoops);
        }

        private void Own(StateSO _state, IEnumerable<ILoopHandle> _started)
        {
            foreach (ILoopHandle loop in _started)
            {
                if (!loopsByState.TryGetValue(_state, out List<ILoopHandle> owned))
                {
                    owned = new List<ILoopHandle>();
                    loopsByState.Add(_state, owned);
                }
                owned.Add(loop);
            }
        }

        private void StopOwnedBy(StateSO _state)
        {
            if (_state == null || !loopsByState.TryGetValue(_state, out List<ILoopHandle> owned))
            {
                return;
            }
            StopAll(owned);
            loopsByState.Remove(_state);
        }

        private static void StopAll(List<ILoopHandle> _loops)
        {
            foreach (ILoopHandle loop in _loops)
            {
                if (loop.IsActive)
                {
                    loop.Stop();
                }
            }
            _loops.Clear();
        }
    }
}
