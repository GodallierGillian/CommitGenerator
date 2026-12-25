using CommitGenerator.Models;
using CommitGenerator.Utils.Constants;

namespace CommitGenerator.Core.Messages;

/// <summary>
/// Checks a commit message against the Conventional Commits and commitlint conventions.
/// </summary>
internal static class CommitMessageValidator
{
    private static readonly char[] ForbiddenScopeCharacters = ['(', ')', ':'];
    private static readonly char[] Brackets = ['[', ']'];

    /// <summary>
    /// Validates a commit request and its generated header.
    /// </summary>
    /// <param name="request">Message content.</param>
    /// <param name="header">Header built from <paramref name="request"/>.</param>
    /// <returns>The issues found; empty when the message follows the conventions.</returns>
    public static IReadOnlyList<CommitWarning> Validate(CommitRequest request, string header)
    {
        var warnings = new List<CommitWarning>();
        string description = request.Description.Trim();

        if (description.Length == 0)
        {
            warnings.Add(new(CommitWarningKind.DescriptionMissing));
        }
        else
        {
            if (description.EndsWith('.'))
                warnings.Add(new(CommitWarningKind.DescriptionTrailingPeriod));

            // An acronym ("API …") is accepted: only a capital followed by a non-capital is reported.
            if (char.IsUpper(description[0]) && !(description.Length > 1 && char.IsUpper(description[1])))
                warnings.Add(new(CommitWarningKind.DescriptionStartsUppercase));
        }

        if (request.Scope.Any(char.IsWhiteSpace))
            warnings.Add(new(CommitWarningKind.ScopeWhitespace));
        if (request.Scope.IndexOfAny(ForbiddenScopeCharacters) >= 0)
            warnings.Add(new(CommitWarningKind.ScopeInvalidCharacters));
        if ((request.Project ?? string.Empty).IndexOfAny(Brackets) >= 0)
            warnings.Add(new(CommitWarningKind.ProjectBrackets));

        int length = CommitMessageBuilder.VisibleLength(header);
        if (length > AppConstants.MaxHeaderLength)
            warnings.Add(new(CommitWarningKind.HeaderTooLong, length, AppConstants.MaxHeaderLength));
        else if (length > AppConstants.RecommendedHeaderLength)
            warnings.Add(new(CommitWarningKind.HeaderLong, length, AppConstants.RecommendedHeaderLength));

        if (request.Breaking && request.BreakingDescription.Trim().Length == 0)
            warnings.Add(new(CommitWarningKind.BreakingWithoutDescription));

        return warnings;
    }
}
