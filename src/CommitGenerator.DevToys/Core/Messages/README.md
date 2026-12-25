# Messages

Commit messages: building, reading and validation.

## Files

| File | Role |
| --- | --- |
| `CommitMessageBuilder.cs` | Composes Conventional Commits messages from a `CommitRequest`. |
| `CommitMessageParser.cs` | Reads an existing Conventional Commits message (optionally with gitmoji and project name) back into a `CommitRequest`. |
| `CommitMessageValidator.cs` | Checks a commit message against the Conventional Commits and commitlint conventions. |
