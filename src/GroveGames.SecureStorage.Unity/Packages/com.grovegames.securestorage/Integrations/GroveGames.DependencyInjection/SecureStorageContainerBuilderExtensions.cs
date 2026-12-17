using GroveGames.DependencyInjection;

namespace GroveGames.SecureStorage.Unity
{
    public static class SecureStorageContainerBuilderExtensions
    {
        public static IContainerBuilder AddSecureStorage(this IContainerBuilder builder)
        {
            return builder.AddSingleton<ISecureStorage, UnitySecureStorage>();
        }

        public static IContainerBuilder AddSharedSecureStorage(this IContainerBuilder builder)
        {
            return builder.AddSingleton<ISharedSecureStorage, UnitySharedSecureStorage>();
        }
    }
}
