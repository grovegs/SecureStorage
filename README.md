# GroveGames.SecureStorage

Keep secrets on the player's phone, protected by the iOS Keychain and the Android Keystore. C# for Unity, with an engine-free .NET core.

[![Build Status](https://github.com/grovegs/SecureStorage/actions/workflows/release.yml/badge.svg)](https://github.com/grovegs/SecureStorage/actions/workflows/release.yml)
[![Checks](https://github.com/grovegs/SecureStorage/actions/workflows/checks.yml/badge.svg)](https://github.com/grovegs/SecureStorage/actions/workflows/checks.yml)
[![NuGet](https://img.shields.io/nuget/v/GroveGames.SecureStorage)](https://www.nuget.org/packages/GroveGames.SecureStorage)
[![Latest Release](https://img.shields.io/github/v/release/grovegs/SecureStorage)](https://github.com/grovegs/SecureStorage/releases/latest)

## Features

- **Core**: `ISecureStorage` and `SecureStorage` in the `GroveGames.SecureStorage` NuGet package validate keys and values and delegate to an `ISecureStore`. `InMemorySecureStore` is included for tests and tools.
- **iOS**: Values are stored as Keychain items, accessible after the first unlock and never synced or restored to another device.
- **Android**: Values are encrypted with AES-GCM using a key held in the Android Keystore, and stored in private shared preferences.
- **Editor and other platforms**: Values are stored in `PlayerPrefs`, so the same code runs everywhere. On desktop and WebGL builds they are plain text in the registry, a preferences file or browser storage, so a player can read and edit them; only iOS and Android keep them secret.
- **Shared between apps**: `ISharedSecureStorage` holds values that every app of the same Apple team reads on iOS, through a Keychain access group.
- **Dependency injection**: `AddSecureStorage()` registers `ISecureStorage` and `AddSharedSecureStorage()` registers `ISharedSecureStorage` with [GroveGames.DependencyInjection](https://github.com/grovegs/DependencyInjection).

## Usage

In Unity, `UnitySecureStorage` picks the Keychain, the Keystore or `PlayerPrefs` for the current platform:

```csharp
ISecureStorage storage = new UnitySecureStorage();

storage.Write("session-token", token);

switch (storage.Read("session-token", out var value))
{
    case SecureStorageReadResult.Found:
        break;
    case SecureStorageReadResult.Missing:
        break;
    case SecureStorageReadResult.Failed:
        break;
}

storage.Delete("session-token");
```

Keys cannot be empty and values cannot be null. `Read` returns `Missing` when nothing is stored under the key and `Failed` when a value is stored but could not be read right now (the Keychain is locked, the Keystore key is unavailable, or the stored value is damaged). `Write` and `Delete` return `false` when the platform store rejects the change.

With GroveGames.DependencyInjection installed, register it in an installer and inject `ISecureStorage`:

```csharp
builder.AddSecureStorage();
```

### Sharing values between apps

`UnitySharedSecureStorage` (`ISharedSecureStorage`) is a second storage whose values other apps can read. Set **Keychain Sharing Group** in `Project Settings > GroveGames > SecureStorage` (for example `com.example.shared`) to the same value in every app that shares them. Its **Build Profile Overrides** give a profile its own group, so development builds (for example `com.example.shared.dev`) share values only with each other:

```csharp
builder.AddSharedSecureStorage();
```

- **iOS**: the values are Keychain items in the access group `<Team ID>.<group>`, so every app signed by the same Apple team with the same group reads and writes the same values. The iOS build adds the group to the app's `keychain-access-groups` entitlement after the app's own group, so values written through `UnitySecureStorage` stay the app's own, and writes the group's full name to `Info.plist` for the runtime. Keychain items stay when the app is deleted, so a reinstalled app reads them again.
- **iOS without a group, Android, the Editor and other platforms**: there is no store shared between apps, so `UnitySharedSecureStorage` keeps its values in the app's own store, like `UnitySecureStorage`.

Keep in the shared storage only what every app may read. A value that belongs to one app stays in `ISecureStorage`.

In .NET, pass a store to the core `SecureStorage`:

```csharp
var storage = new SecureStorage(new InMemorySecureStore());
var sharedStorage = new SharedSecureStorage(new InMemorySecureStore());
```

Values stay on the device. Restoring a backup to a new device restores the app's files but not these values, so data that depends on them must be recreatable. On Android a backup can bring back the encrypted values without the Keystore key that reads them; the package tells this apart from a Keystore that is only unavailable for now, clears those values and reads them as `Missing`.

## .NET

### Installation

```bash
dotnet add package GroveGames.SecureStorage
```

## Unity

### Installation

Install the core through [NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity) (`GroveGames.SecureStorage`), then add the package to `Packages/manifest.json`:

```json
{
    "dependencies": {
        "com.grovegames.securestorage": "https://github.com/grovegs/SecureStorage.git?path=src/GroveGames.SecureStorage.Unity/Packages/com.grovegames.securestorage"
    }
}
```

## Development

```bash
dotnet test
```

The Unity EditMode tests run from `sandbox/UnityApplication` with the Unity Test Runner.

## Contributing

Contributions are welcome. Please read the [contribution guide](https://github.com/grovegs/.github/blob/main/CONTRIBUTING.md) first.

## License

Copyright © Grove Games. GroveGames.SecureStorage is open source under the [MIT license](LICENSE).

[![Grove Games](https://raw.githubusercontent.com/grovegs/.github/main/images/grove-games.svg)](https://grove.gs)
