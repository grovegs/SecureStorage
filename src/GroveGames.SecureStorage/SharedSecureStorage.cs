namespace GroveGames.SecureStorage;

public sealed class SharedSecureStorage : ISharedSecureStorage
{
    private readonly SecureStorage _storage;

    public SharedSecureStorage(ISecureStore store)
    {
        _storage = new SecureStorage(store);
    }

    public SecureStorageReadResult Read(string key, out string? value)
    {
        return _storage.Read(key, out value);
    }

    public bool Write(string key, string value)
    {
        return _storage.Write(key, value);
    }

    public bool Delete(string key)
    {
        return _storage.Delete(key);
    }
}
