using System;
using NUnit.Framework;
using AbstractPixel.Settings.Editor;

namespace AbstractPixel.Settings.Tests
{
    [Serializable]
    public class BroAudioDefineTests
    {
        [Test]
        public void AssetsCopyNeedsDefine()
        {
            Assert.IsTrue(BroAudioDefine.NeedsDefine(new[] { "Assets/BroAudio/Runtime/Core.cs" }));
        }

        [Test]
        public void PackageCopyNeedsNone()
        {
            Assert.IsFalse(BroAudioDefine.NeedsDefine(new[] { "Packages/com.ami.broaudio/Runtime/Core.cs" }));
        }

        [Test]
        public void NoSourcesNeedsNone()
        {
            Assert.IsFalse(BroAudioDefine.NeedsDefine(new string[0]));
        }

        [Test]
        public void DefineIsAddedOnce()
        {
            string once = BroAudioDefine.WithDefine("FOO", true);
            string twice = BroAudioDefine.WithDefine(once, true);

            Assert.AreEqual("FOO;ABSTRACTPIXEL_BROAUDIO", twice);
        }

        [Test]
        public void DefineIsRemovedAlone()
        {
            Assert.AreEqual("FOO;BAR", BroAudioDefine.WithDefine("FOO;ABSTRACTPIXEL_BROAUDIO;BAR", false));
        }
    }
}
