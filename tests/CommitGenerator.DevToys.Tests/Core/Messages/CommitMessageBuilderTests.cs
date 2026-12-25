using CommitGenerator.Core;
using CommitGenerator.Core.Messages;
using CommitGenerator.Models;

namespace CommitGenerator.Tests.Core.Messages;

/// <summary>
/// Tests of <see cref="CommitMessageBuilder"/>.
/// </summary>
public sealed class CommitMessageBuilderTests
{
    private static readonly Gitmoji Sparkles = CommitCatalog.FindGitmoji(":sparkles:");

    /// <summary>A minimal request produces a plain Conventional Commits header.</summary>
    [Fact]
    public void BuildHeader_TypeAndDescription_ReturnsPlainHeader()
    {
        var request = new CommitRequest { Type = "fix", Description = "handle empty payload" };

        Assert.Equal("fix: handle empty payload", CommitMessageBuilder.BuildHeader(request));
    }

    /// <summary>Scope and breaking flag are written as <c>type(scope)!:</c>.</summary>
    [Fact]
    public void BuildHeader_ScopeAndBreaking_WritesScopeAndBang()
    {
        var request = new CommitRequest { Type = "feat", Scope = "api", Breaking = true, Description = "drop v1" };

        Assert.Equal("feat(api)!: drop v1", CommitMessageBuilder.BuildHeader(request));
    }

    /// <summary>Project then gitmoji are written before the type by default.</summary>
    [Fact]
    public void BuildHeader_ProjectAndGitmojiBeforeType_WritesThemFirst()
    {
        var request = new CommitRequest { Description = "add export", Project = "App", Gitmoji = Sparkles };

        Assert.Equal("[App] ✨ feat: add export", CommitMessageBuilder.BuildHeader(request));
    }

    /// <summary>After the colon, the gitmoji comes before the project.</summary>
    [Fact]
    public void BuildHeader_AfterColon_WritesGitmojiThenProject()
    {
        var request = new CommitRequest
        {
            Description = "add export",
            Project = "App",
            ProjectPlacement = Placement.AfterColon,
            Gitmoji = Sparkles,
            EmojiPlacement = Placement.AfterColon,
            EmojiStyle = EmojiStyle.Shortcode,
        };

        Assert.Equal("feat: :sparkles: [App] add export", CommitMessageBuilder.BuildHeader(request));
    }

    /// <summary>Body and footers are separated by blank lines, BREAKING CHANGE first.</summary>
    [Fact]
    public void Build_WithBodyAndFooters_SeparatesParagraphs()
    {
        var request = new CommitRequest
        {
            Description = "add export",
            Body = "\r\nWhy and how.\r\n",
            Footer = "Closes #12",
            Breaking = true,
            BreakingDescription = "removes /export",
        };

        Assert.Equal(
            "feat!: add export\n\nWhy and how.\n\nBREAKING CHANGE: removes /export\nCloses #12",
            CommitMessageBuilder.Build(request));
    }

    /// <summary>The breaking description is ignored when the commit is not breaking.</summary>
    [Fact]
    public void Build_BreakingDescriptionWithoutFlag_IsIgnored()
    {
        var request = new CommitRequest { Description = "x", BreakingDescription = "ignored" };

        Assert.Equal("feat: x", CommitMessageBuilder.Build(request));
    }

    /// <summary>An emoji made of several code points counts as one visible character.</summary>
    [Fact]
    public void VisibleLength_EmojiWithVariationSelector_CountsAsOne()
    {
        Assert.Equal(3, CommitMessageBuilder.VisibleLength("⚡️ a"));
    }
}
