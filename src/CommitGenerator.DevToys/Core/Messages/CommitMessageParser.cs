using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using CommitGenerator.Models;

namespace CommitGenerator.Core.Messages;

/// <summary>
/// Reads an existing Conventional Commits message (optionally with gitmoji and project name)
/// back into a <see cref="CommitRequest"/>. Used by the clipboard detector to prefill the tool.
/// </summary>
internal static partial class CommitMessageParser
{
    /// <summary>Maximum length of a text considered as a commit message, to keep detection cheap.</summary>
    private const int MaxMessageLength = 10_000;

    private const string BreakingChangeToken = "BREAKING CHANGE:";
    private const string BreakingChangeAltToken = "BREAKING-CHANGE:";

    /// <summary>
    /// Matches a header such as <c>[Project] ✨ feat(scope)!: description</c> or <c>feat: ✨ [Project] description</c>.
    /// </summary>
    [GeneratedRegex(
        @"^(?:\[(?<project1>[^\[\]\r\n]+)\]\s+)?(?:(?<emoji1>\S+)\s+)?(?<type>[A-Za-z]+)(?:\((?<scope>[^()\r\n]*)\))?(?<breaking>!)?:\s+(?:(?<emoji2>\S+)\s+)?(?:\[(?<project2>[^\[\]\r\n]+)\]\s+)?(?<description>\S.*)$",
        RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture,
        matchTimeoutMilliseconds: 500)]
    private static partial Regex HeaderRegex();

    /// <summary>
    /// Matches a git trailer line, e.g. <c>Closes #12</c>, <c>Refs: #4</c> or <c>Co-authored-by: Name &lt;mail&gt;</c>.
    /// </summary>
    [GeneratedRegex(@"^(?:BREAKING[ -]CHANGE|[A-Za-z][\w-]*)(?::\s|\s#)", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 500)]
    private static partial Regex TrailerRegex();

    /// <summary>
    /// Tries to parse a commit message. Only known commit types and gitmojis are accepted,
    /// so that ordinary text copied to the clipboard is not mistaken for a commit message.
    /// </summary>
    /// <param name="text">Text to parse.</param>
    /// <param name="request">The parsed message when the method returns <c>true</c>.</param>
    /// <returns><c>true</c> when <paramref name="text"/> is a Conventional Commits message.</returns>
    public static bool TryParse(string? text, [NotNullWhen(true)] out CommitRequest? request)
    {
        request = null;
        if (string.IsNullOrWhiteSpace(text) || text.Length > MaxMessageLength)
            return false;

        string message = CommitMessageBuilder.Normalize(text);
        string[] paragraphs = message.Split("\n\n", StringSplitOptions.RemoveEmptyEntries);
        string header = paragraphs[0].Split('\n')[0].Trim();

        Match match;
        try
        {
            match = HeaderRegex().Match(header);
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }

        if (!match.Success || CommitCatalog.TryFindType(match.Groups["type"].Value) is not CommitType type)
            return false;

        if (!TryReadGitmoji(match, out Gitmoji? gitmoji, out EmojiStyle emojiStyle, out Placement emojiPlacement))
            return false;

        Group project1 = match.Groups["project1"];
        Group project2 = match.Groups["project2"];
        Group emoji2 = match.Groups["emoji2"];
        string scope = match.Groups["scope"].Value;
        string description = match.Groups["description"].Value.Trim();

        // The token after the colon is the first word of the description, not a gitmoji, when a gitmoji
        // was already found before the type or when it is not a known gitmoji: everything from that
        // token on is then the description (including any "[…]" that followed it).
        bool afterColonIsText = emoji2.Success
            && (match.Groups["emoji1"].Success || CommitCatalog.TryFindGitmoji(emoji2.Value) is null);
        if (afterColonIsText)
        {
            description = header[emoji2.Index..].Trim();
            project2 = Match.Empty;
        }

        SplitBodyAndFooters(paragraphs, out string body, out string footer, out string breakingDescription);

        request = new CommitRequest
        {
            Type = type.Name,
            Scope = scope,
            Description = description,
            Body = body,
            Footer = footer,
            Breaking = match.Groups["breaking"].Success || breakingDescription.Length > 0,
            BreakingDescription = breakingDescription,
            Project = project1.Success ? project1.Value.Trim() : project2.Success ? project2.Value.Trim() : null,
            ProjectPlacement = project2.Success && !project1.Success ? Placement.AfterColon : Placement.BeforeType,
            Gitmoji = gitmoji,
            EmojiStyle = emojiStyle,
            EmojiPlacement = emojiPlacement,
        };
        return true;
    }

    /// <summary>
    /// Reads the optional gitmoji written before the type or after the colon.
    /// </summary>
    /// <returns><c>false</c> when a token sits where a gitmoji is expected but is not a known gitmoji.</returns>
    private static bool TryReadGitmoji(Match match, out Gitmoji? gitmoji, out EmojiStyle style, out Placement placement)
    {
        gitmoji = null;
        style = EmojiStyle.Unicode;
        placement = Placement.BeforeType;

        Group before = match.Groups["emoji1"];
        Group after = match.Groups["emoji2"];
        Group token = before.Success ? before : after;
        if (!token.Success)
            return true;

        gitmoji = CommitCatalog.TryFindGitmoji(token.Value);
        if (gitmoji is null)
        {
            // After the colon, an unknown token is simply the first word of the description.
            return !before.Success;
        }

        style = token.Value.StartsWith(':') ? EmojiStyle.Shortcode : EmojiStyle.Unicode;
        placement = before.Success ? Placement.BeforeType : Placement.AfterColon;
        return true;
    }

    /// <summary>
    /// Splits the paragraphs following the header into body and footers. The last paragraph is
    /// read as footers when every line is a git trailer; its <c>BREAKING CHANGE:</c> line is extracted.
    /// </summary>
    private static void SplitBodyAndFooters(string[] paragraphs, out string body, out string footer, out string breakingDescription)
    {
        breakingDescription = string.Empty;
        var bodyParagraphs = paragraphs.Skip(1).ToList();

        // Lines written under the header without a blank line are kept in the body.
        string[] headerParagraphLines = paragraphs[0].Split('\n');
        if (headerParagraphLines.Length > 1)
            bodyParagraphs.Insert(0, string.Join('\n', headerParagraphLines.Skip(1)));

        var footerLines = new List<string>();
        if (bodyParagraphs.Count > 0)
        {
            string[] lastLines = bodyParagraphs[^1].Split('\n');
            if (lastLines.All(l => TrailerRegex().IsMatch(l)))
            {
                bodyParagraphs.RemoveAt(bodyParagraphs.Count - 1);
                foreach (string line in lastLines)
                {
                    if (line.StartsWith(BreakingChangeToken, StringComparison.Ordinal))
                        breakingDescription = line[BreakingChangeToken.Length..].Trim();
                    else if (line.StartsWith(BreakingChangeAltToken, StringComparison.Ordinal))
                        breakingDescription = line[BreakingChangeAltToken.Length..].Trim();
                    else
                        footerLines.Add(line);
                }
            }
        }

        body = string.Join("\n\n", bodyParagraphs).Trim();
        footer = string.Join('\n', footerLines);
    }
}
