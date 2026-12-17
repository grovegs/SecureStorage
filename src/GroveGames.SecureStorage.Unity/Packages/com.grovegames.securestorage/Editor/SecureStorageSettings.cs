using UnityEditor;
using UnityEngine;

namespace GroveGames.SecureStorage.Unity.Editor
{
    internal sealed class SecureStorageSettings : ScriptableObject
    {
        public const string AssetPath = "Assets/Settings/GroveGames/SecureStorageSettings.asset";

        [SerializeField] private string _keychainSharingGroup = string.Empty;

        public string KeychainSharingGroup => _keychainSharingGroup;

        public static SecureStorageSettings Load()
        {
            return AssetDatabase.LoadAssetAtPath<SecureStorageSettings>(AssetPath);
        }

        public static SecureStorageSettings GetOrCreate()
        {
            var settings = Load();

            if (settings != null)
            {
                return settings;
            }

            CreateFolder();
            AssetDatabase.CreateAsset(CreateInstance<SecureStorageSettings>(), AssetPath);
            AssetDatabase.SaveAssets();
            return Load();
        }

        private static void CreateFolder()
        {
            var current = "Assets";

            foreach (var part in AssetPath.Substring("Assets/".Length).Split('/'))
            {
                if (part.EndsWith(".asset", System.StringComparison.Ordinal))
                {
                    return;
                }

                var next = current + "/" + part;

                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, part);
                }

                current = next;
            }
        }

        private void OnValidate()
        {
            _keychainSharingGroup = _keychainSharingGroup == null ? string.Empty : _keychainSharingGroup.Trim();
        }
    }
}
