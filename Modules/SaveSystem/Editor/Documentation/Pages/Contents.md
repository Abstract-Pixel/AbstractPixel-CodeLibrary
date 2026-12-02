# Contents

- [Home](Home.md)

## Guide

- [Quick start](guide/quick-start.md)
- [Set up a project](guide/set-up-a-project.md)
- [What is saved where](guide/what-is-saved-where.md)
- [Save data](guide/save-data.md)
- [Save objects](guide/save-objects.md)
- [Save slots](guide/save-slots.md)
- [Save files](guide/save-files.md)
- [Whole files](guide/whole-files.md)
- [Custom data](guide/custom-data.md)
- [Events](guide/events.md)
- [Debug](guide/debug.md)
- [Remove for good](guide/remove-for-good.md)
- [Migration](guide/migration.md)
- [Save file format](guide/file-format.md)
- [Platforms](guide/platforms.md)

## Samples

- [Sample 01: Save a field](samples/save-a-field.md)
- [Sample 02: Buttons with no code](samples/buttons-with-no-code.md)
- [Sample 03: Save slots and Continue](samples/save-slots-and-continue.md)
- [Sample 04: Pick a save file](samples/pick-a-save-file.md)
- [Sample 05: Spawned copies](samples/spawned-copies.md)
- [Sample 06: Custom data with ISavable](samples/custom-data-with-isavable.md)
- [Sample 07: Whole files with SaveStorage](samples/whole-files-with-savestorage.md)
- [Sample 08: ScriptableObject](samples/scriptableobject.md)

## Reference

- [Problems](reference/problems.md)
- [Glossary](reference/glossary.md)

## API

### Attributes and components

- [DataVersionAttribute](api/DataVersionAttribute.md)
- [MonoSaveActions](api/MonoSaveActions.md)
- [SavableBridge](api/SavableBridge.md)
- [SaveActiveState](api/SaveActiveState.md)
- [SaveAttribute](api/SaveAttribute.md)
- [SaveDestroyed](api/SaveDestroyed.md)
- [SaveFileDefaultsAttribute](api/SaveFileDefaultsAttribute.md)
- [SaveIdAttribute](api/SaveIdAttribute.md)
- [SaveTransform](api/SaveTransform.md)

### Calls

- [SaveActions](api/SaveActions.md)
- [SaveEventBus](api/SaveEventBus.md)
- [SavedScriptExtensions](api/SavedScriptExtensions.md)
- [SaveStorage](api/SaveStorage.md)

### Interfaces and upgrades

- [IOnRestored](api/IOnRestored.md)
- [ISavable](api/ISavable.md)
- [ISaveFile](api/ISaveFile.md)
- [ISaveIn](api/ISaveIn.md)
- [UpgradeStep](api/UpgradeStep.md)

### Files, game profiles and settings

- [FileExtension](api/FileExtension.md)
- [GameProfile](api/GameProfile.md)
- [GameProfileList](api/GameProfileList.md)
- [SaveFileFormat](api/SaveFileFormat.md)
- [SaveFileReference](api/SaveFileReference.md)
- [SaveFiles](api/SaveFiles.md)
- [SaveLocation](api/SaveLocation.md)
- [SaveStartupPolicy](api/SaveStartupPolicy.md)
- [SaveSystemConfigSO](api/SaveSystemConfigSO.md)

## Terms

- save-location: guide/what-is-saved-where.md
- global: guide/what-is-saved-where.md
- game-profile: guide/save-slots.md
- scene: guide/what-is-saved-where.md
- save-file: guide/save-files.md
- saved-object: guide/save-objects.md
- format-version: guide/migration.md#two-version-numbers
- data-version: guide/migration.md#two-version-numbers
- upgrade-step: guide/migration.md#a-worked-upgrade-step
- before-upgrade-backup: guide/migration.md#two-version-numbers
- save-file-format: guide/file-format.md
- saved-field: guide/save-data.md#save-a-field-on-a-script
- save-id: api/SavableBridge.md#save-id
- spawned-copy: api/SavedScriptExtensions.md#spawned-copy
- new-game-values: guide/save-data.md
- gone-marker: guide/remove-for-good.md
- forget: guide/remove-for-good.md
- savable-bridge: api/SavableBridge.md
- typed-load-listener: guide/events.md
- capture: guide/custom-data.md
- restore: guide/save-data.md
- reload: guide/save-data.md
- game-profile-manifest: guide/save-slots.md
- save-file-class: guide/save-files.md
