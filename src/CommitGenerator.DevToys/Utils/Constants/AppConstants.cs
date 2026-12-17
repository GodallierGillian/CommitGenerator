namespace CommitGenerator.Utils.Constants;

/// <summary>
/// Constants shared across the extension: tool names, resource names, setting keys and limits.
/// </summary>
internal static class AppConstants
{
    /// <summary>Internal name of the GUI tool (MEF <c>[Name]</c>).</summary>
    public const string GuiToolName = "CommitGenerator";

    /// <summary>Internal name of the CLI tool (MEF <c>[Name]</c>).</summary>
    public const string CliToolName = "CommitGenerator.Cli";

    /// <summary>Name of the CLI command: <c>devtoys.cli commit …</c>.</summary>
    public const string CliCommandName = "commit";

    /// <summary>Short alias of the CLI command: <c>devtoys.cli cmt …</c>.</summary>
    public const string CliCommandAlias = "cmt";

    /// <summary>Name of the resource assembly identifier (MEF <c>[Name]</c>).</summary>
    public const string ResourceAssemblyIdentifierName = "CommitGeneratorResourceAssemblyIdentifier";

    /// <summary>Base name of the embedded resources (Resources/Strings.resx).</summary>
    public const string ResourceBaseName = "CommitGenerator.Resources.Strings";

    /// <summary>Data type produced by the clipboard detector when it finds a Conventional Commits message.</summary>
    public const string ConventionalCommitDataType = "conventional-commit";

    /// <summary>Header length recommended by most Git tools.</summary>
    public const int RecommendedHeaderLength = 72;

    /// <summary>Header length beyond which commitlint (config-conventional) rejects the commit.</summary>
    public const int MaxHeaderLength = 100;

    /// <summary>Delay after which a notification bar closes on its own.</summary>
    public static readonly TimeSpan NoticeDuration = TimeSpan.FromSeconds(3);

    /// <summary>
    /// Keys of the settings persisted by DevToys. They keep the historical "CommitGeneratorGui." prefix
    /// so that values saved by earlier versions of the extension are still read.
    /// </summary>
    internal static class SettingKeys
    {
        private const string Prefix = "CommitGeneratorGui.";

        /// <summary>JSON list of remembered projects.</summary>
        public const string Projects = Prefix + "Projects";

        /// <summary>Last project typed in the form.</summary>
        public const string LastProject = Prefix + "LastProject";

        /// <summary>Last commit type selected.</summary>
        public const string LastType = Prefix + "LastType";

        /// <summary>Whether the project name is written in the header.</summary>
        public const string IncludeProject = Prefix + "IncludeProject";

        /// <summary>Whether the project is remembered when the message is copied.</summary>
        public const string AutoRemember = Prefix + "AutoRemember";

        /// <summary>Whether a gitmoji is written in the header.</summary>
        public const string UseGitmoji = Prefix + "UseGitmoji";

        /// <summary>Position of the project name.</summary>
        public const string ProjectPlacement = Prefix + "ProjectPlacement";

        /// <summary>Position of the gitmoji.</summary>
        public const string EmojiPlacement = Prefix + "EmojiPlacement";

        /// <summary>Unicode or shortcode gitmoji.</summary>
        public const string EmojiStyle = Prefix + "EmojiStyle";
    }

    /// <summary>
    /// Glyphs of the "FluentSystemIcons" font shipped with DevToys.
    /// </summary>
    internal static class Icons
    {
        /// <summary>Name of the icon font.</summary>
        public const string Font = "FluentSystemIcons";

        /// <summary>Code brackets icon.</summary>
        public const char Code = '\uF2EF';

        /// <summary>Copy icon.</summary>
        public const char Copy = '\uF32B';

        /// <summary>Save icon.</summary>
        public const char Save = '\uF67F';

        /// <summary>Delete icon.</summary>
        public const char Delete = '\uF34C';

        /// <summary>Dismiss (cross) icon.</summary>
        public const char Dismiss = '\uF369';

        /// <summary>History icon.</summary>
        public const char History = '\uF47E';
    }
}
