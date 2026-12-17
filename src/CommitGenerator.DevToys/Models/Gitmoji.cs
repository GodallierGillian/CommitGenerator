namespace CommitGenerator.Models;

/// <summary>
/// A gitmoji (see https://gitmoji.dev).
/// </summary>
/// <param name="Emoji">Unicode emoji, e.g. ✨.</param>
/// <param name="Code">Shortcode, e.g. <c>:sparkles:</c>.</param>
internal sealed record Gitmoji(string Emoji, string Code)
{
    /// <summary>
    /// Gets the key of the localized description of this gitmoji in the resource file,
    /// built from the shortcode (<c>:t-rex:</c> becomes <c>Gitmoji_t_rex</c>).
    /// </summary>
    public string ResourceKey => "Gitmoji_" + Code.Trim(':').Replace('-', '_');
}
