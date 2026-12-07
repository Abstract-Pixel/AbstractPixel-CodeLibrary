using System;
#if ABSTRACTPIXEL_BROAUDIO
using Ami.BroAudio;
#endif

namespace AbstractPixel.Settings
{
    [Serializable]
    public class UIVolumeSetting : AudioVolumeSetting
    {
        public UIVolumeSetting()
        {
            exposedParameterName = "UI";
#if ABSTRACTPIXEL_BROAUDIO
            targetBroAudioType = BroAudioType.UI;
#endif
        }
    }
}
