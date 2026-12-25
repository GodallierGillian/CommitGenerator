using System.ComponentModel.Composition;
using System.Globalization;
using CommitGenerator.Core;
using CommitGenerator.Core.Messages;
using CommitGenerator.Models;
using CommitGenerator.Resources;
using CommitGenerator.Utils.Constants;
using CommitGenerator.Utils.Exceptions;
using CommitGenerator.Utils.Logging;
using DevToys.Api;
using Microsoft.Extensions.Logging;

namespace CommitGenerator.UI.CommitGenerator;

/// <summary>
/// Command line version of the generator. Example:
/// <c>devtoys.cli commit --type fix --scope api --description "handle empty payload" --project MyApp</c>.
/// The message (or a <c>git commit</c> command) is written to the standard output, warnings to the standard error.
/// </summary>
[Export(typeof(ICommandLineTool))]
[Name(AppConstants.CliToolName)]
[CommandName(
    Name = AppConstants.CliCommandName,
    Alias = AppConstants.CliCommandAlias,
    ResourceManagerBaseName = AppConstants.ResourceBaseName,
    DescriptionResourceName = nameof(Strings.Cli_Description))]
internal sealed class CommitGeneratorCliCommand : ICommandLineTool
{
    /// <summary>Value of <see cref="Gitmoji"/> that picks the gitmoji from the commit type.</summary>
    internal const string AutoGitmoji = "auto";

    /// <summary>Value of <see cref="Gitmoji"/> that leaves the gitmoji out.</summary>
    internal const string NoGitmoji = "none";

    /// <summary>Gets or sets the commit type (<c>--type</c>, <c>-t</c>).</summary>
    [CommandLineOption(Name = "type", Alias = "t", DescriptionResourceName = nameof(Strings.Cli_Option_Type))]
    internal string Type { get; set; } = "feat";

    /// <summary>Gets or sets the optional scope (<c>--scope</c>, <c>-s</c>).</summary>
    [CommandLineOption(Name = "scope", Alias = "s", DescriptionResourceName = nameof(Strings.Cli_Option_Scope))]
    internal string? Scope { get; set; }

    /// <summary>Gets or sets the short description (<c>--description</c>, <c>-d</c>), required.</summary>
    [CommandLineOption(Name = "description", Alias = "d", IsRequired = true, DescriptionResourceName = nameof(Strings.Cli_Option_Description))]
    internal string? Description { get; set; }

    /// <summary>Gets or sets the optional body (<c>--body</c>, <c>-b</c>).</summary>
    [CommandLineOption(Name = "body", Alias = "b", DescriptionResourceName = nameof(Strings.Cli_Option_Body))]
    internal string? Body { get; set; }

    /// <summary>Gets or sets the optional footer (<c>--footer</c>, <c>-f</c>).</summary>
    [CommandLineOption(Name = "footer", Alias = "f", DescriptionResourceName = nameof(Strings.Cli_Option_Footer))]
    internal string? Footer { get; set; }

    /// <summary>Gets or sets a value indicating whether the commit is a breaking change (<c>--breaking</c>).</summary>
    [CommandLineOption(Name = "breaking", DescriptionResourceName = nameof(Strings.Cli_Option_Breaking))]
    internal bool Breaking { get; set; }

    /// <summary>Gets or sets the breaking change description (<c>--breaking-description</c>).</summary>
    [CommandLineOption(Name = "breaking-description", DescriptionResourceName = nameof(Strings.Cli_Option_BreakingDescription))]
    internal string? BreakingDescription { get; set; }

    /// <summary>Gets or sets the optional project name (<c>--project</c>, <c>-p</c>).</summary>
    [CommandLineOption(Name = "project", Alias = "p", DescriptionResourceName = nameof(Strings.Cli_Option_Project))]
    internal string? Project { get; set; }

    /// <summary>Gets or sets the project position (<c>--project-placement</c>): BeforeType or AfterColon.</summary>
    [CommandLineOption(Name = "project-placement", DescriptionResourceName = nameof(Strings.Cli_Option_ProjectPlacement))]
    internal string ProjectPlacement { get; set; } = nameof(Placement.BeforeType);

    /// <summary>Gets or sets the gitmoji (<c>--gitmoji</c>, <c>-g</c>): auto, none or a shortcode.</summary>
    [CommandLineOption(Name = "gitmoji", Alias = "g", DescriptionResourceName = nameof(Strings.Cli_Option_Gitmoji))]
    internal string Gitmoji { get; set; } = AutoGitmoji;

    /// <summary>Gets or sets the gitmoji format (<c>--emoji-style</c>): Unicode or Shortcode.</summary>
    [CommandLineOption(Name = "emoji-style", DescriptionResourceName = nameof(Strings.Cli_Option_EmojiStyle))]
    internal string EmojiStyle { get; set; } = nameof(Models.EmojiStyle.Unicode);

    /// <summary>Gets or sets the gitmoji position (<c>--emoji-placement</c>): BeforeType or AfterColon.</summary>
    [CommandLineOption(Name = "emoji-placement", DescriptionResourceName = nameof(Strings.Cli_Option_EmojiPlacement))]
    internal string EmojiPlacement { get; set; } = nameof(Placement.BeforeType);

    /// <summary>Gets or sets the shell of the git command to print instead of the message (<c>--git-command</c>).</summary>
    [CommandLineOption(Name = "git-command", DescriptionResourceName = nameof(Strings.Cli_Option_GitCommand))]
    internal string? GitCommand { get; set; }

    /// <summary>Gets or sets the writer receiving the result; the console by default, replaceable in tests.</summary>
    internal TextWriter Output { get; set; } = Console.Out;

    /// <summary>Gets or sets the writer receiving errors and warnings; the console by default, replaceable in tests.</summary>
    internal TextWriter Error { get; set; } = Console.Error;

    /// <summary>
    /// Generates the commit message from the options and writes it to the output.
    /// </summary>
    /// <param name="logger">DevToys logger.</param>
    /// <param name="cancellationToken">Canceled when the user quits.</param>
    /// <returns>0 on success, 1 when an option is invalid, 2 on unexpected error.</returns>
    public async ValueTask<int> InvokeAsync(ILogger logger, CancellationToken cancellationToken)
    {
        try
        {
            CommitRequest request = BuildRequest();
            string message = CommitMessageBuilder.Build(request);
            string result = GitCommand is null
                ? message
                : GitCommandFormatter.ToGitCommand(message, ParseEnum<ShellKind>(GitCommand, "git-command"));

            foreach (CommitWarning warning in CommitMessageValidator.Validate(request, CommitMessageBuilder.GetHeader(message)))
                await Error.WriteLineAsync(Format(Strings.Cli_Warning, CommitWarningTexts.ToText(warning)));

            await Output.WriteLineAsync(result.AsMemory(), cancellationToken);
            return 0;
        }
        catch (CommitGeneratorException ex)
        {
            logger.LogInvalidCliInput(ex.Message);
            await Error.WriteLineAsync(ex.Message);
            return 1;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogUnexpectedError(ex);
            await Error.WriteLineAsync(ex.Message);
            return 2;
        }
    }

    /// <summary>
    /// Converts and validates the command line options into a <see cref="CommitRequest"/>.
    /// </summary>
    /// <exception cref="CommitGeneratorException">An option has an invalid value.</exception>
    internal CommitRequest BuildRequest()
    {
        CommitType type = CommitCatalog.TryFindType(Type)
            ?? throw new CommitGeneratorException(Format(
                Strings.Cli_Error_UnknownType,
                Type,
                string.Join(", ", CommitCatalog.Types.Select(t => t.Name))));

        return new CommitRequest
        {
            Type = type.Name,
            Scope = Scope ?? string.Empty,
            Description = Description ?? string.Empty,
            Body = Body ?? string.Empty,
            Footer = Footer ?? string.Empty,
            Breaking = Breaking,
            BreakingDescription = BreakingDescription ?? string.Empty,
            Project = Project,
            ProjectPlacement = ParseEnum<Placement>(ProjectPlacement, "project-placement"),
            Gitmoji = ResolveGitmoji(type),
            EmojiStyle = ParseEnum<EmojiStyle>(EmojiStyle, "emoji-style"),
            EmojiPlacement = ParseEnum<Placement>(EmojiPlacement, "emoji-placement"),
        };
    }

    /// <summary>
    /// Resolves the <c>--gitmoji</c> option: "auto" uses the type default, "none" disables it,
    /// anything else must be a known shortcode or emoji.
    /// </summary>
    private Gitmoji? ResolveGitmoji(CommitType type)
    {
        string value = Gitmoji.Trim();
        if (value.Length == 0 || value.Equals(AutoGitmoji, StringComparison.OrdinalIgnoreCase))
            return CommitCatalog.DefaultGitmojiFor(type);
        if (value.Equals(NoGitmoji, StringComparison.OrdinalIgnoreCase))
            return null;

        return CommitCatalog.TryFindGitmoji(value)
            ?? throw new CommitGeneratorException(Format(Strings.Cli_Error_UnknownGitmoji, value));
    }

    /// <summary>
    /// Parses an enum option by name (case insensitive), rejecting numbers and unknown names.
    /// </summary>
    /// <exception cref="CommitGeneratorException">The value is not a name of <typeparamref name="T"/>.</exception>
    private static T ParseEnum<T>(string value, string optionName)
        where T : struct, Enum
    {
        if (Enum.GetNames<T>().FirstOrDefault(n => n.Equals(value.Trim(), StringComparison.OrdinalIgnoreCase)) is string name)
            return Enum.Parse<T>(name);

        throw new CommitGeneratorException(Format(
            Strings.Cli_Error_InvalidValue,
            value,
            optionName,
            string.Join(", ", Enum.GetNames<T>())));
    }

    /// <summary>
    /// Formats a localized template with the current culture.
    /// </summary>
    private static string Format(string template, params object[] args)
        => string.Format(CultureInfo.CurrentCulture, template, args);
}
