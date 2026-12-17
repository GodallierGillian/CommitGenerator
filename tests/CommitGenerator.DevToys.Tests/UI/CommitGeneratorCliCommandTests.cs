using CommitGenerator.UI.CommitGenerator;
using Microsoft.Extensions.Logging.Abstractions;

namespace CommitGenerator.Tests.UI;

/// <summary>
/// Tests of <see cref="CommitGeneratorCliCommand"/>.
/// </summary>
public sealed class CommitGeneratorCliCommandTests
{
    private readonly StringWriter _output = new();
    private readonly StringWriter _error = new();

    /// <summary>
    /// Creates a command whose output and error streams are captured.
    /// </summary>
    private CommitGeneratorCliCommand CreateCommand() => new() { Output = _output, Error = _error };

    /// <summary>The message is written to the output with the automatic gitmoji.</summary>
    [Fact]
    public async Task InvokeAsync_ValidOptions_WritesMessage()
    {
        CommitGeneratorCliCommand command = CreateCommand();
        command.Type = "fix";
        command.Scope = "api";
        command.Description = "handle null";
        command.Project = "App";

        int exitCode = await command.InvokeAsync(NullLogger.Instance, CancellationToken.None);

        Assert.Equal(0, exitCode);
        Assert.Equal("[App] 🐛 fix(api): handle null", _output.ToString().Trim());
        Assert.Empty(_error.ToString());
    }

    /// <summary>The git command is printed for the requested shell.</summary>
    [Fact]
    public async Task InvokeAsync_GitCommand_WritesQuotedCommand()
    {
        CommitGeneratorCliCommand command = CreateCommand();
        command.Description = "it's done";
        command.Gitmoji = "none";
        command.GitCommand = "powershell";

        Assert.Equal(0, await command.InvokeAsync(NullLogger.Instance, CancellationToken.None));
        Assert.Equal("git commit -m 'feat: it''s done'", _output.ToString().Trim());
    }

    /// <summary>Invalid option values return exit code 1 and an error message.</summary>
    [Theory]
    [InlineData("type", "feature")]
    [InlineData("gitmoji", ":nope:")]
    [InlineData("emoji-placement", "middle")]
    public async Task InvokeAsync_InvalidOption_ReturnsOne(string option, string value)
    {
        CommitGeneratorCliCommand command = CreateCommand();
        command.Description = "x";
        switch (option)
        {
            case "type": command.Type = value; break;
            case "gitmoji": command.Gitmoji = value; break;
            default: command.EmojiPlacement = value; break;
        }

        Assert.Equal(1, await command.InvokeAsync(NullLogger.Instance, CancellationToken.None));
        Assert.Contains(value, _error.ToString());
        Assert.Empty(_output.ToString());
    }

    /// <summary>Validation warnings go to the error stream but do not fail the command.</summary>
    [Fact]
    public async Task InvokeAsync_MessageWithWarnings_StillSucceeds()
    {
        CommitGeneratorCliCommand command = CreateCommand();
        command.Description = "Add export.";

        Assert.Equal(0, await command.InvokeAsync(NullLogger.Instance, CancellationToken.None));
        Assert.NotEmpty(_error.ToString());
    }
}
