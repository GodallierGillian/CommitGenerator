using System.Text.Json;
using DevToys.Api;

namespace CommitGenerator.Core;

/// <summary>
/// Liste des projets mémorisés (le plus récent en premier), persistée dans les paramètres de DevToys.
/// </summary>
internal sealed class ProjectStore
{
    private static readonly SettingDefinition<string> ProjectsSetting
        = new(name: "CommitGeneratorGui.Projects", defaultValue: "[]");

    private readonly ISettingsProvider _settings;

    public ProjectStore(ISettingsProvider settings) => _settings = settings;

    public IReadOnlyList<string> Projects
    {
        get
        {
            try
            {
                return JsonSerializer.Deserialize<List<string>>(_settings.GetSetting(ProjectsSetting)) ?? [];
            }
            catch (JsonException)
            {
                return [];
            }
        }
    }

    /// <summary>Ajoute le projet (ou le remonte en tête s'il existe déjà).</summary>
    /// <returns><c>true</c> s'il n'était pas encore dans la liste.</returns>
    public bool AddOrPromote(string name)
    {
        name = name.Trim();
        if (name.Length == 0)
            return false;

        List<string> projects = [.. Projects];
        bool existed = projects.RemoveAll(p => string.Equals(p, name, StringComparison.OrdinalIgnoreCase)) > 0;
        projects.Insert(0, name);
        Save(projects);
        return !existed;
    }

    public bool Remove(string name)
    {
        List<string> projects = [.. Projects];
        bool removed = projects.RemoveAll(p => string.Equals(p, name.Trim(), StringComparison.OrdinalIgnoreCase)) > 0;
        if (removed)
            Save(projects);
        return removed;
    }

    private void Save(List<string> projects)
        => _settings.SetSetting(ProjectsSetting, JsonSerializer.Serialize(projects));
}
