#if ABSTRACTPIXEL_CINEMACHINE
using System.Collections.Generic;
using Unity.Cinemachine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Remembers the Gain each Cinemachine Impulse Listener was designed with, and sets every listener to that Gain
    /// times the Camera Shake strength.
    /// </summary>
    internal sealed class ImpulseListenerGains
    {
        private readonly Dictionary<CinemachineImpulseListener, float> designedGains = new Dictionary<CinemachineImpulseListener, float>();

        internal void ApplyToAll(float shakeStrength)
        {
            ForgetDestroyedListeners();
            // Cinemachine's own list of enabled cameras. A camera turning on later raises CameraActivatedEvent.
            for (int index = 0; index < CinemachineCore.VirtualCameraCount; index++)
            {
                CinemachineVirtualCameraBase virtualCamera = CinemachineCore.GetVirtualCamera(index);
                if (virtualCamera != null && virtualCamera.TryGetComponent(out CinemachineImpulseListener listener))
                {
                    ApplyTo(listener, shakeStrength);
                }
            }
        }

        private void ApplyTo(CinemachineImpulseListener listener, float shakeStrength)
        {
            if (designedGains.TryGetValue(listener, out float designedGain) == false)
            {
                designedGain = listener.Gain;
                designedGains.Add(listener, designedGain);
            }
            listener.Gain = CameraShakeMath.ScaledGain(designedGain, shakeStrength);
        }

        private void ForgetDestroyedListeners()
        {
            List<CinemachineImpulseListener> destroyed = new List<CinemachineImpulseListener>();
            foreach (CinemachineImpulseListener listener in designedGains.Keys)
            {
                if (listener == null)
                {
                    destroyed.Add(listener);
                }
            }
            foreach (CinemachineImpulseListener listener in destroyed)
            {
                designedGains.Remove(listener);
            }
        }
    }
}
#endif
