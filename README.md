# RiseOn.Serialization

[English](README.md) | [Vietnamese](GUIDE.vi.md)

## Contents

- [Overview](#overview)
- [Requirements](#requirements)
- [Installation](#installation)
- [Quick start](#quick-start)
- [Components](#components)
- [Change log](#change-log)
- [Development](#development)
- [License](#license)

## Overview

`com.riseon.serialization` provides Unity-serializable wrappers and Odin drawers for enum maps, interface object references, managed references with type selection, type identities, timestamps and nullable inherited overrides.

## Requirements

| Dependency | How to provide it | Purpose |
| --- | --- | --- |
| Unity 6000.7.0f1 or later | Install a supported Unity Editor. | Unity serialization and Inspector integration. |
| Odin Inspector | Install the licensed package manually before importing this package. | Inspector drawers and managed-reference editing; required even in projects using runtime wrappers only. |
| `com.riseon.core` 8.0.11 | Declared in `package.json`; provide it from the RiseOn registry or a matching local package. | Shared runtime attributes and public Editor controls. |
| `com.unity.nuget.newtonsoft-json` 3.2.2 (optional) | Add this Unity package when JSON converters are needed. | Enables the optional `SERIALIZATION_SUPPORT_NEWTONSOFT` converters. |

## Installation

For a published version, merge the registries and dependency below into `Packages/manifest.json`. Confirm that Serialization 5.0.7 and Core 8.0.11 are served before choosing the registry route. Unity selects the longest matching scope; keep `com.riseon` on RiseOn.

<!-- riseon:self-install -->
```json
{
  "scopedRegistries": [
    {
      "name": "RiseOn",
      "url": "https://upm.riseongamestudio.com",
      "scopes": [
        "com.riseon",
        "com.google.firebase",
        "appsflyer-unity-plugin"
      ]
    },
    {
      "name": "OpenUPM",
      "url": "https://package.openupm.com",
      "scopes": [
        "com.cysharp",
        "com.annulusgames",
        "com.google"
      ]
    }
  ],
  "dependencies": {
    "com.riseon.serialization": "5.0.13"
  }
}
```
<!-- /riseon:self-install -->

For Git installation, add `https://github.com/riseongamestudio/Serialization.git` in Package Manager. Provide Core 8.0.11 through the registry above or a matching local package.

For local installation, place the source at a known path and use `"com.riseon.serialization": "5.0.13"`. Provide Core 8.0.11 locally or through the registry as well. Install Odin Inspector manually before importing either package.

## Quick start

Add this component and assign its type and object fields in the Inspector:

```csharp
using RiseOn.Serialization;
using UnityEngine;

public interface IReferenceTarget { }

public sealed class ReferenceTarget : MonoBehaviour, IReferenceTarget { }

public sealed class ReferenceExample : MonoBehaviour {
    [SerializeField] private SerType type;
    [SerializeField] private SerObject<IReferenceTarget> reference;
}
```

The drawers provide the type and object selection UI while preserving the wrapper's serialized value.

## Components

| Component | Contract |
| --- | --- |
| [Runtime](Runtime/README.md) | Wrapper values and serialization contracts. |
| [EnumMap](Runtime/EnumMap/README.md) | Enum keys with saved values. |
| [SerMoment](Runtime/SerMoment/README.md) | UTC Unix milliseconds and time editing. |
| [SerNullable](Runtime/SerNullable/README.md) | Nullable inherited overrides. |
| [SerObject](Runtime/SerObject/README.md) | Unity object references through interfaces. |
| [SerRef](Runtime/SerRef/README.md) | Managed references with type selection. |
| [SerType](Runtime/SerType/README.md) | Exact serialized type identities. |

`EnumMap<TKey,TValue>` maps enum keys to saved values and resolves enum edits by name, then by underlying value. `SerObject<T>` and `ListSerObject<T>` store Unity object references through interfaces. `SerRef<T>` and `ListSerRef<T>` store managed references with a type picker. `SerType` stores exact type identity, `SerMoment` stores UTC Unix milliseconds, and `SerNullable<T>` supports inherited overrides.

Pack-owned pickers use Core `ChoiceSearchWindow`; standard Odin menus and Undo behavior remain available. Missing `SerType` identities are retained until explicitly replaced.

## Change log

See [CHANGELOG.md](CHANGELOG.md).

For version upgrades and saved-data migration, read [CHANGELOG.md](CHANGELOG.md).

## Development

Use the commands in `CONTRIBUTING.md`. The package never reflects over Unity, Odin or Core internals.

## License

See [LICENSE.md](LICENSE.md).

\nGit URL: `https://github.com/riseongamestudio/Serialization.git`.\nLocal directory: `file:D:/path/to/Serialization`.\n


