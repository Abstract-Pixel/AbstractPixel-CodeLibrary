using System;
#if ABSTRACTPIXEL_BROAUDIO
using Ami.BroAudio;
#endif

namespace AbstractPixel.Settings
{
    [Serializable]
    public class MusicVolumeSetting : AudioVolumeSetting
    {
        public MusicVolumeSetting()
        {
            exposedParameterName = "Music";
#if ABSTRACTPIXEL_BROAUDIO
            targetBroAudioType = BroAudioType.Music;
#endif
        }
    }
}
