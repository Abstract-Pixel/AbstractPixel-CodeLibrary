using System.Collections.Generic;
using System.Linq;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>The rules that must hold whatever the player does. Each check returns null when it holds, or a sentence that says what broke.</summary>
    public static class MachineInvariants
    {
        /// <summary>(b) A sub-state is on the stack only above one of its parents, and the bottom state is a main state.</summary>
        public static string SubStatesSitOnParents(IReadOnlyList<StateSO> _stack)
        {
            for (int i = 0; i < _stack.Count; i++)
            {
                StateSO state = _stack[i];
                if (i == 0 && state.Parents.Count > 0)
                {
                    return $"The sub-state '{state.name}' is at the bottom of the stack, with no parent under it. Stack: {Describe(_stack)}.";
                }
                if (i > 0 && !state.Parents.Contains(_stack[i - 1]))
                {
                    return $"'{state.name}' sits above '{_stack[i - 1].name}', which is not one of its parents. Stack: {Describe(_stack)}.";
                }
            }
            return null;
        }

        /// <summary>(c) The effects the game sees equal what the stack wants. A "keep" field in the wanted effects may be anything.</summary>
        public static string AppliedEffectsMatchStack(IReadOnlyList<StateSO> _stack, NoStateTimeScale _noStateTime, EffectWorld _world, GameEffects _machineApplied)
        {
            GameEffects wanted = StateEffectResolver.Resolve(_stack, _noStateTime);
            string problem = Differs("time scale", wanted.TimeScale, _world.TimeScale, _machineApplied.TimeScale)
                ?? Differs("cursor", wanted.Cursor, _world.Cursor, _machineApplied.Cursor)
                ?? Differs("HUD", wanted.HudVisible, _world.HudVisible, _machineApplied.HudVisible);
            return problem == null ? null : $"{problem} Stack: {Describe(_stack)}.";
        }

        /// <summary>(d) A refused request changed nothing: not the stack, not the effects the sink received.</summary>
        public static string RefusalChangedNothing(TransitionRecord _refusal, IReadOnlyList<StateSO> _stackNow, IReadOnlyList<StateSO> _stackBeforeRecord, int _sinkCallsNow, int _sinkCallsBeforeRecord)
        {
            if (!_stackNow.SequenceEqual(_stackBeforeRecord) || !_refusal.StackBefore.SequenceEqual(_stackBeforeRecord) || !_refusal.StackAfter.SequenceEqual(_stackBeforeRecord))
            {
                return $"A refusal of '{Name(_refusal.State)}' changed the stack. It was {Describe(_stackBeforeRecord)} and is now {Describe(_stackNow)}.";
            }
            if (_sinkCallsNow != _sinkCallsBeforeRecord || !_refusal.EffectsBefore.Equals(_refusal.EffectsAfter))
            {
                return $"A refusal of '{Name(_refusal.State)}' changed the effects ({_sinkCallsNow - _sinkCallsBeforeRecord} calls to the effect sink).";
            }
            return null;
        }

        /// <summary>(d) When the machine refused the requested state, it did nothing else in the same step: no state closed, none entered, nothing applied.</summary>
        /// <remarks>
        /// - Needed because <see cref="RefusalChangedNothing"/> compares with the last record, and a hidden change adds a record of its own.
        /// - A refusal of another state in the same step is fine: it is a kept request that came back after the requested state was accepted.
        /// </remarks>
        public static string RefusedRequestDidNothingElse(IReadOnlyList<TransitionRecord> _recordsOfStep, StateSO _requested)
        {
            TransitionRecord other = _recordsOfStep.FirstOrDefault(_record => _record.Kind != TransitionKind.Refused);
            if (other == null || !_recordsOfStep.Any(_record => _record.Kind == TransitionKind.Refused && _record.State == _requested))
            {
                return null;
            }
            return $"A refused request also made the machine do '{other.Kind}' on '{Name(other.State)}' in the same step. A refusal must do nothing else. Records of the step: {string.Join(", ", _recordsOfStep.Select(_record => $"{_record.Kind}({Name(_record.State)})"))}.";
        }

        /// <summary>(e) The journal never holds more records than its size, and its records stay in time order.</summary>
        public static string JournalStaysWithinSize(TransitionJournal _journal, int _size)
        {
            List<TransitionRecord> records = _journal.Records.ToList();
            if (records.Count > _size)
            {
                return $"The journal holds {records.Count} records, but its size is {_size}.";
            }
            for (int i = 1; i < records.Count; i++)
            {
                if (records[i].Time < records[i - 1].Time)
                {
                    return $"The journal is out of order: record {i} is older than record {i - 1}.";
                }
            }
            return null;
        }

        private static string Differs<T>(string _what, T? _wanted, T? _seenByGame, T? _kept) where T : struct
        {
            if (!_wanted.HasValue)
            {
                return null;
            }
            if (!_wanted.Equals(_seenByGame))
            {
                return $"The stack wants {_what} {_wanted}, but the game has {Show(_seenByGame)}.";
            }
            if (!_wanted.Equals(_kept))
            {
                return $"The stack wants {_what} {_wanted}, but the machine says it applied {Show(_kept)}.";
            }
            return null;
        }

        private static string Show<T>(T? _value) where T : struct
        {
            return _value.HasValue ? _value.Value.ToString() : "nothing";
        }

        private static string Name(StateSO _state)
        {
            return _state == null ? "null" : _state.name;
        }

        public static string Describe(IReadOnlyList<StateSO> _stack)
        {
            return _stack.Count == 0 ? "(empty)" : string.Join(" > ", _stack.Select(_state => _state.name));
        }
    }
}
