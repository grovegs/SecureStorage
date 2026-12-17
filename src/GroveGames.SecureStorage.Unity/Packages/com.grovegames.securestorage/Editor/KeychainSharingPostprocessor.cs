#if UNITY_IOS
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.iOS.Xcode;

namespace GroveGames.SecureStorage.Unity.Editor
{
    internal sealed class KeychainSharingPostprocessor : IPostprocessBuildWithReport
    {
        public const string AccessGroupKey = "com.grovegames.securestorage.access-group";
        public const string AccessGroupsEntitlement = "keychain-access-groups";
        public const string AppAccessGroup = "$(AppIdentifierPrefix)$(PRODUCT_BUNDLE_IDENTIFIER)";

        private const string AccessGroupPrefix = "$(AppIdentifierPrefix)";
        private const string EntitlementsProperty = "CODE_SIGN_ENTITLEMENTS";
        private const string DefaultEntitlementsPath = "Unity-iPhone/Unity-iPhone.entitlements";

        public int callbackOrder => 1000;

        public void OnPostprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.iOS)
            {
                return;
            }

            var settings = SecureStorageSettings.GetActive();

            if (settings == null || string.IsNullOrEmpty(settings.KeychainSharingGroup))
            {
                return;
            }

            Apply(report.summary.outputPath, settings.KeychainSharingGroup);
        }

        public static void Apply(string buildPath, string group)
        {
            var accessGroup = AccessGroupPrefix + group;

            var plistPath = Path.Combine(buildPath, "Info.plist");
            var plist = new PlistDocument();
            plist.ReadFromFile(plistPath);
            plist.root.SetString(AccessGroupKey, accessGroup);
            plist.WriteToFile(plistPath);

            var projectPath = PBXProject.GetPBXProjectPath(buildPath);
            var project = new PBXProject();
            project.ReadFromFile(projectPath);
            var target = project.GetUnityMainTargetGuid();
            var entitlementsPath = project.GetBuildPropertyForAnyConfig(target, EntitlementsProperty);

            if (string.IsNullOrEmpty(entitlementsPath))
            {
                entitlementsPath = DefaultEntitlementsPath;
            }

            var entitlementsFullPath = Path.Combine(buildPath, entitlementsPath);
            var entitlements = new PlistDocument();

            if (File.Exists(entitlementsFullPath))
            {
                entitlements.ReadFromFile(entitlementsFullPath);
            }

            AddAccessGroups(entitlements.root, accessGroup);
            entitlements.WriteToFile(entitlementsFullPath);
            project.AddCapability(target, PBXCapabilityType.KeychainSharing, entitlementsPath);
            project.WriteToFile(projectPath);
        }

        public static void AddAccessGroups(PlistElementDict entitlements, string accessGroup)
        {
            var groups = new List<string> { AppAccessGroup };

            if (entitlements[AccessGroupsEntitlement] is PlistElementArray existing)
            {
                foreach (var value in existing.values)
                {
                    var name = value.AsString();

                    if (!groups.Contains(name))
                    {
                        groups.Add(name);
                    }
                }
            }

            if (!groups.Contains(accessGroup))
            {
                groups.Add(accessGroup);
            }

            var array = entitlements.CreateArray(AccessGroupsEntitlement);

            foreach (var name in groups)
            {
                array.AddString(name);
            }
        }
    }
}
#endif
