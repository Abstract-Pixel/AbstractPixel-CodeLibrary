using System;
#if ABSTRACTPIXEL_BROAUDIO
using Ami.BroAudio;
#endif

namespace AbstractPixel.Settings
{
    [Serializable]
    public class MasterVolumeSetting : AudioVolumeSetting
    {
        public MasterVolumeSetting()
        {
#if ABSTRACTPIXEL_BROAUDIO
            targetBroAudioType = BroAudioType.All;
#endif
        }
    }
}
