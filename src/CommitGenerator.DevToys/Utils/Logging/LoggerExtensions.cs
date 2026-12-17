using Microsoft.Extensions.Logging;

namespace CommitGenerator.Utils.Logging;

/// <summary>
/// High-performance logging wrappers (<see cref="LoggerMessage.Define(LogLevel, EventId, string)"/>) used by the extension.
/// Log messages are technical and therefore not localized.
/// </summary>
internal static class LoggerExtensions
{
    private static readonly Action<ILogger, string, Exception?> ProjectRemembered
        = LoggerMessage.Define<string>(LogLevel.Information, new EventId(1, nameof(ProjectRemembered)), "Project '{Project}' remembered.");

    private static readonly Action<ILogger, string, Exception?> ProjectForgotten
        = LoggerMessage.Define<string>(LogLevel.Information, new EventId(2, nameof(ProjectForgotten)), "Project '{Project}' forgotten.");

    private static readonly Action<ILogger, string, Exception?> CorruptedSetting
        = LoggerMessage.Define<string>(LogLevel.Warning, new EventId(3, nameof(CorruptedSetting)), "Setting '{Setting}' is corrupted and has been ignored.");

    private static readonly Action<ILogger, Exception?> ClipboardFailed
        = LoggerMessage.Define(LogLevel.Error, new EventId(4, nameof(ClipboardFailed)), "Unable to write to the clipboard.");

    private static readonly Action<ILogger, string, Exception?> InvalidCliInput
        = LoggerMessage.Define<string>(LogLevel.Warning, new EventId(5, nameof(InvalidCliInput)), "Invalid command line input: {Reason}");

    private static readonly Action<ILogger, Exception?> UnexpectedError
        = LoggerMessage.Define(LogLevel.Error, new EventId(6, nameof(UnexpectedError)), "Unexpected error in the commit generator.");

    /// <summary>Logs that a project has been added to (or moved to the top of) the remembered list.</summary>
    /// <param name="logger">Target logger.</param>
    /// <param name="project">Project name.</param>
    public static void LogProjectRemembered(this ILogger logger, string project) => ProjectRemembered(logger, project, null);

    /// <summary>Logs that a project has been removed from the remembered list.</summary>
    /// <param name="logger">Target logger.</param>
    /// <param name="project">Project name.</param>
    public static void LogProjectForgotten(this ILogger logger, string project) => ProjectForgotten(logger, project, null);

    /// <summary>Logs that a persisted setting could not be read and has been ignored.</summary>
    /// <param name="logger">Target logger.</param>
    /// <param name="setting">Setting key.</param>
    /// <param name="exception">Deserialization error.</param>
    public static void LogCorruptedSetting(this ILogger logger, string setting, Exception exception) => CorruptedSetting(logger, setting, exception);

    /// <summary>Logs a failure to write to the clipboard.</summary>
    /// <param name="logger">Target logger.</param>
    /// <param name="exception">Clipboard error.</param>
    public static void LogClipboardFailed(this ILogger logger, Exception exception) => ClipboardFailed(logger, exception);

    /// <summary>Logs an invalid command line option value.</summary>
    /// <param name="logger">Target logger.</param>
    /// <param name="reason">Why the input was rejected.</param>
    public static void LogInvalidCliInput(this ILogger logger, string reason) => InvalidCliInput(logger, reason, null);

    /// <summary>Logs an unexpected error.</summary>
    /// <param name="logger">Target logger.</param>
    /// <param name="exception">The error.</param>
    public static void LogUnexpectedError(this ILogger logger, Exception exception) => UnexpectedError(logger, exception);
}
