using System;
using System.Collections.Generic;
using Ami.BroAudio;
using Ami.BroAudio.Data;
using UnityEngine;

namespace AbstractPixel.GameManagement
{
    /// <summary>Plays BroAudio sounds when a state enters or leaves. A looping sound stops when the state that started it leaves.</summary>
    [AddComponentMenu("AbstractPixel/Game Management/Game State Audio Trigger")]
    public class GameStateAudioTrigger : MonoBehaviour
    {
        [Serializable]
        public class StateAudioEntry
        {
            public StateSO State;

            [Tooltip("Optional sounds played together on activation, such as an entrance cue and a loop.")]
            public List<SoundID> ActivationSounds = new List<SoundID>();

            [Tooltip("Optional sounds played on deactivation. Leave empty when no exit sound is needed.")]
            public List<SoundID> DeactivationSounds = new List<SoundID>();
        }

        [SerializeField] private List<StateAudioEntry> stateAudio = new List<StateAudioEntry>();
        private readonly StateLoopBook loops = new StateLoopBook();

        // Tests only: stands in for BroAudio, so a loop can be checked in a project that has no BroAudio sound.
        internal Func<StateSO, IEnumerable<ILoopHandle>> ActivationSoundsForTest;

        private void OnEnable()
        {
            GameStates.Changed += HandleGameStatesChanged;

            StateSO currentState = GameStates.Top;
            if (currentState != null)
            {
                HandleStateRegistered(new TransitionRecord { Kind = TransitionKind.Entered, State = currentState });
            }
        }

        private void OnDisable()
        {
            GameStates.Changed -= HandleGameStatesChanged;
            loops.StopEverything();
        }

        private void HandleGameStatesChanged(TransitionRecord _record)
        {
            if (_record.Kind == TransitionKind.Entered)
            {
                HandleStateRegistered(_record);
            }
            else if (_record.Kind == TransitionKind.Left)
            {
                loops.Update(_record, PlayActivationSounds, PlayDeactivationSounds);
            }
        }

        private void HandleStateRegistered(TransitionRecord _record)
        {
            // A nested state change can supersede this registration before our listener runs.
            if (!GameStates.IsActive(_record.State))
            {
                return;
            }
            loops.Update(_record, PlayActivationSounds);
        }

        private IEnumerable<ILoopHandle> PlayActivationSounds(StateSO _state)
        {
            if (ActivationSoundsForTest != null)
            {
                return ActivationSoundsForTest(_state);
            }
            StateAudioEntry entry = FindEntry(_state);
            return entry == null ? new List<ILoopHandle>() : PlaySounds(entry.ActivationSounds);
        }

        private IEnumerable<ILoopHandle> PlayDeactivationSounds(StateSO _state)
        {
            StateAudioEntry entry = FindEntry(_state);
            return entry == null ? new List<ILoopHandle>() : PlaySounds(entry.DeactivationSounds);
        }

        private StateAudioEntry FindEntry(StateSO state)
        {
            if (state == null || stateAudio == null)
            {
                return null;
            }

            foreach (StateAudioEntry entry in stateAudio)
            {
                if (entry != null && entry.State == state)
                {
                    return entry;
                }
            }

            return null;
        }

        private List<ILoopHandle> PlaySounds(List<SoundID> sounds)
        {
            List<ILoopHandle> started = new List<ILoopHandle>();
            if (sounds == null)
            {
                return started;
            }

            foreach (SoundID sound in sounds)
            {
                if (!sound.IsValid())
                {
                    continue;
                }

                bool isLooping = BroAudio.TryGetEntityInfo(sound, out IReadOnlyAudioEntity info)
                    && info is IAudioEntity entity && entity.HasLoop(out _, out _);
                IAudioPlayer player = BroAudio.Play(sound);
                if (isLooping && player != null && player.IsActive)
                {
                    started.Add(new BroAudioLoop(player));
                }
            }

            return started;
        }

        private class BroAudioLoop : ILoopHandle
        {
            private readonly IAudioPlayer player;

            public BroAudioLoop(IAudioPlayer _player)
            {
                player = _player;
            }

            public bool IsActive
            {
                get { return player.IsActive; }
            }

            public void Stop()
            {
                player.Stop();
            }
        }
    }
}
