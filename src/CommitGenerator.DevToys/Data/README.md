# Data

Access to files, settings, the network and other external resources.

## Folders

| Folder | Role |
| --- | --- |
| [Interfaces](Interfaces/README.md) | Contracts of the data layer, which let the tests replace the real access. |

## Files

| File | Role |
| --- | --- |
| `SettingsProjectRepository.cs` | `IProjectRepository` stored as a JSON array in the DevToys settings, so the list survives restarts and follows the user's DevToys profile. |
