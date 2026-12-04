using System;
#if ABSTRACTPIXEL_BROAUDIO
using Ami.BroAudio;
#endif

namespace AbstractPixel.Settings
{
    [Serializable]
    public class AmbienceVolumeSetting : AudioVolumeSetting
    {
        public AmbienceVolumeSetting()
        {
#if ABSTRACTPIXEL_BROAUDIO
            targetBroAudioType = BroAudioType.Ambience;
#endif
        }
    }
}
