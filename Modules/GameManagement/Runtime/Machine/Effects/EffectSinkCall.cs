using System;

namespace AbstractPixel.GameManagement
{
    /// <summary>Sends effects to the sink and keeps one throwing step from stopping the machine.</summary>
    internal static class EffectSinkCall
    {
        /// <summary>Returns false when a step threw. Then nothing is remembered as applied, so the next request sends every effect again.</summary>
        public static bool TryApply(IGameEffectSink _sink, GameEffects _wanted, StateSO _top)
        {
            try
            {
                _sink.Apply(_wanted);
                return true;
            }
            catch (Exception exception)
            {
                UnityEngine.Debug.LogError($"[Game management] An effect step threw while applying the effects of {(_top == null ? "no state" : _top.name)}. The other steps ran, and the effects are sent again on the next request. Fix the code that threw, for example a HUD or input callback. {exception}");
                return false;
            }
        }
    }
}
