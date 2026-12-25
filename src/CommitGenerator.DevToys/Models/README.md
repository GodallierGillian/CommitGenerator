# Models

Data types exchanged between the layers, without behavior of their own.

## Files

| File | Role |
| --- | --- |
| `CommitRequest.cs` | Everything needed to compose a commit message. |
| `CommitType.cs` | A Conventional Commits type (feat, fix, …) and the gitmoji suggested for it by default. |
| `CommitWarning.cs` | An issue found while validating a commit message. |
| `EmojiStyle.cs` | How a gitmoji is written in the commit header. |
| `Gitmoji.cs` | A gitmoji (see https://gitmoji.dev). |
| `Placement.cs` | Where an element (gitmoji, project name) is written in the commit header. |
| `ShellKind.cs` | Shell for which a `git commit` command is quoted. |
