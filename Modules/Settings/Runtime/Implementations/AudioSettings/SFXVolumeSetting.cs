using System;
#if ABSTRACTPIXEL_BROAUDIO
using Ami.BroAudio;
#endif

namespace AbstractPixel.Settings
{
    [Serializable]
    public class SFXVolumeSetting : AudioVolumeSetting
    {
        public SFXVolumeSetting()
        {
            exposedParameterName = "SFX";
#if ABSTRACTPIXEL_BROAUDIO
            targetBroAudioType = BroAudioType.SFX;
#endif
        }
    }
}
