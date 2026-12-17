namespace CommitGenerator.Utils.Exceptions;

/// <summary>
/// Business error raised by the extension (unknown commit type, invalid option value, …).
/// Its message is already localized and can be shown to the user as is.
/// </summary>
internal sealed class CommitGeneratorException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CommitGeneratorException"/> class.
    /// </summary>
    /// <param name="message">Localized message shown to the user.</param>
    public CommitGeneratorException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CommitGeneratorException"/> class.
    /// </summary>
    /// <param name="message">Localized message shown to the user.</param>
    /// <param name="innerException">The exception that caused this error.</param>
    public CommitGeneratorException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
