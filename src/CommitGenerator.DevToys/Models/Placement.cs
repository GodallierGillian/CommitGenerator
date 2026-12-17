namespace CommitGenerator.Models;

/// <summary>
/// Where an element (gitmoji, project name) is written in the commit header.
/// </summary>
internal enum Placement
{
    /// <summary>At the start of the line: <c>[Project] ✨ feat: …</c></summary>
    BeforeType,

    /// <summary>After the colon, commitlint compatible: <c>feat: ✨ [Project] …</c></summary>
    AfterColon,
}
