namespace CommitGenerator.Models;

/// <summary>
/// Everything needed to compose a commit message.
/// </summary>
internal sealed record CommitRequest
{
    /// <summary>Gets the commit type keyword, e.g. <c>feat</c>.</summary>
    public string Type { get; init; } = "feat";

    /// <summary>Gets the optional scope, e.g. <c>api</c>.</summary>
    public string Scope { get; init; } = string.Empty;

    /// <summary>Gets the short description written in the header.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the optional body (the why and the how).</summary>
    public string Body { get; init; } = string.Empty;

    /// <summary>Gets the optional footer lines, e.g. <c>Closes #12</c>.</summary>
    public string Footer { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the commit is a breaking change (adds <c>!</c>).</summary>
    public bool Breaking { get; init; }

    /// <summary>Gets the description written in the <c>BREAKING CHANGE:</c> footer.</summary>
    public string BreakingDescription { get; init; } = string.Empty;

    /// <summary>Gets the project name; empty or <c>null</c> to leave it out.</summary>
    public string? Project { get; init; }

    /// <summary>Gets where the project name is written.</summary>
    public Placement ProjectPlacement { get; init; } = Placement.BeforeType;

    /// <summary>Gets the gitmoji to add; <c>null</c> to leave it out.</summary>
    public Gitmoji? Gitmoji { get; init; }

    /// <summary>Gets how the gitmoji is written.</summary>
    public EmojiStyle EmojiStyle { get; init; } = EmojiStyle.Unicode;

    /// <summary>Gets where the gitmoji is written.</summary>
    public Placement EmojiPlacement { get; init; } = Placement.BeforeType;
}
