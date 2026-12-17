using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace GroveGames.SecureStorage.Unity.Editor
{
    internal static class SecureStorageSettingsProvider
    {
        [SettingsProvider]
        public static SettingsProvider CreateProvider()
        {
            return new SettingsProvider("Project/GroveGames/SecureStorage", SettingsScope.Project)
            {
                label = "SecureStorage",
                activateHandler = (searchContext, rootElement) =>
                {
                    var settings = SecureStorageSettings.GetOrCreate();

                    var container = new VisualElement
                    {
                        style =
                        {
                            paddingLeft = 10,
                            paddingRight = 10,
                            paddingTop = 10,
                            paddingBottom = 10
                        }
                    };

                    container.Add(CreateHeading("SecureStorage Settings", 19));

                    var assetField = new ObjectField("Settings Asset")
                    {
                        objectType = typeof(SecureStorageSettings),
                        value = settings,
                        style = { marginBottom = 10 }
                    };
                    assetField.SetEnabled(false);
                    container.Add(assetField);

                    container.Add(CreateFields(settings));
                    container.Add(new HelpBox("UnitySharedSecureStorage keeps its values in this Keychain access group on iOS, so every app of the same Apple team that sets the same group reads the same values. The iOS build adds the group to the app's entitlements. Leave it empty to keep shared values in the app's own Keychain. Android has no store shared between apps, so there UnitySharedSecureStorage uses the app's own store.", HelpBoxMessageType.Info));

                    var heading = CreateHeading("Build Profile Overrides", 14);
                    heading.style.marginTop = 16;
                    container.Add(heading);
                    container.Add(new HelpBox("A build made with a profile uses that profile's override in place of the settings above, so a development profile can share values only with other development builds.", HelpBoxMessageType.Info));

                    var overrides = new VisualElement();
                    container.Add(overrides);
                    RefreshOverrides(overrides);

                    rootElement.Add(container);
                },
                keywords = new HashSet<string>(new[] { "SecureStorage", "Keychain", "Sharing", "Access Group", "Build Profile", "Override", "Grove Games" })
            };
        }

        private static Label CreateHeading(string text, int fontSize)
        {
            return new Label(text)
            {
                style =
                {
                    fontSize = fontSize,
                    unityFontStyleAndWeight = FontStyle.Bold,
                    marginBottom = 10
                }
            };
        }

        private static VisualElement CreateFields(SecureStorageSettings settings)
        {
            var serializedObject = new SerializedObject(settings);
            var fields = new VisualElement();
            fields.Add(new PropertyField(serializedObject.FindProperty("_keychainSharingGroup"), "Keychain Sharing Group"));
            fields.Bind(serializedObject);
            return fields;
        }

        private static void RefreshOverrides(VisualElement overrides)
        {
            overrides.Clear();
            var guids = AssetDatabase.FindAssets("t:" + nameof(BuildProfile));

            if (guids.Length == 0)
            {
                overrides.Add(new HelpBox("This project has no build profiles.", HelpBoxMessageType.None));
                return;
            }

            var active = BuildProfile.GetActiveBuildProfile();

            foreach (var guid in guids)
            {
                var profile = AssetDatabase.LoadAssetAtPath<BuildProfile>(AssetDatabase.GUIDToAssetPath(guid));

                if (profile == null)
                {
                    continue;
                }

                var foldout = new Foldout
                {
                    text = profile == active ? profile.name + " (active)" : profile.name,
                    value = true,
                    style = { marginBottom = 6 }
                };
                var profileSettings = SecureStorageSettings.GetOverride(profile);

                if (profileSettings == null)
                {
                    foldout.Add(new Button(() =>
                    {
                        SecureStorageSettings.AddOverride(profile);
                        RefreshOverrides(overrides);
                    })
                    {
                        text = "Add Override",
                        style = { alignSelf = Align.FlexStart }
                    });
                }
                else
                {
                    foldout.Add(CreateFields(profileSettings));
                    foldout.Add(new Button(() =>
                    {
                        SecureStorageSettings.RemoveOverride(profile);
                        RefreshOverrides(overrides);
                    })
                    {
                        text = "Remove Override",
                        style = { alignSelf = Align.FlexStart }
                    });
                }

                overrides.Add(foldout);
            }
        }
    }
}
