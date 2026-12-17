using System.Collections.Generic;
using UnityEditor;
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
                    var serializedObject = new SerializedObject(settings);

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

                    container.Add(new Label("SecureStorage Settings")
                    {
                        style =
                        {
                            fontSize = 19,
                            unityFontStyleAndWeight = FontStyle.Bold,
                            marginBottom = 10
                        }
                    });

                    var assetField = new ObjectField("Settings Asset")
                    {
                        objectType = typeof(SecureStorageSettings),
                        value = settings,
                        style = { marginBottom = 10 }
                    };
                    assetField.SetEnabled(false);
                    container.Add(assetField);

                    container.Add(new PropertyField(serializedObject.FindProperty("_keychainSharingGroup"), "Keychain Sharing Group"));
                    container.Add(new HelpBox("UnitySharedSecureStorage keeps its values in this Keychain access group on iOS, so every app of the same Apple team that sets the same group reads the same values. The iOS build adds the group to the app's entitlements. Leave it empty to keep shared values in the app's own Keychain. Android has no store shared between apps, so there UnitySharedSecureStorage uses the app's own store.", HelpBoxMessageType.Info));
                    container.Bind(serializedObject);

                    rootElement.Add(container);
                },
                keywords = new HashSet<string>(new[] { "SecureStorage", "Keychain", "Sharing", "Access Group", "Grove Games" })
            };
        }
    }
}
