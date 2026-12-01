using System.Reflection;
using NUnit.Framework;
using UnityEngine.Serialization;

namespace AbstractPixel.SaveSystem.Tests
{
    public class SaveLocationTests
    {
        [Test]
        public void SaveLocation_KeepsTheV1NumbersAndAddsScene()
        {
            // Configs saved with v1 store these numbers, so Global and GameProfile must keep them.
            Assert.AreEqual(1, (int)SaveLocation.Global);
            Assert.AreEqual(2, (int)SaveLocation.GameProfile);
            Assert.AreEqual(3, (int)SaveLocation.Scene);
        }

        [Test]
        public void SaveFileDefinition_LocationReadsDataSavedAsDirectoryScope()
        {
            FieldInfo location = typeof(SaveFileDefinition).GetField(nameof(SaveFileDefinition.Location));
            FormerlySerializedAsAttribute formerName = location.GetCustomAttribute<FormerlySerializedAsAttribute>();

            Assert.AreEqual(typeof(SaveLocation), location.FieldType);
            Assert.IsNotNull(formerName, "Location needs [FormerlySerializedAs(\"DirectoryScope\")] so v1 configs keep their values.");
            Assert.AreEqual("DirectoryScope", formerName.oldName);
        }

        [Test]
        public void SaveFileDefinition_HasNoSceneSpecificFlag()
        {
            Assert.IsNull(typeof(SaveFileDefinition).GetField("IsSceneSpecific"), "Scene is now a save location, not a flag.");
        }
    }
}
