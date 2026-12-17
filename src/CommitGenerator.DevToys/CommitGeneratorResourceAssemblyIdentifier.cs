using System.ComponentModel.Composition;
using CommitGenerator.Utils.Constants;
using DevToys.Api;

namespace CommitGenerator;

/// <summary>
/// MEF entry point that lets DevToys find the assembly holding the extension resources
/// (Resources/Strings.resx and its translations) and the embedded fonts.
/// </summary>
[Export(typeof(IResourceAssemblyIdentifier))]
[Name(AppConstants.ResourceAssemblyIdentifierName)]
internal sealed class CommitGeneratorResourceAssemblyIdentifier : IResourceAssemblyIdentifier
{
    /// <summary>
    /// Gets the icon fonts embedded in the extension. None is needed: the tool uses the
    /// "FluentSystemIcons" font shipped with DevToys (add .ttf files under Assets/Fonts otherwise).
    /// </summary>
    /// <returns>An empty array.</returns>
    public ValueTask<FontDefinition[]> GetFontDefinitionsAsync()
        => ValueTask.FromResult(Array.Empty<FontDefinition>());
}
