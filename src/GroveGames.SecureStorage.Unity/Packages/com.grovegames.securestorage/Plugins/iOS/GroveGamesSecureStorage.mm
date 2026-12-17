#import <Foundation/Foundation.h>
#import <Security/Security.h>

static NSString *const GroveGamesSecureStorageSharedService = @"com.grovegames.securestorage.shared";
static NSString *const GroveGamesSecureStorageAccessGroupKey = @"com.grovegames.securestorage.access-group";

static NSString *GroveGamesSecureStorageAccessGroup(bool shared)
{
    if (!shared)
    {
        return nil;
    }

    id accessGroup = [[NSBundle mainBundle] objectForInfoDictionaryKey:GroveGamesSecureStorageAccessGroupKey];
    return [accessGroup isKindOfClass:[NSString class]] && [accessGroup length] > 0 ? accessGroup : nil;
}

static NSMutableDictionary *GroveGamesSecureStorageQuery(const void *key, int keyLength, bool shared)
{
    NSString *account = [[NSString alloc] initWithBytes:key length:(NSUInteger)keyLength encoding:NSUTF8StringEncoding];

    if (account == nil)
    {
        return nil;
    }

    NSString *accessGroup = GroveGamesSecureStorageAccessGroup(shared);
    NSString *service = accessGroup != nil ? GroveGamesSecureStorageSharedService : ([[NSBundle mainBundle] bundleIdentifier] ?: @"");

    NSMutableDictionary *query = [@{
        (__bridge id)kSecClass: (__bridge id)kSecClassGenericPassword,
        (__bridge id)kSecAttrService: service,
        (__bridge id)kSecAttrAccount: account,
        (__bridge id)kSecAttrAccessible: (__bridge id)kSecAttrAccessibleAfterFirstUnlockThisDeviceOnly
    } mutableCopy];

    if (accessGroup != nil)
    {
        query[(__bridge id)kSecAttrAccessGroup] = accessGroup;
    }

    return query;
}

extern "C" void *GroveGamesSecureStorage_Read(const void *key, int keyLength, bool shared, int *valueLength, int *status)
{
    *valueLength = 0;
    *status = 2;
    NSMutableDictionary *query = GroveGamesSecureStorageQuery(key, keyLength, shared);

    if (query == nil)
    {
        return NULL;
    }

    query[(__bridge id)kSecReturnData] = @YES;
    query[(__bridge id)kSecMatchLimit] = (__bridge id)kSecMatchLimitOne;

    CFTypeRef result = NULL;
    OSStatus copyStatus = SecItemCopyMatching((__bridge CFDictionaryRef)query, &result);

    if (copyStatus == errSecItemNotFound)
    {
        *status = 1;
        return NULL;
    }

    if (copyStatus != errSecSuccess || result == NULL)
    {
        return NULL;
    }

    NSData *data = (__bridge_transfer NSData *)result;
    void *buffer = malloc(data.length > 0 ? data.length : 1);

    if (buffer == NULL)
    {
        return NULL;
    }

    memcpy(buffer, data.bytes, data.length);
    *valueLength = (int)data.length;
    *status = 0;
    return buffer;
}

extern "C" bool GroveGamesSecureStorage_Write(const void *key, int keyLength, bool shared, const void *value, int valueLength)
{
    NSMutableDictionary *query = GroveGamesSecureStorageQuery(key, keyLength, shared);

    if (query == nil)
    {
        return false;
    }

    NSData *data = [NSData dataWithBytes:value length:(NSUInteger)valueLength];
    OSStatus status = SecItemUpdate((__bridge CFDictionaryRef)query, (__bridge CFDictionaryRef)@{ (__bridge id)kSecValueData: data });

    if (status == errSecItemNotFound)
    {
        query[(__bridge id)kSecValueData] = data;
        status = SecItemAdd((__bridge CFDictionaryRef)query, NULL);
    }

    return status == errSecSuccess;
}

extern "C" bool GroveGamesSecureStorage_Delete(const void *key, int keyLength, bool shared)
{
    NSMutableDictionary *query = GroveGamesSecureStorageQuery(key, keyLength, shared);

    if (query == nil)
    {
        return false;
    }

    OSStatus status = SecItemDelete((__bridge CFDictionaryRef)query);
    return status == errSecSuccess || status == errSecItemNotFound;
}

extern "C" void GroveGamesSecureStorage_Free(void *buffer)
{
    free(buffer);
}
