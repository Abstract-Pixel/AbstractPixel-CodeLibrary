using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>A project with no game management settings of its own must not run game management, even though a package sample ships some.</summary>
    public class PackageFallbackTests
    {
        private Object[] preloadedBefore;

        [SetUp]
        public void SetUp()
        {
            preloadedBefore = PlayerSettings.GetPreloadedAssets();
            PlayerSettings.SetPreloadedAssets(new Object[0]);
        }

        [TearDown]
        public void TearDown()
        {
            PlayerSettings.SetPreloadedAssets(preloadedBefore);
        }

        [Test]
        public void ScenePaths_InsideAssets_AreNotPackageScenes()
        {
            Assert.IsFalse(GameManagementSettingsAssets.AnyPackagePath(new[] { "Assets/Scenes/SampleScene.unity", string.Empty }));
        }

        [Test]
        public void AScenePathInAPackage_CountsAsAPackageScene()
        {
            Assert.IsTrue(GameManagementSettingsAssets.AnyPackagePath(new[] { "Assets/Scenes/SampleScene.unity", "Packages/com.abstractpixel.library/Modules/GameManagement/Samples/01 Minimal Game/Scenes/Minimal Game.unity" }));
        }

        [Test]
        public void NoOpenScenes_AreNotPackageScenes()
        {
            Assert.IsFalse(GameManagementSettingsAssets.AnyPackagePath(new string[0]));
        }

        [Test]
        public void ProjectWithoutSettings_AndWithNoSampleSceneOpen_FindsNothing()
        {
            if (GameManagementSettingsAssets.FindProjectSettings() != null)
            {
                Assert.Ignore("This project has its own game management settings, so the fallback is not in play.");
            }
            if (GameManagementSettingsAssets.AnyPackagePath(OpenScenePaths()))
            {
                Assert.Ignore("A package scene is open, so the sample fallback is allowed.");
            }

            Assert.IsNull(GameManagementSettingsAssets.Find());
        }

        [Test]
        public void WhenTheEditorLookupFindsNothing_TheRuntimeSourceDoesNotSearchLoadedAssets()
        {
            System.Func<GameManagementSettings> before = GameManagementSettingsSource.EditorLookup;
            GameManagementSettingsSource.EditorLookup = () => null;
            try
            {
                Assert.IsNull(GameManagementSettingsSource.Find());
            }
            finally
            {
                GameManagementSettingsSource.EditorLookup = before;
            }
        }

        private static string[] OpenScenePaths()
        {
            string[] paths = new string[UnityEngine.SceneManagement.SceneManager.sceneCount];
            for (int index = 0; index < paths.Length; index++)
            {
                paths[index] = UnityEngine.SceneManagement.SceneManager.GetSceneAt(index).path;
            }
            return paths;
        }
    }
}
