using GroveGames.SecureStorage.Unity.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build.Profile;

namespace GroveGames.SecureStorage.Unity.Editor.Tests
{
    public sealed class SecureStorageSettingsTests
    {
        private BuildProfile _profile;

        [SetUp]
        public void SetUp()
        {
            _profile = BuildProfile.CreateBuildProfile(BuildProfile.GetInstalledPlatformModules()[0].platformGuid, "SecureStorageSettingsTests", null);
        }

        [TearDown]
        public void TearDown()
        {
            AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(_profile));
        }

        [Test]
        public void GetOverride_NewProfile_ReturnsNull()
        {
            Assert.IsTrue(SecureStorageSettings.GetOverride(_profile) == null);
        }

        [Test]
        public void AddOverride_Profile_StoresACopyOfTheSettingsInTheProfile()
        {
            var settings = SecureStorageSettings.GetOrCreate();

            var profileSettings = SecureStorageSettings.AddOverride(_profile);

            Assert.AreNotSame(settings, profileSettings);
            Assert.AreSame(profileSettings, SecureStorageSettings.GetOverride(_profile));
            Assert.AreEqual(settings.KeychainSharingGroup, profileSettings.KeychainSharingGroup);
            Assert.AreEqual(AssetDatabase.GetAssetPath(_profile), AssetDatabase.GetAssetPath(profileSettings));
        }

        [Test]
        public void RemoveOverride_ProfileWithOverride_LeavesNone()
        {
            SecureStorageSettings.AddOverride(_profile);

            SecureStorageSettings.RemoveOverride(_profile);

            Assert.IsTrue(SecureStorageSettings.GetOverride(_profile) == null);
        }
    }
}
