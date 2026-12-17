namespace CommitGenerator.Models;

/// <summary>
/// Shell for which a <c>git commit</c> command is quoted.
/// </summary>
internal enum ShellKind
{
    /// <summary>Bash, Git Bash, zsh and other POSIX shells.</summary>
    Bash,

    /// <summary>Windows PowerShell and PowerShell 7+.</summary>
    PowerShell,
}
