# CommitGenerator.DocsGenerator

Takes the screenshots of the wiki by driving DevToys with Playwright.

## Folders

| Folder | Role |
| --- | --- |
| [Scenarios](Scenarios/README.md) | Screenshot scenarios, one per tool. |

## Files

| File | Role |
| --- | --- |
| `CommitGenerator.DocsGenerator.csproj` | .NET project. |
| `DevToysSession.cs` | Drives the web view of a running DevToys instance: opens tools, operates their controls and takes screenshots. |
| `Program.cs` | Entry point of the program. |
| `UiTexts.cs` | Reads the texts shown by the extension from its own resources, so that the selectors follow the renamed or translated texts. |
