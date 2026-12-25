# Core

Business logic, independent from the user interface.

## Folders

| Folder | Role |
| --- | --- |
| [Messages](Messages/README.md) | Commit messages: building, reading and validation. |

## Files

| File | Role |
| --- | --- |
| `CommitCatalog.cs` | Catalog of the supported commit types and gitmojis, with their localized descriptions. |
| `GitCommandFormatter.cs` | Turns a commit message into a ready-to-run `git commit` command. |
