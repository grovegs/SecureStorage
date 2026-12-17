## Unity

- Register with `builder.AddSecureStorage()` in the root installer. It picks the Keychain on iOS, the Keystore on Android and `PlayerPrefs` in the Editor and elsewhere. `PlayerPrefs` is plain text, so on desktop and WebGL a stored value is not secret.
- Register `builder.AddSharedSecureStorage()` when the game uses `ISharedSecureStorage`, and set the same **Keychain Sharing Group** in `Project Settings > GroveGames > SecureStorage` in every game that shares the values. Give the development build profiles an override with their own group, so development builds never share values with production builds. Sharing works only on iOS between apps of the same Apple team; elsewhere the shared storage is the game's own store.
- Values in the Editor are not protected. Test real protection on a device.
- An asmdef that overrides references lists `GroveGames.SecureStorage.dll` in its precompiled references.
