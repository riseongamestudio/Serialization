# Changelog

## [5.1.0] - 2026-12-23

- `SerObject` throws `ArgumentException` for a value that is not a Unity object instead of storing null.

## Unreleased

- Consolidate documentation in English, retain the local-install example, and remove the Vietnamese guide and its links.

## [5.0.13] - 2026-12-19

- Publish the Odin Inspector 4.1 gate with the Unity 6000.7 dependency closure.

## [5.0.8] - 2026-12-18

- Publish Serialization 5.0.7 with Odin Inspector 4.1 gates and Core 8.0.11.

- Publish this patch with the full UPM tooling commit 1640fe3.

- Publish the corrected package version for the immutable release tag.

- Publish this patch with the corrected UPM release workflow pin.

- Publish the Odin Inspector 4 gate migration with the refreshed release tooling pin.

- Publish the Odin Inspector 4 gate migration and Core 8.0.1 dependency update.

## [5.0.0] - 2026-12-17

- **Breaking:** Unity 6000.7.0f1 is now the minimum supported Editor version.

## [4.0.0] - 2026-12-16

### Added

- `ISerType.Type` exposes the existing `SerType` and `SerType<T>` getters for boxed values in 4.0.0, preserving generic assignability and serialized identities.

### Changed

- Rename the package to `com.riseon.serialization` 4.0.0 and its namespace and assembly prefix to `RiseOn.Serialization`. Wrapper type names and serialized field keys are unchanged; update callers and saved identities as described below. No compatibility aliases are provided.
- Edit `SerMoment` hours and minutes using a delayed, strict `HH:mm` UTC field. Valid edits preserve each selected value's date, seconds and milliseconds; invalid text does not overwrite the stored value.
- Expose the serialized `SerRef<T>` managed-reference value explicitly to Odin so its value can be edited in the Inspector.


### Breaking rename

- Replace `com.riseon.serialization` with `com.riseon.serialization` 4.0.0 in
  manifests, pack dependencies, registry scopes where specific and `testables`.
  Remove the old package. Update Git URLs from `riseongamestudio/Serializables`
  to `riseongamestudio/Serialization` in manifests, tooling and CI.
- Change namespace prefixes `RiseOn.Serialization` to `RiseOn.Serialization` in
  source and reflection strings. Change the same assembly prefix in `.asmdef`,
  `.asmref`, `InternalsVisibleTo`, linker XML and explicit DLL paths, retaining
  suffixes such as `.Editor`, `.Requirements`, `.Tests`, `.PlayModeTests` and `.JsonTests`.
  Preserve GUID-based references.
- Replace `SERIALIZABLES_SUPPORT_NEWTONSOFT` with
  `SERIALIZATION_SUPPORT_NEWTONSOFT` and rename pack-prefixed source-audit symbols
  in custom harnesses. Dependency symbols such as `ODIN_INSPECTOR_4_1` are unchanged.
- This major version provides no compatibility aliases, obsolete wrappers,
  serialized-type redirection or automatic migration.

### Saved consumer data: required actions

Back up data and close Unity before editing it. Do not resave assets while their
managed-reference identities are unresolved.

- In text-serialized scenes, prefabs, assets, presets and overrides, replace
  `ns: RiseOn.Serialization` with `ns: RiseOn.Serialization` and
  `asm: RiseOn.Serialization` with `asm: RiseOn.Serialization` in managed-reference
  YAML `type: {class: ..., ns: ..., asm: ...}` records. Keep namespace and assembly
  suffixes. Update old qualified identities inside generic `class` values and
  `m_EditorClassIdentifier` strings too, retaining Unity's separators. Keep `rid`,
  `fileID`, class-local names and GUIDs. References to consumer-defined types keep
  their consumer namespace and assembly. Binary assets must be exported to editable
  text using the old release or recreated under the new one.
- Update all stored `SerType` values naming pack types: `namespaceName`,
  `assemblyName` and embedded qualified identities in `localName`. For constructed
  types also update `Nodes[].Definition` and `Nodes[].Assembly` in the escaped JSON
  `typeShape`, including nested generic arguments and element types. Replace the
  exact old namespace/assembly prefix with `RiseOn.Serialization`, retaining
  suffixes, indexes, ranks and all other data. Update prefab variants and scene
  overrides too. All parts must match the newly computed canonical identity;
  partial edits remain missing. Unrelated consumer/framework identities do not
  change. Earlier incompatible constructed formats are not converted by this release.
- Update saved Newtonsoft `$type` metadata and custom assembly-qualified strings
  naming the old pack, including nested generic arguments. `SerRefJsonConverter`
  delegates to the configured serializer and does not convert old saves. Re-export
  custom binary saves with the application's own save pipeline or recreate them.
  If using default .NET DataContract XML identities for pack types, update the
  namespace URI prefix
  `http://schemas.datacontract.org/2004/07/RiseOn.Serialization` to
  `http://schemas.datacontract.org/2004/07/RiseOn.Serialization`, retaining suffixes,
  or re-export the data using the new application's serializer.
- Rebuild Addressables content and then the Player with a clean build cache if
  either contains affected identities. Publish matching catalogs/bundles with the
  new Player. The pack owns no fixed public Addressables keys or labels. If a
  consumer renames its own keys/labels or asset paths, update corresponding loaders
  and move `.meta` files with assets to retain GUIDs.
- `Library/SerType/link.xml` keeps its path, but must be regenerated from updated
  identities. Recompile consumers after the rename. There are no pack-owned global
  EditorPrefs keys, SessionState keys, ProjectSettings paths/pages, named asset
  creation menus, source generators or analyzer diagnostic IDs to transfer.

### Dependency boundary

Utility 7.0.0 must be served first, followed by Serialization 4.0.0, Transition 2.0.0 and UI 1.0.0. The committed manifests use real dependency versions; only disposable trial hosts use local file dependencies.

### Utility family and class names

- Replace `com.riseon.core` with `com.riseon.core` 7.0.0; replace namespace/assembly prefix `RiseOn.Core` with `RiseOn.Core`, preserving suffixes. Replace `RISEON_UTILS_TOOLS` with `RISEON_UTILITY_TOOLS`. Remove old Utils packages; never install both families together.
- The Serialization/Transition wrapper and transition class-local names are unchanged. In source, generic serialized identities and consumer serializer metadata, replace these exact Utility class names and preserve their namespace suffixes:
  - `AssetFindUtils` -> `AssetFindUtility`.
  - `ChoiceFieldUtils` -> `ChoiceFieldUtility`.
  - `CollectionUtils` -> `CollectionUtility`.
  - `ColorUtils` -> `ColorUtility`.
  - `GizmoUtils` -> `GizmoUtility`.
  - `HandleUtils` -> `HandleUtility`.
  - `HelpBoxUtils` -> `HelpBoxUtility`.
  - `HoverUtils` -> `HoverUtility`.
  - `ImageUtils` -> `ImageUtility`.
  - `InspectorPropertyUtils` -> `InspectorPropertyUtility`.
  - `LogUtils` -> `LogUtility`.
  - `MathUtils` -> `MathUtility`.
  - `ObjectUtils` -> `ObjectUtility`.
  - `PixelUtils` -> `PixelUtility`.
  - `PlatformFieldUtils` -> `PlatformFieldUtility`.
  - `PolygonUtils` -> `PolygonUtility`.
  - `PrefabUtils` -> `PrefabUtility`.
  - `RandomUtils` -> `RandomUtility`.
  - `RectFieldUtils` -> `RectFieldUtility`.
  - `RepaintUtils` -> `RepaintUtility`.
  - `ScriptUtils` -> `ScriptUtility`.
  - `SettingsAssetUtils` -> `SettingsAssetUtility`.
  - `SpinnerUtils` -> `SpinnerUtility`.
  - `SpriteRendererUtils` -> `SpriteRendererUtility`.
  - `StringUtils` -> `StringUtility`.
  - `StructUtils` -> `StructUtility`.
  - `TransformUtils` -> `TransformUtility`.
  - `UndoUtils` -> `UndoUtility`.
  - `UnityEventUtils` -> `UnityEventUtility`.
  - `ValueUtils` -> `ValueUtility`.
  - `VectorUtils` -> `VectorUtility`.
- Qualify Unity APIs as `UnityEngine.ColorUtility`, `UnityEditor.HandleUtility` and `UnityEditor.PrefabUtility` where those Unity APIs are intended. The renamed RiseOn helpers retain their own namespaces.

All notable changes to com.riseon.serialization are documented here.

## [3.0.2] - 2026-12-12

### Fixed
- SerType resolves exact assembly and type identities, including generic, array, byref and pointer shapes, without assembly-qualified string construction.
- Cache replacement is atomic and whole-record integrity checks cover every persisted field and cross-field invariant. Damaged records are rejected and rebuilt by the owning path.

### Dependencies
- Utils 6.1.3.

Values of constructed types saved in the 3.0.1 format are not read by 3.0.2. The owner decision is that no stored values exist, so 3.0.2 provides no compatibility shim.

## [3.0.1] - 2026-12-07

### Changed

- Reviewers run the two drawer migration cases in an off-screen EditorWindow, wait for layout to settle and click the center of the actual Migrate button rectangle; the full suite retains multi-selection, Undo/Redo and disk-reload checks.

- Developers read section 3.0.0 as released history when applying its JSON converter configuration instructions.

## [3.0.0] - 2026-12-07

### Changed

- Developers using Newtonsoft register `SerRefJsonConverter<TValue>` and `EnumMapJsonConverter<TMap, TKey, TValue>` in `JsonSerializerSettings.Converters` for both reading and writing; installing Newtonsoft no longer attaches converters automatically to SerRef/EnumMap. Supply a factory `() => new MyMap(...)` for each concrete map type; it must return a new, non-null instance of the exact TMap type. Derived classes need no parameterless constructor.

- When upgrading from 2.x, use the same converter settings everywhere JSON is saved or read to retain SerRef's bare-value representation and EnumMap's entry array; see each type's README examples. Unity data and JSON using converters remain unchanged. SerMoment still attaches its converter automatically.

- Maintainers run JsonTests when the Newtonsoft package is installed to check round trips, enum aliases/numbers, nulls, factories and malformed data; SerRef/map creation uses typed constructors instead of Activator or runtime constructor lookup.

- Developers install the minimum dependency verified with the pack: `com.riseon.core` 5.1.1.

## [2.3.1] - 2026-12-05

### Fixed

- Drawer and linker maintainers use `nameof` so the compiler checks member names; serialized keys and existing data remain unchanged. Migration and type-selection helpers live in the Inspector drawing flow; tests activate the drawer's migration button and choices.

- Test and fixture maintainers use PascalCase for local constants.

### Upgrading

- Developers use Utils **4.2.0** or later under the new dependency; the Serializables API is unchanged and asset data needs no migration.

## [2.3.0] - 2026-12-05

### Added

- Developers use `SerNullable<T>` to serialize optional overrides for structs, reference types and collections supported by Unity; the API distinguishes absence from an explicit null override and supports fallback, equality and nullable-struct conversions through type-constrained helpers.

- Inspector users get a checkbox, inherited preview and source tooltip from `[InheritedValue]`; first enabling copies the source, and re-enabling preserves the old override. The drawer supports foldouts, lists, nesting, HideLabel, multi-edit, Undo and prefab revert. Play mode and read-only scopes also disable the checkbox; provider errors appear at the field.

### Fixed

- Odin reads and writes the semantic value of every `SerNullable<T>` through one accessor; string menus use Odin's standard Copy/Paste. Copying a null string is disabled, while the label menu can copy an explicit null override. Repaint preserves explicit null.

- Pasting into a null string override gives the correct runtime value, including empty strings after asset reload in single and multi-edit selections. One Undo/Redo keeps values and null states synchronized across the entire selection.

- Inspector users create classes/lists/arrays from a null override with `Create`, including multi-object selections containing both nulls and values; Undo restores the null state.

### Upgrading

- Developers upgrade to 2.3.0 for the additional API; existing field keys and GUIDs remain unchanged.

## [2.2.0] - 2026-12-04

### Added

- `SerType` and `SerType<T>` store exact type identities, cache missing results, preserve data through refactors and support generics, equality and conversion to SerType.

- The Inspector provides a compact value field, namespace picker, dedicated tooltip, ping/open-script actions, object or `.cs` drops, `[Required]`, multi-edit and Undo. Editor types show a warning when they cannot resolve in a build; type-filtering policy is shared with SerRef.

- `[SerTypeMigrateFrom]` provides explicit migration from old names, a target choice when several declarations match, and preservation of unmatched targets during multi-edit.

- The linker processor preserves types referenced only through SerType in YAML assets under Assets/Packages in IL2CPP builds. Developers must preserve binary assets and types assigned only by code themselves, following the SerType guide.

### Fixed

- Preserve SerType changes on prefab variants, nested prefabs and scene instances, including values inherited through multiple levels and list elements.

### Upgrading

- The additive changes use minor version **2.2.0** without changing existing field keys or GUIDs. Release Utils **4.1.0**, which contains the preceding line-tooltip work, first, then update the Serializables version and documentationUrl together at release. The minimum Utils dependency is 4.1.0; development uses both source packages locally.

## [2.1.0] - 2026-12-04

### Added

- Developers use `[AllowedReferenceTypes]` to restrict direct managed-reference pickers, `SerRef<T>` and individual `ListSerRef<T>` items by concrete type or marker/interface. Policy follows property ancestors and supports multiple levels and per-field policies.

- Package authors derive from `ReferenceTypePolicyAttribute` to declare the contract and type check; Editor integration connects to Odin's TypeFilter while preserving serialization constraints, the declared type and existing filters. The Editor implementation is internal.

- Inspector users see errors at the paths of old values that violate policy; the data is retained. Policy fields offer **Clear Reference** for explicit clearing and hide unfiltered type-changing routes; the generic builder does not run on policy fields.

### Fixed

- Developers can choose concrete types having only parameterized constructors through direct and wrapper policy pickers; the provider does not impose a parameterless constructor. Field `PolymorphicDrawerSettings` can retain instance-creation configuration.

- Users select types on policy fields through Utils' `ChoiceSearchWindow`; the bridge preserves the filtered type set, Undo/Redo and old data when the window is merely opened.

### Upgrading

- Project upgrades install Utils **4.0.2** or later under the new dependency. Preserve existing Serializables field keys, GUIDs, data and callers; attach policy only to fields needing restrictions and inspect old data reported invalid by the Inspector.

- Publishers use minor version **2.1.0** for the additive API; manifest version and documentationUrl stay at the released version until the release step.

## [2.0.2] - 2026-12-03

### Fixed

- Maintainers name the local `Styles` constant in `SerMoment.TryParse` using PascalCase; the API, serialized data and parsing behavior remain unchanged for users.

## [2.0.1] - 2026-12-03

### Fixed

- Ads maintainers use `nameof` for internal EnumMap fields from assembly `RiseOn.Ads.Editor`; friend access preserves the public API and serialized data.

## [2.0.0] - 2026-12-03

### Fixed

- Maintainers use the same tooling revision for launcher, lint and release; the validator checks metadata/GUIDs at `.androidlib` plugin roots.

### Shared synchronization

- Maintainers use the launcher, checklist and lint/release workflows at the same SHA/digest-verified UPM revision. Developers run `python tools/riseon.py check` according to CONTRIBUTING; tooling stays in the source repository and outside the package archive.

- Users find the source repository through package metadata and install the exact manifest version shown in the README example. Maintainers check C# bytes in the worktree, Git blobs and archive before release; the version stays unchanged until release.

### Fixed

- Users selecting multiple Unity objects can click **Update keys** while each EnumMap retains its own values; one Ctrl+Z undoes the entire operation. Null map fields let Odin provide its creation action without causing an error when the Inspector opens.

- `ContainsKey` returns `false` for undeclared numeric enum values, consistently with `TryGetValue`.

- EnumMap accepts enum aliases: one slot per number, with the ordinally smallest canonical name; Unity and JSON data accept every alias name. When several entries share a number, prefer the canonical name, then alias names in stored order, and finally numeric matching.

- `SerObject<T>.Value` returns `null` for destroyed Unity objects, consistently with `IsNull`. The drawer can edit plain Odin trees; trees with a Unity serialization root preserve Undo.

- `ListSerObject` callbacks use `nameof`, also checked when compiling the Player.

### Changed

- The Odin resolvers `ListSerObjectResolver<T>` and `ListSerRefResolver<T>` are internal implementations; Odin still registers them automatically using the pack's priority.

- The minimum `com.riseon.core` dependency is **3.0.0**; development projects use local Utils sources until that dependency is released.

- Child READMEs focus on integration and stored data; users consult code declarations/XML documentation for member lists.

### Upgrading

- Editor tool authors remove direct references to `ListSerObjectResolver<T>` and `ListSerRefResolver<T>` and let Odin choose the resolver for `ListSerObject<T>` or `ListSerRef<T>` fields. Tools needing their own resolver derive from Odin's base resolver.

- The next Serializables release requires **major 2.0.0** to reflect the contract that removed `[FlattenSingleKey]` and the drop drawer for `SerObject<T>[]` or `List<SerObject<T>>` during 1.0.x. Remove `[FlattenSingleKey]` from fields; use `ListSerObject<T>` for the pack's picker/drop behavior. Do not change released tags.

- Project upgrades install Utils 3.0.0 with Serializables and update Utils callers according to its CHANGELOG. Manifest version and documentationUrl wait for the release step.

- Users with enum aliases inspect values and click **Update keys** to save one canonical entry per number. This changes neither field keys nor GUIDs and does not automatically modify project data.

## [1.0.6] - 2026-11-26

### Added

- `EnumMap` honors `[NoRowShade]` from `com.riseon.core`: fields bearing it have no alternating row shading.

### Fixed

- The search field in the `EnumMap` bar is vertically centered; previously it touched the top edge because its search style was shorter than one line.

### Changed

- Update RiseOn dependencies to the versions released together: `com.riseon.core` 2.0.0.

## [1.0.5] - 2026-11-20

### Changed

- Require Unity 6000.3, the development version: `package.json` declares `unity`, so Package Manager does not install the pack into older Unity projects.

- Update RiseOn dependencies to the versions released together: `com.riseon.core` 1.0.18.

## [1.0.4] - 2026-11-20

### Added

- Drag objects from Project or Hierarchy into `ListSerObject`: dropping on a handle, the remove icon, a gap between rows or below the last row inserts at that position, shifting rows to open a slot; dropping on a row's object field assigns that field; dropping on the header appends and highlights the entire section.

- The `ListSerObject` + button opens the `SerObject` field's search window and appends the selected object; selecting None adds an empty row.

### Changed

- `EnumMap` is a collapsible section like those in RiseOn settings: its name is on the bar, search is on the bar while expanded, and keys use striped `SectionRows`. `HideLabel` draws only the rows, without the bar or frame, because the containing map already has a name and frame. The key-update button is named **Update keys** and sits in the warning box.

- `ListSerRef` and `ListSerObject` draw as `[SectionList]` sections: + on the bar, a remove icon on each row and draggable reorder handles. Require `com.riseon.core` 1.0.15.

- Remove `EnumMap`'s special Alt+Shift+click: Alt+click on its foldout expands or collapses everything below through `RecursiveFoldoutDrawer` from `com.riseon.core`, like every other foldout.

### Removed

- Remove `[FlattenSingleKey]`: single-member enum maps draw like other maps. Remove the attribute from fields using it.

- Remove the object-drop drawer for `SerObject<T>[]` arrays and `List<SerObject<T>>`: these are ordinary Odin lists. Change fields to `ListSerObject<T>` to accept object drops.

## [1.0.3] - 2026-09-28

### Changed

- Rename the JSON-converter symbol from `HAS_NEWTONSOFT` to `SERIALIZABLES_SUPPORT_NEWTONSOFT`, adding the package prefix to avoid collisions with project-defined symbols. Projects using the Newtonsoft package need no changes. Projects using a Newtonsoft DLL and a manually added `HAS_NEWTONSOFT` in *Scripting Define Symbols* must rename it or the JSON converters will not compile.

## [1.0.2] - 2026-09-25

### Fixed

- Because the pack uses Odin itself, it has its own `RiseOn.Serialization.Requirements` assembly: missing Odin Inspector or the `ODIN_INSPECTOR_4_1` define on the selected platform produces an error explicitly stating that this pack needs Odin.

## [1.0.1] - 2026-09-25

### Fixed

- Odin-dependent assemblies add `defineConstraints: ODIN_INSPECTOR_4_1`: they are skipped without Odin, and `RiseOn.Core.Requirements` provides the explanatory error.

- The minimum `com.riseon.core` dependency is 1.0.1.

## [1.0.0] - 2026-09-23

### Added

- `EnumMap<TKey, TValue>` is a serializable enum map with all keys always present. Each entry stores both the key's number and name so values survive inserted, deleted or renamed enum members. `[FlattenSingleKey]` draws a single-member enum map as one value field.

- `SerObject<T>` and `ListSerObject<T>` reference `UnityEngine.Object` through interfaces. The picker button opens the `com.riseon.core` search window with the assigned value highlighted.

- `SerRef<T>` and `ListSerRef<T>` provide `[SerializeReference]` with a type picker for each item.

- `SerMoment` stores a time as Unix milliseconds and works like `DateTime` at UTC+0: arithmetic, comparison, formatting, parsing and conversion to and from `DateTime` and `DateTimeOffset`. Its collapsible drawer has a selectable, copyable UTC+0 header; expanded, it offers sliders for hours, minutes, seconds, milliseconds, day, month and year, and a context menu with Now and Reset. Network time is provided by `NetworkTime` in `com.riseon.core.network`.

- `SerMoment`, `SerRef<T>` and `SerObject<T>` carry `[DataContract]`: Newtonsoft.Json can read and write them without the pack depending on Newtonsoft.

- JSON converters for `SerRef<T>` (without the `value` wrapper), `SerMoment` (a bare millisecond number) and `EnumMap<TKey, TValue>` (an entry array readable after enum changes) activate automatically when the project has `com.unity.nuget.newtonsoft-json`.

- Odin drawers for the types above.
