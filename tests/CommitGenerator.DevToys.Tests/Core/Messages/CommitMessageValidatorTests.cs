using CommitGenerator.Core;
using CommitGenerator.Core.Messages;
using CommitGenerator.Models;
using CommitGenerator.Utils.Constants;

namespace CommitGenerator.Tests.Core.Messages;

/// <summary>
/// Tests of <see cref="CommitMessageValidator"/>.
/// </summary>
public sealed class CommitMessageValidatorTests
{
    /// <summary>
    /// Validates a request against its own header and returns the kinds of the issues found.
    /// </summary>
    private static CommitWarningKind[] Kinds(CommitRequest request)
        => CommitMessageValidator.Validate(request, CommitMessageBuilder.BuildHeader(request)).Select(w => w.Kind).ToArray();

    /// <summary>A conventional message has no warning.</summary>
    [Fact]
    public void Validate_ValidMessage_ReturnsNoWarning()
    {
        Assert.Empty(Kinds(new CommitRequest { Description = "add export", Scope = "api" }));
    }

    /// <summary>An empty description is reported.</summary>
    [Fact]
    public void Validate_EmptyDescription_ReportsMissingDescription()
    {
        Assert.Contains(CommitWarningKind.DescriptionMissing, Kinds(new CommitRequest()));
    }

    /// <summary>Trailing period and leading capital are reported.</summary>
    [Fact]
    public void Validate_CapitalizedDescriptionWithPeriod_ReportsBoth()
    {
        CommitWarningKind[] kinds = Kinds(new CommitRequest { Description = "Add export." });

        Assert.Contains(CommitWarningKind.DescriptionTrailingPeriod, kinds);
        Assert.Contains(CommitWarningKind.DescriptionStartsUppercase, kinds);
    }

    /// <summary>An acronym at the start of the description is accepted.</summary>
    [Fact]
    public void Validate_DescriptionStartingWithAcronym_IsAccepted()
    {
        Assert.DoesNotContain(CommitWarningKind.DescriptionStartsUppercase, Kinds(new CommitRequest { Description = "API cleanup" }));
    }

    /// <summary>Invalid scope and project characters are reported.</summary>
    [Fact]
    public void Validate_InvalidScopeAndProject_ReportsThem()
    {
        CommitWarningKind[] kinds = Kinds(new CommitRequest { Description = "x", Scope = "my scope:", Project = "[App]" });

        Assert.Contains(CommitWarningKind.ScopeWhitespace, kinds);
        Assert.Contains(CommitWarningKind.ScopeInvalidCharacters, kinds);
        Assert.Contains(CommitWarningKind.ProjectBrackets, kinds);
    }

    /// <summary>Header length thresholds are reported with the actual length and the limit.</summary>
    [Theory]
    [InlineData(80, false)]
    [InlineData(120, true)]
    public void Validate_LongHeader_ReportsLength(int descriptionLength, bool beyondHardLimit)
    {
        (CommitWarningKind expected, int limit) = beyondHardLimit
            ? (CommitWarningKind.HeaderTooLong, AppConstants.MaxHeaderLength)
            : (CommitWarningKind.HeaderLong, AppConstants.RecommendedHeaderLength);
        var request = new CommitRequest { Description = new string('a', descriptionLength) };
        string header = CommitMessageBuilder.BuildHeader(request);

        CommitWarning warning = Assert.Single(CommitMessageValidator.Validate(request, header));

        Assert.Equal(new CommitWarning(expected, header.Length, limit), warning);
    }

    /// <summary>A breaking change without description is reported.</summary>
    [Fact]
    public void Validate_BreakingWithoutDescription_ReportsIt()
    {
        Assert.Contains(CommitWarningKind.BreakingWithoutDescription, Kinds(new CommitRequest { Description = "x", Breaking = true }));
    }
}
