using CommitGenerator.Models;

namespace CommitGenerator.Core;

/// <summary>
/// Turns a commit message into a ready-to-run <c>git commit</c> command.
/// </summary>
internal static class GitCommandFormatter
{
    /// <summary>
    /// Builds the equivalent <c>git commit</c> command, with one <c>-m</c> per paragraph.
    /// </summary>
    /// <param name="message">Complete commit message.</param>
    /// <param name="shell">Shell whose quoting rules are used.</param>
    /// <returns>The command line.</returns>
    public static string ToGitCommand(string message, ShellKind shell)
    {
        IEnumerable<string> paragraphs = message
            .Replace("\r\n", "\n")
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
            .Select(p => shell == ShellKind.Bash ? QuoteBash(p) : QuotePowerShell(p));
        return "git commit " + string.Join(' ', paragraphs.Select(p => "-m " + p));
    }

    /// <summary>
    /// Quotes a text for a POSIX shell, using double quotes and escaping <c>\ " $ `</c>.
    /// </summary>
    private static string QuoteBash(string text)
        => "\"" + text.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("$", "\\$").Replace("`", "\\`") + "\"";

    /// <summary>
    /// Quotes a text for PowerShell, using single quotes (no expansion) and doubling inner single quotes.
    /// </summary>
    private static string QuotePowerShell(string text)
        => "'" + text.Replace("'", "''") + "'";
}
