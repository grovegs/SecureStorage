namespace GroveGames.SecureStorage.Tests;

public sealed class SharedSecureStorageTests
{
    [Fact]
    public void Constructor_NullStore_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new SharedSecureStorage(null!));
    }

    [Fact]
    public void Write_ThenRead_ReturnsValue()
    {
        var storage = new SharedSecureStorage(new InMemorySecureStore());

        var written = storage.Write("device-key", "value");
        var result = storage.Read("device-key", out var value);

        Assert.True(written);
        Assert.Equal(SecureStorageReadResult.Found, result);
        Assert.Equal("value", value);
    }

    [Fact]
    public void Write_EmptyKey_Throws()
    {
        var storage = new SharedSecureStorage(new InMemorySecureStore());

        Assert.Throws<ArgumentException>(() => storage.Write(string.Empty, "value"));
    }
}
