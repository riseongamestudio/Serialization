# RiseOn.Serialization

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

| Dependency | Installation | Purpose |
|---|---|---|
| Unity 6000.7.0f1 or newer | Unity Hub | Editor and builds |
| [Odin Inspector](https://odininspector.com) 4.1 | By hand from the Asset Store, before this package | Drawers and managed reference editing; required even for runtime wrappers only |
| `com.riseon.core` | Automatic, RiseOn registry | Shared attributes and Editor controls |
| `com.unity.nuget.newtonsoft-json` | Optional, add it yourself | Turns on the `SERIALIZATION_SUPPORT_NEWTONSOFT` converters |

## Installation

Install Odin Inspector first. Then add this to `Packages/manifest.json`. Keep the registries and packages the project already has.

<!-- riseon:self-install -->
```json
{
  "scopedRegistries": [
    { "name": "RiseOn", "url": "https://upm.riseongamestudio.com", "scopes": ["com.riseon"] }
  ],
  "dependencies": {
    "com.riseon.serialization": "5.0.13"
  }
}
```
<!-- /riseon:self-install -->

Git: in Package Manager, choose **Add package from git URL** and enter `https://github.com/riseongamestudio/Serialization.git`. Keep the registries above: the dependencies come from them.

Local: set the dependency to a `file:` path, `"com.riseon.serialization": "file:D:/path/to/Serialization"`. Keep the registries above: the dependencies come from them.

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
