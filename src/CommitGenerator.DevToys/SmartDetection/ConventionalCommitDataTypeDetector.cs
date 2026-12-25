using System.ComponentModel.Composition;
using CommitGenerator.Core;
using CommitGenerator.Core.Messages;
using CommitGenerator.Models;
using CommitGenerator.Utils.Constants;
using DevToys.Api;

namespace CommitGenerator.SmartDetection;

/// <summary>
/// Smart detection: recognizes a Conventional Commits message in the clipboard, so that DevToys
/// suggests the commit generator and prefills it with the parsed message.
/// </summary>
[Export(typeof(IDataTypeDetector))]
[DataTypeName(AppConstants.ConventionalCommitDataType, baseName: PredefinedCommonDataTypeNames.Text)]
internal sealed class ConventionalCommitDataTypeDetector : IDataTypeDetector
{
    /// <summary>
    /// Tries to parse the text found by the base "text" detector as a commit message.
    /// </summary>
    /// <param name="data">Raw clipboard data.</param>
    /// <param name="resultFromBaseDetector">Result of the text detector, holding the clipboard text.</param>
    /// <param name="cancellationToken">Canceled when detection takes too long.</param>
    /// <returns>A successful result carrying a <see cref="CommitRequest"/>, or <see cref="DataDetectionResult.Unsuccessful"/>.</returns>
    public ValueTask<DataDetectionResult> TryDetectDataAsync(
        object data,
        DataDetectionResult? resultFromBaseDetector,
        CancellationToken cancellationToken)
    {
        string? text = resultFromBaseDetector?.Data as string ?? data as string;
        if (!cancellationToken.IsCancellationRequested && CommitMessageParser.TryParse(text, out CommitRequest? request))
            return ValueTask.FromResult(new DataDetectionResult(Success: true, Data: request));

        return ValueTask.FromResult(DataDetectionResult.Unsuccessful);
    }
}
