using UnityEngine;

namespace AbstractPixel.GameManagement
{
    /// <summary>After a script reload during Play the machine and its stack are gone. This sets the world to what an empty stack wants and says what happened.</summary>
    /// <remarks>
    /// - The stack is not restored. The game continues when code requests a state again.
    /// - With "No state time scale" on Keep last, time stays where it was, and the message says so.
    /// </remarks>
    internal static class GameStateReloadRecovery
    {
        internal static void Run(IGameEffectSink _sink, GameManagementSettings _settings)
        {
            NoStateTimeScale noStateTime = _settings == null ? NoStateTimeScale.KeepLast : _settings.NoStateTimeScale;
            GameEffects emptyStackWants = StateEffectResolver.Resolve(new StateSO[0], noStateTime);
            _sink.Apply(emptyStackWants);
            string timeText = emptyStackWants.TimeScale.HasValue ? $"Time is set to {emptyStackWants.TimeScale.Value}." : $"Time stays at {Time.timeScale} (No State Time Scale is Keep Last).";
            Debug.LogWarning($"[Game management] A script reload during Play happened, so the state stack was lost and no state is active. The cursor, HUD and input maps are set to what 'no state' wants. {timeText} Request a state again to continue, for example by restarting the scene or pressing the key that starts play.");
        }
    }
}
