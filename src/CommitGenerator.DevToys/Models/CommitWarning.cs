namespace CommitGenerator.Models;

/// <summary>
/// Kind of issue found while validating a commit message.
/// </summary>
internal enum CommitWarningKind
{
    /// <summary>The description is empty.</summary>
    DescriptionMissing,

    /// <summary>The description ends with a period.</summary>
    DescriptionTrailingPeriod,

    /// <summary>The description starts with an uppercase letter.</summary>
    DescriptionStartsUppercase,

    /// <summary>The scope contains whitespace.</summary>
    ScopeWhitespace,

    /// <summary>The scope contains <c>(</c>, <c>)</c> or <c>:</c>.</summary>
    ScopeInvalidCharacters,

    /// <summary>The project name contains brackets.</summary>
    ProjectBrackets,

    /// <summary>The header exceeds the hard limit enforced by commitlint.</summary>
    HeaderTooLong,

    /// <summary>The header exceeds the recommended length.</summary>
    HeaderLong,

    /// <summary>The commit is breaking but the breaking change is not described.</summary>
    BreakingWithoutDescription,
}

/// <summary>
/// An issue found while validating a commit message. The UI turns it into a localized text.
/// </summary>
/// <param name="Kind">Kind of issue.</param>
/// <param name="Length">Actual header length, for the header length warnings.</param>
/// <param name="Limit">Length limit that was exceeded, for the header length warnings.</param>
internal sealed record CommitWarning(CommitWarningKind Kind, int Length = 0, int Limit = 0);
