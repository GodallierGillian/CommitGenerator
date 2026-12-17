using CommitGenerator.Data;
using CommitGenerator.Tests.Fakes;
using CommitGenerator.Utils.Constants;

namespace CommitGenerator.Tests.Data;

/// <summary>
/// Tests of <see cref="SettingsProjectRepository"/>.
/// </summary>
public sealed class SettingsProjectRepositoryTests
{
    private readonly InMemorySettingsProvider _settings = new();
    private readonly SettingsProjectRepository _repository;

    /// <summary>
    /// Creates a repository over empty in-memory settings.
    /// </summary>
    public SettingsProjectRepositoryTests() => _repository = new SettingsProjectRepository(_settings);

    /// <summary>A new repository is empty.</summary>
    [Fact]
    public void GetAll_NoSetting_ReturnsEmpty()
    {
        Assert.Empty(_repository.GetAll());
    }

    /// <summary>Projects are listed most recent first, and an existing one moves to the top.</summary>
    [Fact]
    public void AddOrPromote_ExistingProject_MovesItToTop()
    {
        Assert.True(_repository.AddOrPromote("Alpha"));
        Assert.True(_repository.AddOrPromote(" Beta "));
        Assert.False(_repository.AddOrPromote("alpha"));

        Assert.Equal(["alpha", "Beta"], _repository.GetAll());
    }

    /// <summary>Blank names are ignored.</summary>
    [Fact]
    public void AddOrPromote_BlankName_IsIgnored()
    {
        Assert.False(_repository.AddOrPromote("   "));
        Assert.Empty(_repository.GetAll());
    }

    /// <summary>Removal is case insensitive and reports whether the project existed.</summary>
    [Fact]
    public void Remove_IsCaseInsensitive()
    {
        _repository.AddOrPromote("Alpha");

        Assert.True(_repository.Remove("ALPHA"));
        Assert.False(_repository.Remove("Alpha"));
        Assert.Empty(_repository.GetAll());
    }

    /// <summary>The list is persisted in the settings and read back by another instance.</summary>
    [Fact]
    public void AddOrPromote_PersistsInSettings()
    {
        _repository.AddOrPromote("Alpha");

        Assert.Equal(["Alpha"], new SettingsProjectRepository(_settings).GetAll());
    }

    /// <summary>A corrupted setting is ignored instead of crashing the tool.</summary>
    [Fact]
    public void GetAll_CorruptedSetting_ReturnsEmpty()
    {
        _settings.SetRaw(AppConstants.SettingKeys.Projects, "{not json");

        Assert.Empty(_repository.GetAll());
    }
}
