using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

namespace AbstractPixel.SaveSystem.Tests
{
    // A3: the public save calls stay small, so a new developer learns one call per job.
    public class PublicApiShapeTests
    {
        const BindingFlags PublicStatic = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;

        static string[] PublicMethodNames(Type type, BindingFlags flags)
        {
            return type.GetMethods(flags)
                .Where(method => !method.IsSpecialName)
                .Select(method => method.Name)
                .OrderBy(name => name)
                .ToArray();
        }

        [Test]
        public void SaveStorage_HasOneCallPerJob()
        {
            string[] expected = { "Delete", "EditSavedObject", "GetFilePath", "ReadText", "WriteText" };

            CollectionAssert.AreEqual(expected, PublicMethodNames(typeof(SaveStorage), PublicStatic));
            Assert.IsNull(typeof(SaveStorage).GetProperty("GameProfiles"), "SaveActions.GameProfiles already lists game profiles.");
        }

        [Test]
        public void SaveActions_Register_HasTwoForms()
        {
            int registerCount = typeof(SaveActions).GetMethods(PublicStatic).Count(method => method.Name == "Register");

            Assert.AreEqual(2, registerCount);
        }

        [Test]
        public void SaveActions_SaveAndReloadOfAnInspectorPick_AreNotPublic()
        {
            bool hasPublicReferenceCall = typeof(SaveActions).GetMethods(PublicStatic)
                .Any(method => method.GetParameters().Any(parameter => parameter.ParameterType == typeof(SaveFileReference)));

            Assert.IsFalse(hasPublicReferenceCall, "MonoSaveActions covers the inspector pick; code uses Save<TFile>.");
        }

        [Test]
        public void RemovedMembers_AreGone()
        {
            Assert.IsNull(typeof(SaveEventBus).GetEvent("OnSaveAllCompleted"));
            Assert.IsNull(typeof(SaveEventBus).GetEvent("OnLoadCompleted", BindingFlags.Public | BindingFlags.Static));
            Assert.IsNull(typeof(MonoSaveActions).GetMethod("Save", new[] { typeof(SaveFileReference) }));
            Assert.IsNull(typeof(SaveFileDefinition).GetField("EncryptFile"));
            CollectionAssert.AreEquivalent(new[] { "json", "txt" }, Enum.GetNames(typeof(FileExtension)));
            Assert.IsNull(typeof(SavableBridge).GetMethod("SetSaveId", BindingFlags.Public | BindingFlags.Instance));
            Assert.AreEqual(0, typeof(SaveFileReference).GetConstructors(BindingFlags.Public | BindingFlags.Instance).Length, "SaveFileReference.To<TFile>() is the only way in for code.");
        }
    }
}
