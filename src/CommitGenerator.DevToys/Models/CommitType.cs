namespace CommitGenerator.Models;

/// <summary>
/// A Conventional Commits type (feat, fix, …) and the gitmoji suggested for it by default.
/// </summary>
/// <param name="Name">Type keyword written in the commit header, e.g. <c>feat</c>.</param>
/// <param name="DefaultGitmojiCode">Shortcode of the gitmoji suggested for this type, e.g. <c>:sparkles:</c>.</param>
internal sealed record CommitType(string Name, string DefaultGitmojiCode)
{
    /// <summary>
    /// Gets the key of the localized description of this type in the resource file.
    /// </summary>
    public string ResourceKey => "CommitType_" + Name;
}
