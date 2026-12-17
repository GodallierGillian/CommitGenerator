using System.Text.Json;
using CommitGenerator.Data.Interfaces;
using CommitGenerator.Utils.Constants;
using CommitGenerator.Utils.Logging;
using DevToys.Api;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace CommitGenerator.Data;

/// <summary>
/// <see cref="IProjectRepository"/> stored as a JSON array in the DevToys settings,
/// so the list survives restarts and follows the user's DevToys profile.
/// </summary>
internal sealed class SettingsProjectRepository : IProjectRepository
{
    private static readonly SettingDefinition<string> ProjectsSetting
        = new(name: AppConstants.SettingKeys.Projects, defaultValue: "[]");

    private readonly ISettingsProvider _settings;
    private readonly ILogger _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="SettingsProjectRepository"/> class.
    /// </summary>
    /// <param name="settings">DevToys settings provider used as storage.</param>
    /// <param name="logger">Optional logger; nothing is logged when omitted.</param>
    public SettingsProjectRepository(ISettingsProvider settings, ILogger? logger = null)
    {
        _settings = settings;
        _logger = logger ?? NullLogger.Instance;
    }

    /// <inheritdoc/>
    public IReadOnlyList<string> GetAll()
    {
        try
        {
            return JsonSerializer.Deserialize<List<string>>(_settings.GetSetting(ProjectsSetting)) ?? [];
        }
        catch (JsonException ex)
        {
            _logger.LogCorruptedSetting(ProjectsSetting.Name, ex);
            return [];
        }
    }

    /// <inheritdoc/>
    public bool AddOrPromote(string name)
    {
        name = name.Trim();
        if (name.Length == 0)
            return false;

        List<string> projects = [.. GetAll()];
        bool existed = projects.RemoveAll(p => string.Equals(p, name, StringComparison.OrdinalIgnoreCase)) > 0;
        projects.Insert(0, name);
        Save(projects);

        if (!existed)
            _logger.LogProjectRemembered(name);
        return !existed;
    }

    /// <inheritdoc/>
    public bool Remove(string name)
    {
        name = name.Trim();
        List<string> projects = [.. GetAll()];
        bool removed = projects.RemoveAll(p => string.Equals(p, name, StringComparison.OrdinalIgnoreCase)) > 0;
        if (removed)
        {
            Save(projects);
            _logger.LogProjectForgotten(name);
        }

        return removed;
    }

    /// <summary>
    /// Writes the list back to the settings as JSON.
    /// </summary>
    private void Save(List<string> projects)
        => _settings.SetSetting(ProjectsSetting, JsonSerializer.Serialize(projects));
}
