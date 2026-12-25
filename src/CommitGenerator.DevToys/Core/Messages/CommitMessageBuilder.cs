using System.Globalization;
using System.Text;
using CommitGenerator.Models;

namespace CommitGenerator.Core.Messages;

/// <summary>
/// Composes Conventional Commits messages from a <see cref="CommitRequest"/>.
/// </summary>
internal static class CommitMessageBuilder
{
    /// <summary>
    /// Builds the first line of the commit message, e.g. <c>[Project] ✨ feat(api)!: add CSV export</c>.
    /// </summary>
    /// <param name="request">Message content and formatting options.</param>
    /// <returns>The header line.</returns>
    public static string BuildHeader(CommitRequest request)
    {
        var lead = new List<string>();
        var afterColon = new List<string>();

        string project = (request.Project ?? string.Empty).Trim();
        if (project.Length > 0)
            (request.ProjectPlacement == Placement.BeforeType ? lead : afterColon).Add($"[{project}]");

        if (request.Gitmoji is not null)
        {
            string emoji = request.EmojiStyle == EmojiStyle.Shortcode ? request.Gitmoji.Code : request.Gitmoji.Emoji;

            // Start of line: "[Project] ✨ feat: …"; after the colon: "feat: ✨ [Project] …".
            if (request.EmojiPlacement == Placement.BeforeType)
                lead.Add(emoji);
            else
                afterColon.Insert(0, emoji);
        }

        var type = new StringBuilder(request.Type.Trim());
        string scope = request.Scope.Trim();
        if (scope.Length > 0)
            type.Append('(').Append(scope).Append(')');
        if (request.Breaking)
            type.Append('!');
        type.Append(':');

        var parts = new List<string>(lead) { type.ToString() };
        parts.AddRange(afterColon);
        string description = request.Description.Trim();
        if (description.Length > 0)
            parts.Add(description);

        return string.Join(' ', parts);
    }

    /// <summary>
    /// Builds the full commit message: header, optional body, then footers
    /// (<c>BREAKING CHANGE: …</c> first, followed by the user footer).
    /// </summary>
    /// <param name="request">Message content and formatting options.</param>
    /// <returns>The complete message, using <c>\n</c> line endings.</returns>
    public static string Build(CommitRequest request)
    {
        var sb = new StringBuilder(BuildHeader(request));

        string body = Normalize(request.Body);
        if (body.Length > 0)
            sb.Append("\n\n").Append(body);

        var footers = new List<string>();
        string breaking = request.BreakingDescription.Trim();
        if (request.Breaking && breaking.Length > 0)
            footers.Add($"BREAKING CHANGE: {breaking}");
        string footer = Normalize(request.Footer);
        if (footer.Length > 0)
            footers.Add(footer);

        if (footers.Count > 0)
            sb.Append("\n\n").Append(string.Join('\n', footers));

        return sb.ToString();
    }

    /// <summary>
    /// Gets the first line of a commit message.
    /// </summary>
    /// <param name="message">Complete message.</param>
    /// <returns>The header line.</returns>
    public static string GetHeader(string message) => message.Split('\n')[0];

    /// <summary>
    /// Counts the visible characters of a text: an emoji made of several code points counts as one.
    /// </summary>
    /// <param name="text">Text to measure.</param>
    /// <returns>Number of text elements (grapheme clusters).</returns>
    public static int VisibleLength(string text) => new StringInfo(text).LengthInTextElements;

    /// <summary>
    /// Converts line endings to <c>\n</c> and trims blank lines and spaces around the text.
    /// </summary>
    internal static string Normalize(string text)
        => text.Replace("\r\n", "\n").Replace('\r', '\n').Trim('\n', ' ', '\t');
}
