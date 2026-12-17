#if UNITY_IOS
using GroveGames.SecureStorage.Unity.Editor;
using NUnit.Framework;
using UnityEditor.iOS.Xcode;

namespace GroveGames.SecureStorage.Unity.Editor.Tests
{
    public sealed class KeychainSharingPostprocessorTests
    {
        private const string SharedGroup = "$(AppIdentifierPrefix)gs.grove.shared";

        [Test]
        public void AddAccessGroups_NoGroups_ListsTheAppGroupFirst()
        {
            var entitlements = new PlistDocument();

            KeychainSharingPostprocessor.AddAccessGroups(entitlements.root, SharedGroup);

            CollectionAssert.AreEqual(new[] { KeychainSharingPostprocessor.AppAccessGroup, SharedGroup }, ReadGroups(entitlements));
        }

        [Test]
        public void AddAccessGroups_ExistingGroups_KeepsThemAfterTheAppGroup()
        {
            var entitlements = new PlistDocument();
            var existing = entitlements.root.CreateArray(KeychainSharingPostprocessor.AccessGroupsEntitlement);
            existing.AddString("$(AppIdentifierPrefix)gs.grove.other");

            KeychainSharingPostprocessor.AddAccessGroups(entitlements.root, SharedGroup);

            CollectionAssert.AreEqual(new[] { KeychainSharingPostprocessor.AppAccessGroup, "$(AppIdentifierPrefix)gs.grove.other", SharedGroup }, ReadGroups(entitlements));
        }

        [Test]
        public void AddAccessGroups_RunTwice_AddsEachGroupOnce()
        {
            var entitlements = new PlistDocument();

            KeychainSharingPostprocessor.AddAccessGroups(entitlements.root, SharedGroup);
            KeychainSharingPostprocessor.AddAccessGroups(entitlements.root, SharedGroup);

            CollectionAssert.AreEqual(new[] { KeychainSharingPostprocessor.AppAccessGroup, SharedGroup }, ReadGroups(entitlements));
        }

        private static string[] ReadGroups(PlistDocument entitlements)
        {
            var values = entitlements.root[KeychainSharingPostprocessor.AccessGroupsEntitlement].AsArray().values;
            var groups = new string[values.Count];

            for (var i = 0; i < values.Count; i++)
            {
                groups[i] = values[i].AsString();
            }

            return groups;
        }
    }
}
#endif
