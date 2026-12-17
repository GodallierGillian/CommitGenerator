namespace CommitGenerator.Models;

/// <summary>
/// How a gitmoji is written in the commit header.
/// </summary>
internal enum EmojiStyle
{
    /// <summary>Unicode character: ✨</summary>
    Unicode,

    /// <summary>Shortcode: <c>:sparkles:</c></summary>
    Shortcode,
}
