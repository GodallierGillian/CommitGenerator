using CommitGenerator.Core;
using CommitGenerator.Models;

namespace CommitGenerator.Tests.Core;

/// <summary>
/// Tests of <see cref="GitCommandFormatter"/>.
/// </summary>
public sealed class GitCommandFormatterTests
{
    /// <summary>Each paragraph becomes one <c>-m</c>, with Bash special characters escaped.</summary>
    [Fact]
    public void ToGitCommand_Bash_EscapesSpecialCharacters()
    {
        string command = GitCommandFormatter.ToGitCommand("feat: use $HOME\n\nSay \"hi\" `now`", ShellKind.Bash);

        Assert.Equal("git commit -m \"feat: use \\$HOME\" -m \"Say \\\"hi\\\" \\`now\\`\"", command);
    }

    /// <summary>PowerShell uses single quotes and doubles inner single quotes.</summary>
    [Fact]
    public void ToGitCommand_PowerShell_DoublesSingleQuotes()
    {
        Assert.Equal("git commit -m 'fix: it''s $ok'", GitCommandFormatter.ToGitCommand("fix: it's $ok", ShellKind.PowerShell));
    }
}
