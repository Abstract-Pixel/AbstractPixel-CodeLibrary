using AbstractPixel.Settings.Editor;
using System;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    [Serializable]
    public class SliderDisplayTextTests
    {
        [Test]
        public void StoredOneShowsHundred()
        {
            Assert.AreEqual("100", SliderDisplayText.For(new Vector2(0f, 1f), new Vector2(0f, 100f), 1f));
        }

        [Test]
        public void MiddleShowsMiddle()
        {
            Assert.AreEqual("50", SliderDisplayText.For(new Vector2(0.5f, 1.5f), new Vector2(0f, 100f), 1f));
        }
    }
}
