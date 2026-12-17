using System.Globalization;
using CommitGenerator.Models;
using CommitGenerator.Resources;

namespace CommitGenerator.UI.CommitGenerator;

/// <summary>
/// Turns validation issues into localized texts, shared by the GUI and the CLI.
/// </summary>
internal static class CommitWarningTexts
{
    /// <summary>
    /// Gets the localized text of a validation issue, in the current UI culture.
    /// </summary>
    /// <param name="warning">Issue to describe.</param>
    /// <returns>The text shown to the user.</returns>
    public static string ToText(CommitWarning warning) => warning.Kind switch
    {
        CommitWarningKind.DescriptionMissing => Strings.Warning_DescriptionMissing,
        CommitWarningKind.DescriptionTrailingPeriod => Strings.Warning_DescriptionTrailingPeriod,
        CommitWarningKind.DescriptionStartsUppercase => Strings.Warning_DescriptionStartsUppercase,
        CommitWarningKind.ScopeWhitespace => Strings.Warning_ScopeWhitespace,
        CommitWarningKind.ScopeInvalidCharacters => Strings.Warning_ScopeInvalidCharacters,
        CommitWarningKind.ProjectBrackets => Strings.Warning_ProjectBrackets,
        CommitWarningKind.HeaderTooLong => Format(Strings.Warning_HeaderTooLong, warning.Length, warning.Limit),
        CommitWarningKind.HeaderLong => Format(Strings.Warning_HeaderLong, warning.Length, warning.Limit),
        CommitWarningKind.BreakingWithoutDescription => Strings.Warning_BreakingWithoutDescription,
        _ => warning.Kind.ToString(),
    };

    /// <summary>
    /// Formats a localized template with the current culture.
    /// </summary>
    private static string Format(string template, params object[] args)
        => string.Format(CultureInfo.CurrentCulture, template, args);
}
